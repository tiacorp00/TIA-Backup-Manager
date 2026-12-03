using System;
using System.Threading;
using System.Windows.Forms;

namespace TiaBackup
{
    static class Program
    {
        const string MutexName = @"Local\TIABackup-8F2C1A90-4B7E-4D11-9C33-1E6A0B9D2F44";

        [STAThread]
        static int Main(string[] args)
        {
            AppPaths.Init(AppDomain.CurrentDomain.BaseDirectory);
            AppLog.Info("start");

            bool autostart = false;
            bool stop = false;
            foreach (string raw in args)
            {
                string a = (raw ?? "").Trim().ToLowerInvariant();
                if (a == "--autostart" || a == "--hidden" || a == "--tray") autostart = true;
                else if (a == "--stop") stop = true;
            }

            bool owned;
            var mutex = new Mutex(true, MutexName, out owned);
            if (!owned)
            {
                if (!autostart)
                {
                    // Second instance: just exit (first already running in tray).
                    try
                    {
                        var prev = JsonStore.Load();
                        Loc.Set(prev.Language);
                    }
                    catch { }
                    MessageBox.Show(Loc.AlreadyRunning, Loc.AppName,
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                mutex.Dispose();
                return 0;
            }

            if (stop)
            {
                mutex.Dispose();
                return 0;
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.ThreadException += (s, e) => AppLog.Error("ui", e.Exception);
            AppDomain.CurrentDomain.UnhandledException += (s, e) =>
                AppLog.Error("unhandled", e.ExceptionObject as Exception);

            try
            {
                var settings = JsonStore.Load();
                Loc.Set(settings.Language);
                if (!settings.PrivacyAccepted)
                {
                    using (var legal = new LegalForm(requireAccept: true))
                    {
                        if (legal.ShowDialog() != DialogResult.OK || !legal.Accepted)
                            return 0;
                    }
                    settings.PrivacyAccepted = true;
                    JsonStore.Save(settings);
                }

                var form = new MainForm(autostart);
                Application.Run(form);
            }
            finally
            {
                try { mutex.ReleaseMutex(); } catch { }
                mutex.Dispose();
            }
            return 0;
        }
    }
}
