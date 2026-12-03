using System;
using System.Collections.Generic;

namespace TiaBackup
{
    enum TriggerKind
    {
        Manual = 0,
        BeforeShutdown = 1,
        AfterStartup = 2,
        Schedule = 3
    }

    sealed class BackupRule
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string SourcePath { get; set; }
        public string DestPath { get; set; }
        public bool Enabled { get; set; }
        public TriggerKind Trigger { get; set; }
        /// <summary>HH:mm for Schedule trigger.</summary>
        public string Time { get; set; }
        /// <summary>0=Sun..6=Sat; empty = every day.</summary>
        public List<int> Days { get; set; }
        public DateTime? LastRunUtc { get; set; }
        public string LastStatus { get; set; }

        public static BackupRule CreateNew()
        {
            return new BackupRule
            {
                Id = Guid.NewGuid().ToString("N"),
                Name = Loc.NewRuleName,
                SourcePath = "",
                DestPath = "",
                Enabled = true,
                Trigger = TriggerKind.Manual,
                Time = "21:00",
                Days = new List<int>(),
                LastStatus = ""
            };
        }
    }

    sealed class AppSettings
    {
        public List<BackupRule> Rules { get; set; }
        public bool RunInTray { get; set; }
        public bool StartWithWindows { get; set; }
        public bool NotifyOnFinish { get; set; }
        public bool PrivacyAccepted { get; set; }
        /// <summary>User was already asked to add Windows Defender/Firewall exclusions.</summary>
        public bool DefenderExcludeAsked { get; set; }
        public bool DefenderExcludeOk { get; set; }
        /// <summary>"ru" (default) or "en".</summary>
        public string Language { get; set; }

        public static AppSettings Default()
        {
            return new AppSettings
            {
                Rules = new List<BackupRule>(),
                RunInTray = true,
                StartWithWindows = true,
                NotifyOnFinish = true,
                PrivacyAccepted = false,
                DefenderExcludeAsked = false,
                DefenderExcludeOk = false,
                Language = "ru"
            };
        }
    }
}
