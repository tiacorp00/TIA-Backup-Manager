using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

namespace TiaBackup
{
    /// <summary>
    /// Watches clock for scheduled rules and Windows session-end for "before shutdown".
    /// </summary>
    sealed class ScheduleWatcher : IDisposable
    {
        readonly Func<AppSettings> _getSettings;
        readonly Action<IEnumerable<BackupRule>, string> _runRules;
        readonly System.Windows.Forms.Timer _timer;
        readonly HashSet<string> _firedSlots = new HashSet<string>();
        bool _shutdownBackupStarted;

        public ScheduleWatcher(Func<AppSettings> getSettings, Action<IEnumerable<BackupRule>, string> runRules)
        {
            _getSettings = getSettings;
            _runRules = runRules;
            _timer = new System.Windows.Forms.Timer { Interval = 15000 };
            _timer.Tick += OnTick;
            SystemEvents.SessionEnding += OnSessionEnding;
            SystemEvents.PowerModeChanged += OnPowerModeChanged;
        }

        public void Start() { _timer.Start(); }
        public void Stop() { _timer.Stop(); }

        void OnTick(object sender, EventArgs e)
        {
            var settings = _getSettings();
            if (settings == null || settings.Rules == null) return;

            var now = DateTime.Now;
            string dayKey = now.ToString("yyyy-MM-dd");
            // Cleanup old slot keys once a day boundary passes.
            _firedSlots.RemoveWhere(k => !k.StartsWith(dayKey, StringComparison.Ordinal));

            int dow = (int)now.DayOfWeek; // 0=Sun
            var due = new List<BackupRule>();
            foreach (var r in settings.Rules)
            {
                if (r == null || !r.Enabled || r.Trigger != TriggerKind.Schedule) continue;
                if (r.Days != null && r.Days.Count > 0 && !r.Days.Contains(dow)) continue;
                DateTime at;
                if (!DateTime.TryParseExact(r.Time ?? "", "HH:mm", CultureInfo.InvariantCulture,
                        DateTimeStyles.None, out at)) continue;
                var slot = new DateTime(now.Year, now.Month, now.Day, at.Hour, at.Minute, 0);
                if (now < slot || now > slot.AddMinutes(2)) continue;
                string key = dayKey + "|" + r.Id + "|" + r.Time;
                if (_firedSlots.Contains(key)) continue;
                _firedSlots.Add(key);
                due.Add(r);
            }
            if (due.Count > 0) _runRules(due, Loc.ReasonSchedule);
        }

        void OnSessionEnding(object sender, SessionEndingEventArgs e)
        {
            if (_shutdownBackupStarted) return;
            var settings = _getSettings();
            if (settings == null || settings.Rules == null) return;
            var due = settings.Rules
                .Where(r => r != null && r.Enabled && r.Trigger == TriggerKind.BeforeShutdown)
                .ToList();
            if (due.Count == 0) return;
            _shutdownBackupStarted = true;
            AppLog.Info("Session ending — running before-shutdown backups (" + due.Count + ")");
            // Run synchronously so copies start before process dies. Large folders may be truncated by OS timeout.
            foreach (var r in due)
            {
                try { BackupEngine.RunRule(r, CancellationToken.None, null); }
                catch (Exception ex) { AppLog.Error("shutdown backup", ex); }
            }
            try { JsonStore.Save(settings); } catch { }
        }

        void OnPowerModeChanged(object sender, PowerModeChangedEventArgs e)
        {
            // Reserved for future suspend/resume hooks.
        }

        public void RunStartupRules()
        {
            var settings = _getSettings();
            if (settings == null || settings.Rules == null) return;
            var due = settings.Rules
                .Where(r => r != null && r.Enabled && r.Trigger == TriggerKind.AfterStartup)
                .ToList();
            if (due.Count > 0) _runRules(due, Loc.ReasonStartup);
        }

        public void Dispose()
        {
            _timer.Stop();
            _timer.Dispose();
            SystemEvents.SessionEnding -= OnSessionEnding;
            SystemEvents.PowerModeChanged -= OnPowerModeChanged;
        }
    }
}
