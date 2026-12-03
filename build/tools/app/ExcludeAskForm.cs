using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace TiaBackup
{
    sealed class ExcludeAskForm : Form
    {
        public bool Accepted { get; private set; }

        public ExcludeAskForm()
        {
            Text = Loc.ExcludeAskTitle;
            ClientSize = new Size(560, 320);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            Theme.StyleForm(this);
            try
            {
                string ico = Path.Combine(AppPaths.BrandingDir, "app.ico");
                if (File.Exists(ico)) Icon = new Icon(ico);
            }
            catch { }

            const int x = 24;
            int w = ClientSize.Width - x * 2;

            Controls.Add(new Label
            {
                Text = Loc.ExcludeAskTitle,
                Font = Theme.CardTitle,
                ForeColor = Theme.Text,
                AutoSize = true,
                Location = new Point(x, 18)
            });

            var body = new Label
            {
                Text = Loc.ExcludeAskBody,
                Font = Theme.Ui,
                ForeColor = Theme.Muted,
                AutoSize = false,
                Location = new Point(x, 52),
                Size = new Size(w, 110)
            };
            Controls.Add(body);

            string path = (AppPaths.Root ?? "").TrimEnd('\\', '/');
            var pathLbl = new Label
            {
                Text = path,
                Font = Theme.SmallSemi,
                ForeColor = Theme.Accent,
                AutoSize = false,
                AutoEllipsis = true,
                Cursor = Cursors.Hand,
                Location = new Point(x, 168),
                Size = new Size(w, 22)
            };
            var restoreTimer = new Timer { Interval = 2000 };
            restoreTimer.Tick += (s, e) =>
            {
                restoreTimer.Stop();
                if (pathLbl.IsDisposed) return;
                pathLbl.Text = path;
                pathLbl.ForeColor = Theme.Accent;
            };
            pathLbl.Click += (s, e) =>
            {
                try
                {
                    Clipboard.SetText(path);
                    pathLbl.ForeColor = Theme.Ok;
                    pathLbl.Text = Loc.ExcludePathCopied;
                    restoreTimer.Stop();
                    restoreTimer.Start();
                }
                catch { }
            };
            FormClosed += (s, e) => { restoreTimer.Stop(); restoreTimer.Dispose(); };
            Controls.Add(pathLbl);

            Controls.Add(new Label
            {
                Text = Loc.ExcludePathTip,
                Font = Theme.Small,
                ForeColor = Theme.Muted,
                AutoSize = true,
                Location = new Point(x, 194)
            });

            var no = Theme.MakeButton(Loc.ExcludeAskNo, false);
            no.Location = new Point(ClientSize.Width - 18 - no.Width, ClientSize.Height - 58);
            no.Click += (s, e) => { Accepted = false; DialogResult = DialogResult.Cancel; Close(); };

            var yes = Theme.MakeButton(Loc.ExcludeAskYes, true);
            yes.Glyph = GlyphKind.Shield;
            yes.Size = yes.PreferredSize;
            yes.Location = new Point(no.Left - 10 - yes.Width, no.Top);
            yes.Click += (s, e) => { Accepted = true; DialogResult = DialogResult.OK; Close(); };

            no.Size = no.PreferredSize;
            no.Location = new Point(ClientSize.Width - 18 - no.Width, ClientSize.Height - 58);
            yes.Location = new Point(no.Left - 10 - yes.Width, no.Top);

            Controls.Add(yes);
            Controls.Add(no);
            CancelButton = no;
            AcceptButton = yes;
        }
    }
}
