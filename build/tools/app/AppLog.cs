using System;
using System.IO;
using System.Text;

namespace TiaBackup
{
    static class AppLog
    {
        static readonly object Gate = new object();
        const long MaxBytes = 1L * 1024 * 1024; // ~1 MB
        const int KeepLines = 2500;
        const int TrimEveryWrites = 80;
        static int _writesSinceTrim;

        public static void Info(string message)
        {
            Write("INFO", message);
        }

        public static void Error(string message, Exception ex = null)
        {
            Write("ERROR", ex == null ? message : message + ": " + ex.Message);
        }

        static void Write(string level, string message)
        {
            try
            {
                Directory.CreateDirectory(AppPaths.DataDir);
                string line = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " [" + level + "] " + message;
                lock (Gate)
                {
                    File.AppendAllText(AppPaths.LogFile, line + Environment.NewLine, Encoding.UTF8);
                    _writesSinceTrim++;
                    if (_writesSinceTrim >= TrimEveryWrites)
                    {
                        _writesSinceTrim = 0;
                        TrimIfNeeded();
                    }
                }
            }
            catch { }
        }

        static void TrimIfNeeded()
        {
            try
            {
                if (!File.Exists(AppPaths.LogFile)) return;
                var fi = new FileInfo(AppPaths.LogFile);
                if (fi.Length < MaxBytes) return;

                string[] lines = File.ReadAllLines(AppPaths.LogFile, Encoding.UTF8);
                if (lines.Length <= KeepLines) return;

                int start = lines.Length - KeepLines;
                var sb = new StringBuilder(KeepLines * 80);
                sb.AppendLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                    + " [INFO] — journal trimmed, kept last " + KeepLines + " lines —");
                for (int i = start; i < lines.Length; i++)
                    sb.AppendLine(lines[i]);
                File.WriteAllText(AppPaths.LogFile, sb.ToString(), Encoding.UTF8);
            }
            catch { }
        }

        public static string Tail(int maxLines)
        {
            try
            {
                if (!File.Exists(AppPaths.LogFile)) return "";
                string[] lines;
                lock (Gate) lines = File.ReadAllLines(AppPaths.LogFile, Encoding.UTF8);
                // Newest first so the journal opens on the latest events.
                int start = Math.Max(0, lines.Length - maxLines);
                var sb = new StringBuilder();
                for (int i = lines.Length - 1; i >= start; i--) sb.AppendLine(lines[i]);
                return sb.ToString();
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
    }
}
