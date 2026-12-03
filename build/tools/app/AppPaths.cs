using System;
using System.IO;

namespace TiaBackup
{
    static class AppPaths
    {
        public static string Root { get; private set; }
        public static string DataDir { get; private set; }
        public static string SettingsFile { get; private set; }
        public static string LogFile { get; private set; }
        public static string BrandingDir { get; private set; }
        public static string VersionFile { get; private set; }

        public static void Init(string baseDir)
        {
            Root = baseDir;
            DataDir = Path.Combine(Root, "data");
            SettingsFile = Path.Combine(DataDir, "settings.json");
            LogFile = Path.Combine(DataDir, "backup.log");
            BrandingDir = Path.Combine(Root, "branding");
            VersionFile = Path.Combine(Root, "version.json");
            Directory.CreateDirectory(DataDir);
        }
    }
}
