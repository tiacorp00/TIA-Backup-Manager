using System;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace TiaBackup
{
    sealed class LegalForm : Form
    {
        public bool Accepted { get; private set; }

        public LegalForm(bool requireAccept)
        {
            Text = Loc.PrivacyTitle;
            ClientSize = new Size(720, 600);
            StartPosition = requireAccept ? FormStartPosition.CenterScreen : FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = requireAccept;
            Theme.StyleForm(this);
            try
            {
                string ico = Path.Combine(AppPaths.BrandingDir, "app.ico");
                if (File.Exists(ico)) Icon = new Icon(ico);
            }
            catch { }

            const int x = 28;
            int w = ClientSize.Width - x * 2;

            Controls.Add(new Label
            {
                Text = Loc.AppName,
                Font = Theme.Title,
                ForeColor = Theme.Accent,
                AutoSize = true,
                Location = new Point(x - 2, 18)
            });
            Controls.Add(new Label
            {
                Text = "Copyright © 2026 TIA Corporation Global Technology Systems, Toporov Igor Aleksandrovich",
                Font = Theme.Small,
                ForeColor = Theme.Muted,
                AutoSize = true,
                Location = new Point(x, 52)
            });

            var card = new RoundPanel
            {
                Location = new Point(x, 84),
                Size = new Size(w, requireAccept ? 396 : 436),
                Padding = new Padding(18, 14, 6, 14)
            };
            var box = new TextBox
            {
                Dock = DockStyle.Fill,
                Multiline = true,
                ReadOnly = true,
                TabStop = false,
                ScrollBars = ScrollBars.Vertical,
                BorderStyle = BorderStyle.None,
                BackColor = Theme.Panel,
                ForeColor = Theme.Text,
                Font = Theme.Ui,
                Text = LegalText.LoadPrivacy()
            };
            Theme.DarkScrollbars(box);
            card.Controls.Add(box);
            Controls.Add(card);

            int buttonsY = ClientSize.Height - 62;
            if (requireAccept)
            {
                var chk = new DarkCheckBox
                {
                    Style = CheckStyle.Box,
                    Text = Loc.PrivacyAccept,
                    Location = new Point(x, card.Bottom + 16)
                };
                var ok = Theme.MakeButton(Loc.Continue, true);
                ok.Enabled = false;
                ok.Click += (s, e) =>
                {
                    Accepted = true;
                    DialogResult = DialogResult.OK;
                    Close();
                };
                var cancel = Theme.MakeButton(Loc.Exit, false);
                cancel.Click += (s, e) =>
                {
                    Accepted = false;
                    DialogResult = DialogResult.Cancel;
                    Close();
                };
                chk.CheckedChanged += (s, e) => { ok.Enabled = chk.Checked; };
                Controls.Add(chk);
                Controls.Add(cancel);
                Controls.Add(ok);
                ok.Location = new Point(ClientSize.Width - x - ok.PreferredSize.Width, buttonsY);
                cancel.Location = new Point(ok.Left - 10 - cancel.PreferredSize.Width, buttonsY);
                Shown += (s, e) => { box.Select(0, 0); chk.Focus(); };
            }
            else
            {
                var close = Theme.MakeButton(Loc.Close, true);
                close.Click += (s, e) => Close();
                Controls.Add(close);
                close.Location = new Point(ClientSize.Width - x - close.PreferredSize.Width, buttonsY);
                CancelButton = close;
                Shown += (s, e) => { box.Select(0, 0); close.Focus(); };
            }
        }
    }

    static class LegalText
    {
        public static string LoadPrivacy()
        {
            try
            {
                string file = Loc.IsEn ? "privacy_policy.en.txt" : "privacy_policy.txt";
                string path = Path.Combine(Path.Combine(AppPaths.Root, "legal"), file);
                if (File.Exists(path))
                    return File.ReadAllText(path, Encoding.UTF8).Replace("\r\n", "\n").Replace("\n", "\r\n");
                // Fallback to the other language if preferred file is missing.
                string alt = Loc.IsEn ? "privacy_policy.txt" : "privacy_policy.en.txt";
                string altPath = Path.Combine(Path.Combine(AppPaths.Root, "legal"), alt);
                if (File.Exists(altPath))
                    return File.ReadAllText(altPath, Encoding.UTF8).Replace("\r\n", "\n").Replace("\n", "\r\n");
            }
            catch { }
            return Loc.PrivacyFallback;
        }
    }
}
