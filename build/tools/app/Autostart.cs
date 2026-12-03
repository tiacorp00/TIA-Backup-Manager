using System;
using Microsoft.Win32;

namespace TiaBackup
{
    static class Autostart
    {
        const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
        const string ValueName = "TIA Backup";

        public static void Apply(bool enable, string exePath)
        {
            try
            {
                using (var key = Registry.CurrentUser.OpenSubKey(RunKey, true))
                {
                    if (key == null) return;
                    if (enable)
                        key.SetValue(ValueName, "\"" + exePath + "\" --autostart");
                    else if (key.GetValue(ValueName) != null)
                        key.DeleteValue(ValueName);
                }
            }
            catch (Exception ex)
            {
                AppLog.Error("autostart", ex);
            }
        }

        public static bool IsEnabled()
        {
            try
            {
                using (var key = Registry.CurrentUser.OpenSubKey(RunKey, false))
                {
                    if (key == null) return false;
                    return key.GetValue(ValueName) != null;
                }
            }
            catch { return false; }
        }
    }
}
