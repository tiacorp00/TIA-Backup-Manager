using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace TiaBackup
{
    sealed class RuleEditForm : Form
    {
        static readonly int[] DayOrder = { 1, 2, 3, 4, 5, 6, 0 };

        readonly BackupRule _rule;
        readonly DarkInput _name;
        readonly DarkInput _source;
        readonly DarkInput _dest;
        readonly DarkInput _time;
        readonly DarkCheckBox[] _triggerChips = new DarkCheckBox[4];
        readonly DarkCheckBox[] _dayBoxes = new DarkCheckBox[7];
        readonly Panel _schedulePanel;
        int _trigger;

        public RuleEditForm(BackupRule rule)
        {
            _rule = rule;
            Text = Loc.EditTitle;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MinimizeBox = false;
            MaximizeBox = false;
            ShowInTaskbar = false;
            ClientSize = new Size(640, 584);
            Theme.StyleForm(this);
            try
            {
                string ico = Path.Combine(AppPaths.BrandingDir, "app.ico");
                if (File.Exists(ico)) Icon = new Icon(ico);
            }
            catch { }

            const int x = 28;
            int w = ClientSize.Width - x * 2;
            string[] triggerNames = Loc.TriggerNames;
            string[] dayNames = Loc.DayShort;

            Controls.Add(new Label
            {
                Text = Loc.EditTitle,
                Font = Theme.Title,
                ForeColor = Theme.Text,
                AutoSize = true,
                Location = new Point(x - 2, 18)
            });

            AddCaption(Loc.CapName, x, 90);
            _name = new DarkInput { Location = new Point(x, 112), Size = new Size(w, 40), Placeholder = Loc.NamePlaceholder };
            _name.Text = rule.Name ?? "";
            Controls.Add(_name);

            AddCaption(Loc.CapSource, x, 166);
            _source = new DarkInput { Location = new Point(x, 188), Size = new Size(w - 50, 40), Placeholder = "C:\\Projects\\MyApp" };
            _source.Text = rule.SourcePath ?? "";
            Controls.Add(_source);
            AddBrowse(_source, x + w - 40, 188);

            AddCaption(Loc.CapDest, x, 242);
            _dest = new DarkInput { Location = new Point(x, 264), Size = new Size(w - 50, 40), Placeholder = "D:\\Backups" };
            _dest.Text = rule.DestPath ?? "";
            Controls.Add(_dest);
            AddBrowse(_dest, x + w - 40, 264);

            AddCaption(Loc.CapWhen, x, 320);
            var triggerFlow = new FlowLayoutPanel
            {
                Location = new Point(x, 342),
                Size = new Size(w, 44),
                BackColor = Theme.Bg,
                WrapContents = false,
                Margin = Padding.Empty
            };
            for (int i = 0; i < triggerNames.Length; i++)
            {
                int index = i;
                var chip = new DarkCheckBox
                {
                    Style = CheckStyle.Chip,
                    Text = triggerNames[i],
                    AutoCheck = false,
                    Margin = new Padding(0, 0, 8, 0)
                };
                chip.Click += (s, e) => SelectTrigger(index);
                _triggerChips[i] = chip;
                triggerFlow.Controls.Add(chip);
            }
            Controls.Add(triggerFlow);

            _schedulePanel = new Panel
            {
                Location = new Point(x, 398),
                Size = new Size(w, 80),
                BackColor = Theme.Bg
            };
            _schedulePanel.Controls.Add(new Label
            {
                Text = Loc.CapTime,
                Font = Theme.Small,
                ForeColor = Theme.Muted,
                AutoSize = true,
                Location = new Point(0, 0)
            });
            _time = new DarkInput { Location = new Point(0, 22), Size = new Size(96, 40), Placeholder = "21:00" };
            _time.Text = string.IsNullOrEmpty(rule.Time) ? "21:00" : rule.Time;
            _schedulePanel.Controls.Add(_time);
            _schedulePanel.Controls.Add(new Label
            {
                Text = Loc.CapDays,
                Font = Theme.Small,
                ForeColor = Theme.Muted,
                AutoSize = true,
                Location = new Point(116, 0)
            });
            var daysFlow = new FlowLayoutPanel
            {
                Location = new Point(116, 22),
                Size = new Size(w - 116, 44),
                BackColor = Theme.Bg,
                WrapContents = false
            };
            var selected = new HashSet<int>(rule.Days ?? new List<int>());
            foreach (int d in DayOrder)
            {
                var chip = new DarkCheckBox
                {
                    Style = CheckStyle.Chip,
                    Text = dayNames[d],
                    Checked = selected.Count == 0 || selected.Contains(d),
                    Margin = new Padding(0, 0, 6, 0)
                };
                _dayBoxes[d] = chip;
                daysFlow.Controls.Add(chip);
            }
            _schedulePanel.Controls.Add(daysFlow);
            Controls.Add(_schedulePanel);

            var save = Theme.MakeButton(Loc.Save, true);
            save.Glyph = GlyphKind.Check;
            save.Click += (s, e) => SaveAndClose();
            var cancel = Theme.MakeButton(Loc.Cancel, false);
            cancel.DialogResult = DialogResult.Cancel;
            Controls.Add(save);
            Controls.Add(cancel);
            save.Location = new Point(ClientSize.Width - x - save.PreferredSize.Width, ClientSize.Height - 64);
            cancel.Location = new Point(save.Left - 10 - cancel.PreferredSize.Width, ClientSize.Height - 64);
            CancelButton = cancel;

            SelectTrigger((int)rule.Trigger);
        }

        void AddCaption(string text, int x, int y)
        {
            Controls.Add(new Label
            {
                Text = text,
                Font = Theme.Small,
                ForeColor = Theme.Muted,
                AutoSize = true,
                Location = new Point(x, y)
            });
        }

        void AddBrowse(DarkInput target, int x, int y)
        {
            var b = Theme.MakeIconButton(GlyphKind.Folder, false, false);
            b.Location = new Point(x, y);
            b.Click += (s, e) => BrowseFolder(target);
            Controls.Add(b);
        }

        void SelectTrigger(int index)
        {
            if (index < 0 || index >= _triggerChips.Length) index = 0;
            _trigger = index;
            for (int i = 0; i < _triggerChips.Length; i++)
                _triggerChips[i].Checked = i == index;
            _schedulePanel.Visible = index == (int)TriggerKind.Schedule;
        }

        void BrowseFolder(DarkInput target)
        {
            using (var dlg = new FolderBrowserDialog())
            {
                dlg.Description = Loc.PickFolder;
                dlg.ShowNewFolderButton = true;
                if (!string.IsNullOrEmpty(target.Text) && Directory.Exists(target.Text))
                    dlg.SelectedPath = target.Text;
                if (dlg.ShowDialog(this) == DialogResult.OK)
                    target.Text = dlg.SelectedPath;
            }
        }

        void Warn(string text)
        {
            MessageBox.Show(this, text, Loc.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        void SaveAndClose()
        {
            string src = (_source.Text ?? "").Trim();
            string dst = (_dest.Text ?? "").Trim();
            if (string.IsNullOrEmpty(src))
            {
                Warn(Loc.WarnSource);
                return;
            }
            if (string.IsNullOrEmpty(dst))
            {
                Warn(Loc.WarnDest);
                return;
            }
            try
            {
                string srcFull = Path.GetFullPath(src).TrimEnd('\\', '/');
                string dstFull = Path.GetFullPath(dst).TrimEnd('\\', '/');
                if (string.Equals(srcFull, dstFull, StringComparison.OrdinalIgnoreCase)
                    || dstFull.StartsWith(srcFull + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
                {
                    Warn(Loc.WarnNested);
                    return;
                }
            }
            catch (Exception ex)
            {
                Warn(Loc.WarnBadPath + ex.Message);
                return;
            }

            string time = (_time.Text ?? "").Trim();
            if (_trigger == (int)TriggerKind.Schedule)
            {
                DateTime tmp;
                if (!DateTime.TryParseExact(time, "H:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out tmp))
                {
                    Warn(Loc.WarnTime);
                    return;
                }
                time = tmp.ToString("HH:mm", CultureInfo.InvariantCulture);
            }

            var days = new List<int>();
            for (int d = 0; d < 7; d++)
                if (_dayBoxes[d].Checked) days.Add(d);
            if (_trigger == (int)TriggerKind.Schedule && days.Count == 0)
            {
                Warn(Loc.WarnDays);
                return;
            }
            if (days.Count == 7) days.Clear();

            _rule.Name = string.IsNullOrWhiteSpace(_name.Text) ? Loc.RuleDefaultName : _name.Text.Trim();
            _rule.SourcePath = src;
            _rule.DestPath = dst;
            _rule.Trigger = (TriggerKind)_trigger;
            if (time.Length > 0) _rule.Time = time;
            _rule.Days = days;

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
