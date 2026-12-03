using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace TiaBackup
{
    sealed class GuideForm : Form
    {
        public GuideForm()
        {
            Text = Loc.GuideTitle;
            ClientSize = new Size(720, 600);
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

            const int x = 28;
            int w = ClientSize.Width - x * 2;

            Controls.Add(new Label
            {
                Text = Loc.GuideTitle,
                Font = Theme.Title,
                ForeColor = Theme.Text,
                AutoSize = true,
                Location = new Point(x - 2, 18)
            });
            Controls.Add(new Label
            {
                Text = Loc.GuideSubtitle,
                Font = Theme.Small,
                ForeColor = Theme.Muted,
                AutoSize = true,
                Location = new Point(x, 52)
            });

            var card = new RoundPanel
            {
                Location = new Point(x, 84),
                Size = new Size(w, 436),
                Padding = new Padding(18, 14, 6, 14)
            };
            var box = new RichTextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                TabStop = false,
                BorderStyle = BorderStyle.None,
                BackColor = Theme.Panel,
                ForeColor = Theme.Text,
                Font = Theme.Ui,
                DetectUrls = false,
                ScrollBars = RichTextBoxScrollBars.Vertical
            };
            FillGuide(box);
            Theme.DarkScrollbars(box);
            card.Controls.Add(box);
            Controls.Add(card);

            var close = Theme.MakeButton(Loc.Close, true);
            close.Click += (s, e) => Close();
            Controls.Add(close);
            close.Location = new Point(ClientSize.Width - x - close.PreferredSize.Width, ClientSize.Height - 62);
            CancelButton = close;
            Shown += (s, e) => { box.Select(0, 0); close.Focus(); };
        }

        static void FillGuide(RichTextBox box)
        {
            box.Clear();
            using (var bodyFont = new Font(Theme.Ui.FontFamily, Theme.Ui.Size, FontStyle.Regular))
            using (var headFont = new Font(Theme.Ui.FontFamily, Theme.Ui.Size + 1.5f, FontStyle.Bold))
            using (var subFont = new Font(Theme.Ui.FontFamily, Theme.Ui.Size, FontStyle.Bold))
            {
                string[] lines = Loc.GuideBody.Replace("\r\n", "\n").Split('\n');
                for (int i = 0; i < lines.Length; i++)
                {
                    string line = lines[i];
                    bool heading = line.StartsWith("# ", StringComparison.Ordinal);
                    if (heading) line = line.Substring(2);

                    if (heading)
                    {
                        Append(box, line, headFont, Theme.Accent);
                    }
                    else if (line.StartsWith("**", StringComparison.Ordinal))
                    {
                        int end = line.IndexOf("**", 2, StringComparison.Ordinal);
                        if (end > 2)
                        {
                            string label = line.Substring(2, end - 2);
                            string rest = line.Substring(end + 2);
                            Append(box, label, subFont, Theme.Text);
                            Append(box, rest, bodyFont, Theme.Text);
                        }
                        else Append(box, line, bodyFont, Theme.Text);
                    }
                    else
                    {
                        Append(box, line, bodyFont, Theme.Text);
                    }
                    if (i < lines.Length - 1) Append(box, "\r\n", bodyFont, Theme.Text);
                }
            }
            box.SelectionStart = 0;
            box.SelectionLength = 0;
        }

        static void Append(RichTextBox box, string text, Font font, Color color)
        {
            box.SelectionStart = box.TextLength;
            box.SelectionLength = 0;
            box.SelectionFont = font;
            box.SelectionColor = color;
            box.AppendText(text);
        }
    }
}
