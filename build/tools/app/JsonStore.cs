using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Web.Script.Serialization;

namespace TiaBackup
{
    static class JsonStore
    {
        static readonly JavaScriptSerializer Ser = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };

        public static AppSettings Load()
        {
            try
            {
                if (!File.Exists(AppPaths.SettingsFile)) return AppSettings.Default();
                string json = File.ReadAllText(AppPaths.SettingsFile, Encoding.UTF8);
                var s = Ser.Deserialize<AppSettings>(json);
                if (s == null) return AppSettings.Default();
                if (s.Rules == null) s.Rules = new List<BackupRule>();
                if (string.IsNullOrEmpty(s.Language) || (s.Language != "en" && s.Language != "ru"))
                    s.Language = "ru";
                foreach (var r in s.Rules)
                {
                    if (r.Days == null) r.Days = new List<int>();
                    if (string.IsNullOrEmpty(r.Id)) r.Id = Guid.NewGuid().ToString("N");
                    if (string.IsNullOrEmpty(r.Time)) r.Time = "21:00";
                }
                return s;
            }
            catch (Exception ex)
            {
                AppLog.Error("load settings", ex);
                return AppSettings.Default();
            }
        }

        public static void Save(AppSettings settings)
        {
            Directory.CreateDirectory(AppPaths.DataDir);
            string json = Ser.Serialize(settings);
            string tmp = AppPaths.SettingsFile + ".tmp";
            File.WriteAllText(tmp, json, new UTF8Encoding(false));
            if (File.Exists(AppPaths.SettingsFile))
            {
                string bak = AppPaths.SettingsFile + ".bak";
                try { File.Copy(AppPaths.SettingsFile, bak, true); } catch { }
                File.Delete(AppPaths.SettingsFile);
            }
            File.Move(tmp, AppPaths.SettingsFile);
        }

        public static string ReadVersion()
        {
            try
            {
                if (!File.Exists(AppPaths.VersionFile)) return "1.0.0";
                var map = Ser.Deserialize<Dictionary<string, object>>(
                    File.ReadAllText(AppPaths.VersionFile, Encoding.UTF8));
                if (map != null && map.ContainsKey("version"))
                    return Convert.ToString(map["version"]) ?? "1.0.0";
            }
            catch { }
            return "1.0.0";
        }

    }
}
