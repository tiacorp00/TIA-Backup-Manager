using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace TiaBackup
{
    sealed class BackupResult
    {
        public bool Ok;
        public string Message;
        public int FilesCopied;
        public int FilesSkipped;
        public int FilesSkippedLong;
        public long BytesCopied;
    }

    sealed class BackupProgress
    {
        public string RuleId;
        public string RuleName;
        public int RuleIndex;
        public int RuleCount;
        /// <summary>0 = scanning/compare, 1 = copying.</summary>
        public int Phase;
        public int FilesDone;
        public int FilesTotal;
        public long BytesDone;
        public long BytesTotal;
        public double BytesPerSec;
        public double FilesPerSec;
    }

    static class BackupEngine
    {
        const long TimeToleranceTicks = 2L * TimeSpan.TicksPerSecond;

        public static BackupResult RunRule(BackupRule rule, CancellationToken token, Action<BackupProgress> onProgress)
        {
            return RunRule(rule, token, onProgress, 0, 1);
        }

        public static BackupResult RunRule(BackupRule rule, CancellationToken token, Action<BackupProgress> onProgress,
            int ruleIndex, int ruleCount)
        {
            var result = new BackupResult();
            if (rule == null)
            {
                result.Message = Loc.ErrEmptyRule;
                return result;
            }
            string src = (rule.SourcePath ?? "").Trim();
            string dstRoot = (rule.DestPath ?? "").Trim();
            if (string.IsNullOrEmpty(src) || !Directory.Exists(src))
            {
                result.Message = Loc.ErrSourceMissing + src;
                return result;
            }
            if (string.IsNullOrEmpty(dstRoot))
            {
                result.Message = Loc.ErrDestMissing;
                return result;
            }

            string srcFull;
            string dstFull;
            try
            {
                srcFull = Path.GetFullPath(src).TrimEnd('\\', '/');
                dstFull = Path.GetFullPath(dstRoot).TrimEnd('\\', '/');
            }
            catch (Exception ex)
            {
                result.Message = Loc.ErrBadPath + ex.Message;
                return result;
            }

            if (string.Equals(srcFull, dstFull, StringComparison.OrdinalIgnoreCase))
            {
                result.Message = Loc.ErrSamePath;
                return result;
            }
            if (dstFull.StartsWith(srcFull + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)
                || dstFull.StartsWith(srcFull + Path.AltDirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
            {
                result.Message = Loc.ErrNested;
                return result;
            }

            string folderName = new DirectoryInfo(srcFull).Name;
            if (string.IsNullOrWhiteSpace(folderName)) folderName = "backup";
            string dest = Path.Combine(dstFull, folderName);

            if (string.Equals(dest, srcFull, StringComparison.OrdinalIgnoreCase)
                || dest.StartsWith(srcFull + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)
                || dest.StartsWith(srcFull + Path.AltDirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
            {
                result.Message = Loc.ErrNested;
                return result;
            }

            try
            {
                Directory.CreateDirectory(dstFull);
                Directory.CreateDirectory(dest);

                SyncTree(srcFull, dest, token, result, onProgress, rule.Id, rule.Name ?? "", ruleIndex, ruleCount);
                result.Ok = !token.IsCancellationRequested;
                if (result.Ok)
                {
                    result.Message = Loc.OkSyncStatus(result.FilesCopied, result.FilesSkipped, result.FilesSkippedLong);
                    rule.LastRunUtc = DateTime.UtcNow;
                    rule.LastStatus = result.Message;
                    AppLog.Info("Backup OK [" + rule.Name + "]: " + srcFull + " -> " + dest
                        + " (copied " + result.FilesCopied + ", unchanged " + result.FilesSkipped
                        + ", long-path skipped " + result.FilesSkippedLong + ")");
                }
                else
                {
                    result.Message = Loc.Cancelled;
                    rule.LastStatus = Loc.Cancelled;
                }
            }
            catch (OperationCanceledException)
            {
                result.Ok = false;
                result.Message = Loc.Cancelled;
                rule.LastStatus = Loc.Cancelled;
            }
            catch (Exception ex)
            {
                // If we already copied something, treat as partial OK rather than hard fail.
                if (result.FilesCopied > 0 || result.FilesSkipped > 0)
                {
                    result.Ok = true;
                    result.Message = Loc.OkSyncStatus(result.FilesCopied, result.FilesSkipped, result.FilesSkippedLong);
                    rule.LastRunUtc = DateTime.UtcNow;
                    rule.LastStatus = result.Message;
                    AppLog.Error("Backup partial [" + rule.Name + "]", ex);
                }
                else
                {
                    result.Ok = false;
                    result.Message = ex.Message;
                    rule.LastStatus = Loc.ErrorPrefix + ex.Message;
                    AppLog.Error("Backup fail [" + rule.Name + "]", ex);
                }
            }
            return result;
        }

        public static Task<List<BackupResult>> RunManyAsync(IEnumerable<BackupRule> rules, CancellationToken token,
            Action<BackupProgress> onProgress)
        {
            return Task.Run(() =>
            {
                var enabled = new List<BackupRule>();
                foreach (var r in rules)
                {
                    if (r != null && r.Enabled) enabled.Add(r);
                }
                var list = new List<BackupResult>();
                for (int i = 0; i < enabled.Count; i++)
                {
                    if (token.IsCancellationRequested) break;
                    list.Add(RunRule(enabled[i], token, onProgress, i, enabled.Count));
                }
                return list;
            }, token);
        }

        static void SyncTree(string src, string dest, CancellationToken token, BackupResult result,
            Action<BackupProgress> onProgress, string ruleId, string ruleName, int ruleIndex, int ruleCount)
        {
            Report(onProgress, ruleId, ruleName, ruleIndex, ruleCount, 0, 0, 0, 0, 0, 0, 0);
            TryCreateDir(dest);

            // Safe walk: skip branches Windows cannot open (usually MAX_PATH ~260).
            var allFiles = new List<string>();
            int lastScanReport = 0;
            CollectFilesSafe(src, allFiles, result, token, () =>
            {
                int n = allFiles.Count;
                if (n - lastScanReport < 64 && n > 0) return;
                lastScanReport = n;
                Report(onProgress, ruleId, ruleName, ruleIndex, ruleCount, 0, n, n, 0, 0, 0, 0);
            });
            Report(onProgress, ruleId, ruleName, ruleIndex, ruleCount, 0, allFiles.Count, allFiles.Count, 0, 0, 0, 0);

            var toCopyPaths = new List<string>();
            var toCopySizes = new List<long>();
            long bytesTotal = 0;
            int skipped = 0;
            for (int i = 0; i < allFiles.Count; i++)
            {
                token.ThrowIfCancellationRequested();
                string file = allFiles[i];
                string rel = GetRelative(src, file);
                string target = CombinePath(dest, rel);
                try
                {
                    if (IsSameFilePath(file, target))
                    {
                        skipped++;
                    }
                    else
                    {
                        long len = GetFileLength(file);
                        if (len < 0) len = 0;
                        toCopyPaths.Add(file);
                        toCopySizes.Add(len);
                        bytesTotal += len;
                    }
                }
                catch (Exception ex)
                {
                    if (IsPathTooLong(ex))
                    {
                        SkipLong(result, file);
                        continue;
                    }
                    throw;
                }
                if ((i & 31) == 0 || i == allFiles.Count - 1)
                    Report(onProgress, ruleId, ruleName, ruleIndex, ruleCount, 0, i + 1, allFiles.Count, 0, bytesTotal, 0, 0);
            }
            result.FilesSkipped = skipped;

            if (toCopyPaths.Count == 0)
            {
                Report(onProgress, ruleId, ruleName, ruleIndex, ruleCount, 1, 0, 0, 0, 0, 0, 0);
                return;
            }

            long bytesDone = 0;
            var sw = Stopwatch.StartNew();
            long lastReportMs = 0;
            // Rolling window so ETA is not stuck on a slow start / failed tiny files.
            long winStartMs = 0;
            long winBytes = 0;
            int winFiles = 0;
            double bps = 0;
            double fps = 0;
            int copyErrLogged = 0;

            for (int i = 0; i < toCopyPaths.Count; i++)
            {
                token.ThrowIfCancellationRequested();
                string file = toCopyPaths[i];
                long len = toCopySizes[i];
                string rel = GetRelative(src, file);
                string target = CombinePath(dest, rel);
                try
                {
                    // Path.GetDirectoryName throws PathTooLong on long dest paths — that
                    // skipped real copies and left the UI stuck on a few KB.
                    string parent = GetParentPath(target);
                    if (!string.IsNullOrEmpty(parent)) TryCreateDir(parent);

                    CopyFileLong(file, target);
                    try
                    {
                        DateTime mtime = GetLastWriteUtc(file);
                        SetLastWriteUtc(target, mtime);
                    }
                    catch { }
                    if (len <= 0)
                    {
                        long actual = GetFileLength(file);
                        if (actual <= 0) actual = GetFileLength(target);
                        if (actual > 0)
                        {
                            bytesTotal += actual;
                            len = actual;
                            toCopySizes[i] = actual;
                        }
                    }
                    result.FilesCopied++;
                    if (len > 0)
                    {
                        result.BytesCopied += len;
                        bytesDone += len;
                        winBytes += len;
                    }
                }
                catch (Exception ex)
                {
                    if (IsPathTooLong(ex))
                    {
                        SkipLong(result, file);
                    }
                    else
                    {
                        result.FilesSkipped++;
                        copyErrLogged++;
                        if (copyErrLogged <= 15)
                            AppLog.Error("copy file skip [" + ruleName + "]: " + file, ex);
                        else if (copyErrLogged == 16)
                            AppLog.Info("copy file skip [" + ruleName + "]: further errors omitted from log");
                    }
                    // Drop failed size from remaining total so ETA / MB stay honest.
                    if (len > 0)
                    {
                        bytesTotal -= len;
                        if (bytesTotal < bytesDone) bytesTotal = bytesDone;
                    }
                }
                winFiles++;

                long ms = sw.ElapsedMilliseconds;
                long winDt = ms - winStartMs;
                if (winDt >= 1500)
                {
                    bps = winDt > 0 ? (winBytes * 1000.0 / winDt) : 0;
                    fps = winDt > 0 ? (winFiles * 1000.0 / winDt) : 0;
                    winStartMs = ms;
                    winBytes = 0;
                    winFiles = 0;
                }
                else if (ms > 0)
                {
                    // Lifetime average as fallback between windows.
                    bps = bytesDone * 1000.0 / ms;
                    fps = (i + 1) * 1000.0 / ms;
                }

                if (ms - lastReportMs >= 120 || i == toCopyPaths.Count - 1)
                {
                    lastReportMs = ms;
                    Report(onProgress, ruleId, ruleName, ruleIndex, ruleCount, 1, i + 1, toCopyPaths.Count,
                        bytesDone, bytesTotal, bps, fps);
                }
            }
        }

        static void CollectFilesSafe(string dir, List<string> files, BackupResult result, CancellationToken token,
            Action onProgressTick)
        {
            token.ThrowIfCancellationRequested();
            string[] localFiles = null;
            try { localFiles = Directory.GetFiles(AsLongPath(dir)); }
            catch (Exception ex)
            {
                if (IsPathTooLong(ex)) { SkipLong(result, dir); return; }
                try { localFiles = Directory.GetFiles(dir); }
                catch (Exception ex2)
                {
                    if (IsPathTooLong(ex2)) SkipLong(result, dir);
                    else AppLog.Error("list files: " + dir, ex2);
                    return;
                }
            }
            if (localFiles != null)
            {
                for (int i = 0; i < localFiles.Length; i++)
                    files.Add(StripLongPrefix(localFiles[i]));
                if (onProgressTick != null) onProgressTick();
            }

            string[] localDirs = null;
            try { localDirs = Directory.GetDirectories(AsLongPath(dir)); }
            catch (Exception ex)
            {
                if (IsPathTooLong(ex)) { SkipLong(result, dir); return; }
                try { localDirs = Directory.GetDirectories(dir); }
                catch (Exception ex2)
                {
                    if (IsPathTooLong(ex2)) SkipLong(result, dir);
                    else AppLog.Error("list dirs: " + dir, ex2);
                    return;
                }
            }
            if (localDirs == null) return;
            for (int i = 0; i < localDirs.Length; i++)
            {
                string child = StripLongPrefix(localDirs[i]);
                try
                {
                    CollectFilesSafe(child, files, result, token, onProgressTick);
                }
                catch (Exception ex)
                {
                    if (IsPathTooLong(ex)) SkipLong(result, child);
                    else AppLog.Error("walk: " + child, ex);
                }
            }
        }

        static void SkipLong(BackupResult result, string path)
        {
            result.FilesSkippedLong++;
            if (result.FilesSkippedLong <= 20)
                AppLog.Info("Skip long path: " + path);
            else if (result.FilesSkippedLong == 21)
                AppLog.Info("Skip long path: … further long paths omitted from log");
        }

        static bool IsPathTooLong(Exception ex)
        {
            if (ex == null) return false;
            if (ex is PathTooLongException) return true;
            string m = ex.Message ?? "";
            if (m.IndexOf("260", StringComparison.Ordinal) >= 0) return true;
            if (m.IndexOf("248", StringComparison.Ordinal) >= 0) return true;
            if (m.IndexOf("длинн", StringComparison.OrdinalIgnoreCase) >= 0) return true;
            if (m.IndexOf("too long", StringComparison.OrdinalIgnoreCase) >= 0) return true;
            if (m.IndexOf("filename", StringComparison.OrdinalIgnoreCase) >= 0
                && m.IndexOf("long", StringComparison.OrdinalIgnoreCase) >= 0) return true;
            return false;
        }

        /// <summary>\\?\ prefix lets Windows go past the classic 260-char limit when possible.</summary>
        static string AsLongPath(string path)
        {
            if (string.IsNullOrEmpty(path)) return path;
            if (path.StartsWith(@"\\?\", StringComparison.Ordinal)) return path;
            if (path.StartsWith(@"\\", StringComparison.Ordinal))
                return @"\\?\UNC\" + path.Substring(2);
            return @"\\?\" + path;
        }

        static string StripLongPrefix(string path)
        {
            if (string.IsNullOrEmpty(path)) return path;
            if (path.StartsWith(@"\\?\UNC\", StringComparison.OrdinalIgnoreCase))
                return @"\\" + path.Substring(8);
            if (path.StartsWith(@"\\?\", StringComparison.Ordinal))
                return path.Substring(4);
            return path;
        }

        static void TryCreateDir(string path)
        {
            if (string.IsNullOrEmpty(path)) return;
            try { Directory.CreateDirectory(AsLongPath(path)); return; }
            catch { }
            try { Directory.CreateDirectory(path); }
            catch { }
        }

        static void CopyFileLong(string src, string dst)
        {
            try
            {
                File.Copy(AsLongPath(src), AsLongPath(dst), true);
                return;
            }
            catch (Exception ex)
            {
                if (!(ex is PathTooLongException) && !IsPathTooLong(ex)) throw;
            }
            File.Copy(src, dst, true);
        }

        static long GetFileLength(string path)
        {
            if (string.IsNullOrEmpty(path)) return -1;
            try
            {
                var fi = new FileInfo(path);
                if (fi.Exists) return fi.Length;
            }
            catch { }
            try
            {
                var fi = new FileInfo(AsLongPath(path));
                if (fi.Exists) return fi.Length;
            }
            catch { }
            try
            {
                using (var fs = new FileStream(AsLongPath(path), FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
                    return fs.Length;
            }
            catch { }
            try
            {
                using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
                    return fs.Length;
            }
            catch { }
            return -1;
        }

        static DateTime GetLastWriteUtc(string path)
        {
            try { return File.GetLastWriteTimeUtc(AsLongPath(path)); }
            catch
            {
                return File.GetLastWriteTimeUtc(path);
            }
        }

        static void SetLastWriteUtc(string path, DateTime utc)
        {
            try { File.SetLastWriteTimeUtc(AsLongPath(path), utc); }
            catch
            {
                try { File.SetLastWriteTimeUtc(path, utc); }
                catch { }
            }
        }

        /// <summary>Parent folder without Path.GetDirectoryName (throws on long paths).</summary>
        static string GetParentPath(string path)
        {
            if (string.IsNullOrEmpty(path)) return null;
            string p = path.TrimEnd('\\', '/');
            if (p.Length >= 2 && p[1] == ':' && p.Length <= 2) return null;
            int i = p.LastIndexOf('\\');
            int j = p.LastIndexOf('/');
            int k = i > j ? i : j;
            if (k <= 0) return null;
            if (k == 2 && p.Length >= 2 && p[1] == ':') return p.Substring(0, 3); // C:\
            return p.Substring(0, k);
        }

        static string CombinePath(string root, string rel)
        {
            if (string.IsNullOrEmpty(rel)) return root;
            if (string.IsNullOrEmpty(root)) return rel;
            char sep = '\\';
            string a = root.TrimEnd('\\', '/');
            string b = rel.TrimStart('\\', '/');
            return a + sep + b;
        }

        static bool IsSameFilePath(string srcPath, string destPath)
        {
            try
            {
                string lp = AsLongPath(destPath);
                if (!File.Exists(lp) && !File.Exists(destPath)) return false;
                var src = new FileInfo(AsLongPath(srcPath));
                FileInfo dst;
                try { dst = new FileInfo(lp); if (!dst.Exists) dst = new FileInfo(destPath); }
                catch { dst = new FileInfo(destPath); }
                if (!dst.Exists) return false;
                if (src.Length != dst.Length) return false;
                long delta = Math.Abs(src.LastWriteTimeUtc.Ticks - dst.LastWriteTimeUtc.Ticks);
                return delta <= TimeToleranceTicks;
            }
            catch
            {
                return false;
            }
        }

        static void Report(Action<BackupProgress> onProgress, string ruleId, string ruleName, int ruleIndex, int ruleCount,
            int phase, int filesDone, int filesTotal, long bytesDone, long bytesTotal, double bps, double fps)
        {
            if (onProgress == null) return;
            onProgress(new BackupProgress
            {
                RuleId = ruleId,
                RuleName = ruleName,
                RuleIndex = ruleIndex,
                RuleCount = ruleCount,
                Phase = phase,
                FilesDone = filesDone,
                FilesTotal = filesTotal,
                BytesDone = bytesDone,
                BytesTotal = bytesTotal,
                BytesPerSec = bps,
                FilesPerSec = fps
            });
        }

        static string GetRelative(string root, string path)
        {
            string r = root.TrimEnd('\\', '/');
            if (path.Length <= r.Length) return "";
            return path.Substring(r.Length).TrimStart('\\', '/');
        }
    }
}
