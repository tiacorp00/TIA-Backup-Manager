using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace TiaBackup
{
    enum ExcludeResult
    {
        Ok,
        Cancelled,
        Failed
    }

    /// <summary>
    /// Adds the app folder/exe to Windows Defender exclusions and a Firewall allow rule.
    /// Requires UAC elevation. Does not affect third-party AV (Avast, Kaspersky, …).
    /// </summary>
    static class DefenderExclude
    {
        public static ExcludeResult TryAdd(IWin32Window owner)
        {
            string appDir = (AppPaths.Root ?? "").TrimEnd('\\', '/');
            string exe = Application.ExecutablePath;
            if (string.IsNullOrEmpty(appDir) || string.IsNullOrEmpty(exe) || !File.Exists(exe))
                return ExcludeResult.Failed;

            string scriptPath = Path.Combine(AppPaths.DataDir, "add-exclusions.ps1");
            try
            {
                var sb = new StringBuilder();
                sb.AppendLine("$ErrorActionPreference = 'Continue'");
                sb.AppendLine("$path = '" + EscapePs(appDir) + "'");
                sb.AppendLine("$exe  = '" + EscapePs(exe) + "'");
                sb.AppendLine("$name = '" + EscapePs(Path.GetFileName(exe)) + "'");
                sb.AppendLine("try { Add-MpPreference -ExclusionPath $path } catch {}");
                sb.AppendLine("try { Add-MpPreference -ExclusionProcess $name } catch {}");
                sb.AppendLine("try { netsh advfirewall firewall delete rule name=\"TIA Backup\" | Out-Null } catch {}");
                sb.AppendLine("try { netsh advfirewall firewall add rule name=\"TIA Backup\" dir=in action=allow program=$exe enable=yes profile=any | Out-Null } catch {}");
                sb.AppendLine("try { netsh advfirewall firewall add rule name=\"TIA Backup\" dir=out action=allow program=$exe enable=yes profile=any | Out-Null } catch {}");
                sb.AppendLine("exit 0");
                File.WriteAllText(scriptPath, sb.ToString(), new UTF8Encoding(false));
            }
            catch (Exception ex)
            {
                AppLog.Error("write exclusions script", ex);
                return ExcludeResult.Failed;
            }

            var psi = new ProcessStartInfo
            {
                FileName = "powershell.exe",
                Arguments = "-NoProfile -ExecutionPolicy Bypass -WindowStyle Hidden -File \"" + scriptPath + "\"",
                UseShellExecute = true,
                Verb = "runas",
                WindowStyle = ProcessWindowStyle.Hidden
            };

            try
            {
                using (var p = Process.Start(psi))
                {
                    if (p == null) return ExcludeResult.Failed;
                    p.WaitForExit(120000);
                    if (!p.HasExited) return ExcludeResult.Failed;
                    AppLog.Info("Windows exclusions applied (Defender + Firewall), exit=" + p.ExitCode);
                    return ExcludeResult.Ok;
                }
            }
            catch (Win32Exception)
            {
                return ExcludeResult.Cancelled;
            }
            catch (Exception ex)
            {
                AppLog.Error("Windows exclusions", ex);
                return ExcludeResult.Failed;
            }
        }

        static string EscapePs(string s)
        {
            if (s == null) return "";
            return s.Replace("'", "''");
        }
    }
}
