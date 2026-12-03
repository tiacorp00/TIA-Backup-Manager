using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TiaBackup
{
    sealed class MainForm : Form
    {
        AppSettings _settings;
        ScheduleWatcher _watcher;
        NotifyIcon _tray;
        CancellationTokenSource _cts;
        bool _busy;
        readonly HashSet<string> _runningIds = new HashSet<string>();
        readonly Dictionary<string, CancellationTokenSource> _ruleCts = new Dictionary<string, CancellationTokenSource>();
        readonly object _runGate = new object();
        int _activeJobs;
        int _batchOk;
        int _batchTotal;
        int _batchCancelled;
        string _batchReason = "";
        bool _allowClose;
        bool _startupHidden;
        bool _loadingSettings;

        Panel _rail;
        FlowLayoutPanel _nav;
        Panel _content;
        Panel _rulesHost;
        Panel _settingsHost;
        Panel _logHost;
        FlowLayoutPanel _rulesFlow;
        RailButton _btnRules;
        RailButton _btnSettings;
        RailButton _btnLog;
        StatusPill _status;
        Panel _rulesHead;
        RoundButton _rulesAdd;
        TextBox _logBox;
        DarkCheckBox _chkTray;
        DarkCheckBox _chkAutostart;
        DarkCheckBox _chkNotify;
        DarkCheckBox _chipRu;
        DarkCheckBox _chipEn;
        RoundPanel _setCard;
        RoundPanel _aboutCard;
        RoundButton _privacyBtn;
        RoundButton _infoBtn;
        RoundButton _excludeBtn;
        RoundButton _logRefresh;
        Label _rulesTitle;
        Label _rulesSubtitle;
        Label _settingsTitle;
        Label _logTitle;
        Label _setBasics;
        Label _setLang;
        Label _setSecurity;
        Label _excludeHint;
        Label _excludePath;
        readonly ToolTip _excludeTip = new ToolTip();
        Label _aboutTitle;
        Label _aboutVer;
        Label _aboutEmailCap;
        Label _aboutEmail;
        Label _aboutSiteCap;
        Label _aboutSite;
        ContextMenuStrip _trayMenu;

        public MainForm(bool startHidden)
        {
            _startupHidden = startHidden;
            _settings = JsonStore.Load();
            Loc.Set(_settings.Language);

            Text = Loc.AppName;
            Size = new Size(980, 680);
            MinimumSize = new Size(800, 540);
            StartPosition = FormStartPosition.CenterScreen;
            Theme.StyleForm(this);
            DoubleBuffered = true;
            try
            {
                string ico = Path.Combine(AppPaths.BrandingDir, "app.ico");
                if (File.Exists(ico)) Icon = new Icon(ico);
            }
            catch { }

            BuildContent();
            BuildRail();
            BuildTray();

            _watcher = new ScheduleWatcher(() => _settings, StartBackupRules);
            _watcher.Start();

            Shown += OnFirstShown;
            Resize += (s, e) => LayoutContent();
            FormClosing += OnFormClosing;
            ShowSection(0);
            ReloadRulesUi();
            LoadSettingsUi();
        }

        void OnFirstShown(object sender, EventArgs e)
        {
            Shown -= OnFirstShown;
            Autostart.Apply(_settings.StartWithWindows, Application.ExecutablePath);
            if (_startupHidden)
            {
                BeginInvoke(new Action(() =>
                {
                    HideToTray();
                    _watcher.RunStartupRules();
                }));
                return;
            }
            BeginInvoke(new Action(MaybeAskWindowsExclusions));
        }

        void MaybeAskWindowsExclusions()
        {
            if (_settings == null || _settings.DefenderExcludeAsked || _settings.DefenderExcludeOk)
                return;
            _settings.DefenderExcludeAsked = true;
            try { JsonStore.Save(_settings); } catch { }

            using (var dlg = new ExcludeAskForm())
            {
                if (dlg.ShowDialog(this) != DialogResult.OK || !dlg.Accepted)
                    return;
            }
            ApplyWindowsExclusions(showToast: true);
        }

        void LayoutAboutContacts()
        {
            if (_aboutEmailCap == null || _aboutEmail == null) return;
            const int gap = 6;
            _aboutEmailCap.Location = new Point(18, 96);
            _aboutEmail.Location = new Point(_aboutEmailCap.Right + gap, 96);
            if (_aboutSiteCap != null && _aboutSite != null)
            {
                _aboutSiteCap.Location = new Point(18, 116);
                _aboutSite.Location = new Point(_aboutSiteCap.Right + gap, 116);
            }
        }

        void CopyInstallPath(Label pathLbl)
        {
            string path = (AppPaths.Root ?? "").TrimEnd('\\', '/');
            if (string.IsNullOrEmpty(path)) return;
            try
            {
                Clipboard.SetText(path);
                SetStatus(Loc.ExcludePathCopied, false, false);
                if (pathLbl != null) pathLbl.ForeColor = Theme.Ok;
            }
            catch { }
        }

        void ApplyWindowsExclusions(bool showToast)
        {
            ExcludeResult r = DefenderExclude.TryAdd(this);
            if (r == ExcludeResult.Ok)
            {
                _settings.DefenderExcludeOk = true;
                try { JsonStore.Save(_settings); } catch { }
                SetStatus(Loc.ExcludeOk, false, false);
            }
            else if (r == ExcludeResult.Cancelled)
            {
                SetStatus(Loc.ExcludeCancel, false, true);
            }
            else
            {
                SetStatus(Loc.ExcludeFail, false, true);
            }
        }

        void BuildRail()
        {
            _rail = new Panel
            {
                Dock = DockStyle.Left,
                Width = 88,
                BackColor = Theme.Rail,
                Padding = new Padding(0, 0, 1, 0)
            };
            _rail.Paint += (s, e) =>
            {
                using (var pen = new Pen(Theme.Border))
                    e.Graphics.DrawLine(pen, _rail.Width - 1, 0, _rail.Width - 1, _rail.Height);
            };

            var brand = new BrandView { Dock = DockStyle.Top, Height = 80 };

            _nav = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(8, 4, 0, 8),
                BackColor = Theme.Rail
            };
            _nav.Paint += PaintRailIndicator;

            _btnRules = MakeRail(Loc.NavRules, GlyphKind.Rules, 0);
            _btnSettings = MakeRail(Loc.NavSettings, GlyphKind.Settings, 1);
            _btnLog = MakeRail(Loc.NavLog, GlyphKind.Log, 2);
            _nav.Controls.Add(_btnRules);
            _nav.Controls.Add(_btnSettings);
            _nav.Controls.Add(_btnLog);

            _rail.Controls.Add(_nav);
            _rail.Controls.Add(brand);
            Controls.Add(_rail);
        }

        RailButton MakeRail(string text, GlyphKind glyph, int section)
        {
            var b = new RailButton { Text = text, Glyph = glyph };
            b.Click += (s, e) => ShowSection(section);
            return b;
        }

        void PaintRailIndicator(object sender, PaintEventArgs e)
        {
            RailButton active = _btnRules.IsActive ? _btnRules : _btnSettings.IsActive ? _btnSettings : _btnLog.IsActive ? _btnLog : null;
            if (active == null) return;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var r = new RectangleF(0f, active.Top + 16f, 3f, active.Height - 32f);
            using (var path = Theme.RoundRect(r, 1.5f))
            using (var b = new SolidBrush(Theme.Accent))
                e.Graphics.FillPath(b, path);
        }

        void BuildContent()
        {
            _content = new Panel
            {
                BackColor = Theme.Bg,
                Dock = DockStyle.Fill,
                Padding = new Padding(32, 24, 28, 20)
            };

            BuildRulesPage();
            BuildSettingsPage();
            BuildLogPage();

            _content.Controls.Add(_rulesHost);
            _content.Controls.Add(_settingsHost);
            _content.Controls.Add(_logHost);

            _status = new StatusPill();
            _content.Controls.Add(_status);
            _status.BringToFront();
            _content.Resize += (s, e) => PositionStatus();

            Controls.Add(_content);
        }

        Panel MakeHost()
        {
            return new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.Bg,
                Visible = false
            };
        }

        Panel MakePageHead(out Label titleLbl, string title, out Label subLbl, string subtitle, Control right)
        {
            var head = new Panel { Dock = DockStyle.Top, Height = subtitle == null ? 58 : 78, BackColor = Theme.Bg };
            titleLbl = new Label
            {
                Text = title,
                Font = Theme.Title,
                ForeColor = Theme.Text,
                AutoSize = true,
                Location = new Point(-2, 4)
            };
            head.Controls.Add(titleLbl);
            if (subtitle != null)
            {
                subLbl = new Label
                {
                    Text = subtitle,
                    Font = Theme.Small,
                    ForeColor = Theme.Muted,
                    AutoSize = true,
                    Location = new Point(0, 40)
                };
                head.Controls.Add(subLbl);
            }
            else subLbl = null;
            if (right != null)
            {
                head.Controls.Add(right);
                head.Resize += (s, e) => { right.Location = new Point(head.Width - right.Width, 4); };
            }
            return head;
        }

        void BuildRulesPage()
        {
            _rulesHost = MakeHost();
            _rulesAdd = Theme.MakeButton(Loc.NewRule, true);
            _rulesAdd.Glyph = GlyphKind.Plus;
            _rulesAdd.Click += (s, e) => AddRule();
            var head = MakePageHead(out _rulesTitle, Loc.RulesTitle, out _rulesSubtitle, null, _rulesAdd);
            _rulesHead = head;

            _rulesFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                BackColor = Theme.Bg,
                Padding = new Padding(0, 6, 0, 6)
            };
            Theme.DarkScrollbars(_rulesFlow);
            _rulesFlow.Resize += (s, e) => LayoutContent();

            _rulesHost.Controls.Add(_rulesFlow);
            _rulesHost.Controls.Add(head);
        }

        void BuildSettingsPage()
        {
            _settingsHost = MakeHost();
            var body = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Bg, AutoScroll = true };
            Theme.DarkScrollbars(body);

            _setCard = new RoundPanel { Location = new Point(0, 6), Size = new Size(640, 400) };
            _setBasics = new Label
            {
                Text = Loc.SettingsBasics,
                Font = Theme.CardTitle,
                ForeColor = Theme.Text,
                AutoSize = true,
                Location = new Point(18, 16)
            };
            _setCard.Controls.Add(_setBasics);
            _chkAutostart = MakeSwitch(Loc.OptAutostart, 52);
            _chkTray = MakeSwitch(Loc.OptTray, 92);
            _chkNotify = MakeSwitch(Loc.OptNotify, 132);
            _setCard.Controls.Add(_chkAutostart);
            _setCard.Controls.Add(_chkTray);
            _setCard.Controls.Add(_chkNotify);

            _setSecurity = new Label
            {
                Text = Loc.SecurityTitle,
                Font = Theme.Small,
                ForeColor = Theme.Muted,
                AutoSize = true,
                Location = new Point(18, 176)
            };
            _setCard.Controls.Add(_setSecurity);
            _excludeBtn = Theme.MakeButton(Loc.ExcludeBtn, false);
            _excludeBtn.Glyph = GlyphKind.Shield;
            _excludeBtn.Location = new Point(18, 198);
            _excludeBtn.Click += (s, e) => ApplyWindowsExclusions(showToast: true);
            FitButton(_excludeBtn);
            _setCard.Controls.Add(_excludeBtn);
            _excludeHint = new Label
            {
                Text = Loc.ExcludeHint,
                Font = Theme.Small,
                ForeColor = Theme.Muted,
                AutoSize = false,
                Location = new Point(18, 244),
                Size = new Size(600, 48)
            };
            _setCard.Controls.Add(_excludeHint);
            _excludePath = new Label
            {
                Text = (AppPaths.Root ?? "").TrimEnd('\\', '/'),
                Font = Theme.SmallSemi,
                ForeColor = Theme.Accent,
                AutoSize = false,
                AutoEllipsis = true,
                Cursor = Cursors.Hand,
                Location = new Point(18, 296),
                Size = new Size(600, 20)
            };
            _excludePath.Click += (s, e) => CopyInstallPath(_excludePath);
            _excludeTip.SetToolTip(_excludePath, Loc.ExcludePathTip);
            _setCard.Controls.Add(_excludePath);

            _setLang = new Label
            {
                Text = Loc.Language,
                Font = Theme.Small,
                ForeColor = Theme.Muted,
                AutoSize = true,
                Location = new Point(18, 326)
            };
            _setCard.Controls.Add(_setLang);

            var langFlow = new FlowLayoutPanel
            {
                Location = new Point(18, 348),
                Size = new Size(400, 40),
                BackColor = Theme.Panel,
                WrapContents = false
            };
            _chipRu = new DarkCheckBox
            {
                Style = CheckStyle.Chip,
                Text = Loc.LangRu,
                AutoCheck = false,
                Margin = new Padding(0, 0, 8, 0)
            };
            _chipEn = new DarkCheckBox
            {
                Style = CheckStyle.Chip,
                Text = Loc.LangEn,
                AutoCheck = false,
                Margin = new Padding(0, 0, 8, 0)
            };
            _chipRu.Click += (s, e) => SetLanguage("ru");
            _chipEn.Click += (s, e) => SetLanguage("en");
            langFlow.Controls.Add(_chipRu);
            langFlow.Controls.Add(_chipEn);
            _setCard.Controls.Add(langFlow);

            _aboutCard = new RoundPanel { Location = new Point(0, _setCard.Bottom + 16), Size = new Size(640, 222) };
            _aboutTitle = new Label
            {
                Text = Loc.About,
                Font = Theme.CardTitle,
                ForeColor = Theme.Text,
                AutoSize = true,
                Location = new Point(18, 16)
            };
            _aboutCard.Controls.Add(_aboutTitle);
            _aboutVer = new Label
            {
                Text = Loc.VersionLabel + JsonStore.ReadVersion(),
                ForeColor = Theme.Text,
                AutoSize = true,
                Location = new Point(18, 52)
            };
            _aboutCard.Controls.Add(_aboutVer);
            _aboutCard.Controls.Add(new Label
            {
                Text = "Copyright © 2026 TIA Corporation Global Technology Systems, Toporov Igor Aleksandrovich",
                Font = Theme.Small,
                ForeColor = Theme.Muted,
                AutoSize = true,
                Location = new Point(18, 76)
            });
            _aboutEmailCap = new Label
            {
                Text = Loc.ContactEmailCap,
                Font = Theme.Small,
                ForeColor = Theme.Muted,
                AutoSize = true,
                Location = new Point(18, 96)
            };
            _aboutCard.Controls.Add(_aboutEmailCap);
            _aboutEmail = new Label
            {
                Text = Loc.ContactEmailValue,
                Font = Theme.SmallSemi,
                ForeColor = Theme.Accent,
                AutoSize = true,
                Location = new Point(18, 96),
                Cursor = Cursors.Hand
            };
            _aboutEmail.Click += (s, e) =>
            {
                try
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = "mailto:" + Loc.ContactEmailValue,
                        UseShellExecute = true
                    });
                }
                catch { }
            };
            _aboutCard.Controls.Add(_aboutEmail);
            _aboutSiteCap = new Label
            {
                Text = Loc.ContactSiteCap,
                Font = Theme.Small,
                ForeColor = Theme.Muted,
                AutoSize = true,
                Location = new Point(18, 116)
            };
            _aboutCard.Controls.Add(_aboutSiteCap);
            _aboutSite = new Label
            {
                Text = Loc.ContactSiteValue,
                Font = Theme.SmallSemi,
                ForeColor = Theme.Accent,
                AutoSize = true,
                Location = new Point(18, 116),
                Cursor = Cursors.Hand
            };
            _aboutSite.Click += (s, e) =>
            {
                try
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = Loc.SiteUrl,
                        UseShellExecute = true
                    });
                }
                catch { }
            };
            _aboutCard.Controls.Add(_aboutSite);
            LayoutAboutContacts();
            _infoBtn = Theme.MakeButton(Loc.InfoButton, true);
            _infoBtn.Glyph = GlyphKind.Log;
            _infoBtn.Location = new Point(18, 148);
            _infoBtn.Click += (s, e) =>
            {
                using (var dlg = new GuideForm())
                    dlg.ShowDialog(this);
            };
            _privacyBtn = Theme.MakeButton(Loc.PrivacyButton, false);
            _privacyBtn.Glyph = GlyphKind.Shield;
            _privacyBtn.Click += (s, e) =>
            {
                using (var dlg = new LegalForm(requireAccept: false))
                    dlg.ShowDialog(this);
            };
            _aboutCard.Controls.Add(_infoBtn);
            _aboutCard.Controls.Add(_privacyBtn);
            _aboutCard.Resize += (s, e) =>
            {
                LayoutAboutContacts();
                _infoBtn.Location = new Point(18, 148);
                _privacyBtn.Location = new Point(_infoBtn.Right + 10, 148);
            };
            _privacyBtn.Location = new Point(_infoBtn.Right + 10, 148);

            body.Controls.Add(_setCard);
            body.Controls.Add(_aboutCard);
            body.Resize += (s, e) =>
            {
                int w = Math.Min(Math.Max(420, body.ClientSize.Width - 2), 820);
                _setCard.Width = w;
                _aboutCard.Width = w;
                _aboutCard.Location = new Point(0, _setCard.Bottom + 16);
                if (_excludeHint != null) _excludeHint.Width = Math.Max(200, w - 40);
                if (_excludePath != null) _excludePath.Width = Math.Max(200, w - 40);
            };

            Label settingsSubUnused;
            var settingsHead = MakePageHead(out _settingsTitle, Loc.SettingsTitle, out settingsSubUnused, null, null);
            _settingsHost.Controls.Add(body);
            _settingsHost.Controls.Add(settingsHead);
        }

        DarkCheckBox MakeSwitch(string text, int y)
        {
            var sw = new DarkCheckBox { Style = CheckStyle.Switch, Text = text, Location = new Point(18, y) };
            sw.CheckedChanged += (s, e) => { if (!_loadingSettings) SaveSettingsFromUi(); };
            return sw;
        }

        void BuildLogPage()
        {
            _logHost = MakeHost();
            _logRefresh = Theme.MakeButton(Loc.Refresh, false);
            _logRefresh.Glyph = GlyphKind.Refresh;
            _logRefresh.Click += (s, e) => RefreshLog();
            Label logSubUnused;
            var head = MakePageHead(out _logTitle, Loc.LogTitle, out logSubUnused, null, _logRefresh);

            var card = new RoundPanel { Dock = DockStyle.Fill, Padding = new Padding(16, 12, 4, 12) };
            _logBox = new TextBox
            {
                Dock = DockStyle.Fill,
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                BackColor = Theme.Panel,
                ForeColor = Theme.Text,
                Font = new Font("Consolas", 9.5f),
                BorderStyle = BorderStyle.None,
                WordWrap = true
            };
            Theme.DarkScrollbars(_logBox);
            card.Controls.Add(_logBox);

            _logHost.Controls.Add(card);
            _logHost.Controls.Add(head);
        }

        void LoadSettingsUi()
        {
            _loadingSettings = true;
            _chkTray.Checked = _settings.RunInTray;
            _chkAutostart.Checked = _settings.StartWithWindows;
            _chkNotify.Checked = _settings.NotifyOnFinish;
            SyncLangChips();
            _loadingSettings = false;
        }

        void SyncLangChips()
        {
            bool en = Loc.IsEn;
            if (_chipRu != null) _chipRu.Checked = !en;
            if (_chipEn != null) _chipEn.Checked = en;
        }

        static void FitButton(RoundButton b)
        {
            if (b == null) return;
            b.Size = b.PreferredSize;
            b.Invalidate();
        }

        static void FitCheck(DarkCheckBox c)
        {
            if (c == null) return;
            c.Size = c.PreferredSize;
            c.Invalidate();
        }

        void SaveSettingsFromUi()
        {
            _settings.RunInTray = _chkTray.Checked;
            _settings.StartWithWindows = _chkAutostart.Checked;
            _settings.NotifyOnFinish = _chkNotify.Checked;
            _settings.Language = Loc.Code;
            try { JsonStore.Save(_settings); }
            catch (Exception ex) { AppLog.Error("save settings", ex); }
            Autostart.Apply(_settings.StartWithWindows, Application.ExecutablePath);
        }

        void SetLanguage(string code)
        {
            if (string.Equals(Loc.Code, code, StringComparison.OrdinalIgnoreCase))
            {
                SyncLangChips();
                return;
            }
            Loc.Set(code);
            _settings.Language = Loc.Code;
            SaveSettingsFromUi();
            ApplyUiLanguage();
        }

        void ApplyUiLanguage()
        {
            Text = Loc.AppName;
            _btnRules.Text = Loc.NavRules;
            _btnSettings.Text = Loc.NavSettings;
            _btnLog.Text = Loc.NavLog;
            _btnRules.Invalidate();
            _btnSettings.Invalidate();
            _btnLog.Invalidate();

            if (_rulesTitle != null) _rulesTitle.Text = Loc.RulesTitle;
            if (_rulesAdd != null)
            {
                _rulesAdd.Text = Loc.NewRule;
                FitButton(_rulesAdd);
                if (_rulesHead != null)
                    _rulesAdd.Location = new Point(_rulesHead.Width - _rulesAdd.Width, 4);
                PositionStatus();
            }
            if (_settingsTitle != null) _settingsTitle.Text = Loc.SettingsTitle;
            if (_logTitle != null) _logTitle.Text = Loc.LogTitle;
            if (_logRefresh != null)
            {
                _logRefresh.Text = Loc.Refresh;
                FitButton(_logRefresh);
            }

            if (_setBasics != null) _setBasics.Text = Loc.SettingsBasics;
            if (_chkAutostart != null) { _chkAutostart.Text = Loc.OptAutostart; FitCheck(_chkAutostart); }
            if (_chkTray != null) { _chkTray.Text = Loc.OptTray; FitCheck(_chkTray); }
            if (_chkNotify != null) { _chkNotify.Text = Loc.OptNotify; FitCheck(_chkNotify); }
            if (_setSecurity != null) _setSecurity.Text = Loc.SecurityTitle;
            if (_excludeBtn != null)
            {
                _excludeBtn.Text = Loc.ExcludeBtn;
                FitButton(_excludeBtn);
            }
            if (_excludeHint != null) _excludeHint.Text = Loc.ExcludeHint;
            if (_excludePath != null)
            {
                _excludePath.Text = (AppPaths.Root ?? "").TrimEnd('\\', '/');
                _excludePath.ForeColor = Theme.Accent;
                _excludeTip.SetToolTip(_excludePath, Loc.ExcludePathTip);
            }
            if (_setLang != null) _setLang.Text = Loc.Language;
            if (_chipRu != null) { _chipRu.Text = Loc.LangRu; FitCheck(_chipRu); }
            if (_chipEn != null) { _chipEn.Text = Loc.LangEn; FitCheck(_chipEn); }
            SyncLangChips();

            if (_aboutTitle != null) _aboutTitle.Text = Loc.About;
            if (_aboutVer != null) _aboutVer.Text = Loc.VersionLabel + JsonStore.ReadVersion();
            if (_aboutEmailCap != null) _aboutEmailCap.Text = Loc.ContactEmailCap;
            if (_aboutEmail != null) _aboutEmail.Text = Loc.ContactEmailValue;
            if (_aboutSiteCap != null) _aboutSiteCap.Text = Loc.ContactSiteCap;
            if (_aboutSite != null) _aboutSite.Text = Loc.ContactSiteValue;
            LayoutAboutContacts();
            if (_infoBtn != null)
            {
                _infoBtn.Text = Loc.InfoButton;
                FitButton(_infoBtn);
                _infoBtn.Location = new Point(18, 148);
            }
            if (_privacyBtn != null)
            {
                _privacyBtn.Text = Loc.PrivacyButton;
                FitButton(_privacyBtn);
                if (_infoBtn != null)
                    _privacyBtn.Location = new Point(_infoBtn.Right + 10, 148);
            }

            RebuildTrayMenu();
            ReloadRulesUi();
            if (_logHost != null && _logHost.Visible) RefreshLog();
        }

        void BuildTray()
        {
            _tray = new NotifyIcon
            {
                Text = Loc.AppName,
                Visible = true,
                Icon = Icon ?? SystemIcons.Application
            };
            RebuildTrayMenu();
            _tray.DoubleClick += (s, e) => ShowFromTray();
        }

        void RebuildTrayMenu()
        {
            if (_tray == null) return;
            var menu = new ContextMenuStrip
            {
                Renderer = new ToolStripProfessionalRenderer(new DarkMenuColors()) { RoundedEdges = false },
                BackColor = Theme.Panel,
                ForeColor = Theme.Text,
                Font = Theme.Ui,
                ShowImageMargin = false,
                Padding = new Padding(4)
            };
            AddMenuItem(menu, Loc.TrayOpen, ShowFromTray);
            AddMenuItem(menu, Loc.TrayRunAll, RunAllEnabled);
            menu.Items.Add(new ToolStripSeparator());
            AddMenuItem(menu, Loc.Exit, QuitApp);
            var old = _trayMenu;
            _trayMenu = menu;
            _tray.ContextMenuStrip = menu;
            if (old != null) old.Dispose();
        }

        static void AddMenuItem(ContextMenuStrip menu, string text, Action action)
        {
            var item = new ToolStripMenuItem(text) { ForeColor = Theme.Text, Padding = new Padding(6, 5, 6, 5) };
            item.Click += (s, e) => action();
            menu.Items.Add(item);
        }

        void ShowSection(int index)
        {
            _btnRules.IsActive = index == 0;
            _btnSettings.IsActive = index == 1;
            _btnLog.IsActive = index == 2;
            _btnRules.Invalidate();
            _btnSettings.Invalidate();
            _btnLog.Invalidate();
            _nav.Invalidate();
            _rulesHost.Visible = index == 0;
            _settingsHost.Visible = index == 1;
            _logHost.Visible = index == 2;
            if (index == 2) RefreshLog();
            LayoutContent();
        }

        void LayoutContent()
        {
            if (_rulesFlow == null) return;
            int w = Math.Max(360, _rulesFlow.ClientSize.Width - _rulesFlow.Padding.Horizontal - 4);
            foreach (Control c in _rulesFlow.Controls)
                c.Width = w;
        }

        void ReloadRulesUi()
        {
            _rulesFlow.SuspendLayout();
            var old = _rulesFlow.Controls.Cast<Control>().ToList();
            _rulesFlow.Controls.Clear();
            foreach (var c in old) c.Dispose();

            foreach (var rule in _settings.Rules)
            {
                var card = new RuleCard(rule);
                card.EditRequested += EditRule;
                card.DeleteRequested += DeleteRule;
                card.RunRequested += r => StartBackupRules(new[] { r }, Loc.ReasonManual);
                card.StopRequested += StopBackup;
                card.ToggleRequested += r => SaveQuietly();
                if (rule != null && !string.IsNullOrEmpty(rule.Id) && _runningIds.Contains(rule.Id))
                    card.SetRunning(true);
                _rulesFlow.Controls.Add(card);
            }
            if (_settings.Rules.Count == 0)
                _rulesFlow.Controls.Add(MakeEmptyState());
            _rulesFlow.ResumeLayout();
            LayoutContent();
        }

        void ApplyRunningToCards()
        {
            if (_rulesFlow == null) return;
            foreach (Control c in _rulesFlow.Controls)
            {
                var card = c as RuleCard;
                if (card == null || card.Rule == null) continue;
                bool on = !string.IsNullOrEmpty(card.Rule.Id) && _runningIds.Contains(card.Rule.Id);
                card.SetRunning(on);
            }
        }

        void StopBackup(BackupRule rule)
        {
            if (rule == null || string.IsNullOrEmpty(rule.Id)) return;
            CancellationTokenSource cts;
            lock (_runGate)
            {
                if (!_ruleCts.TryGetValue(rule.Id, out cts)) return;
            }
            try { cts.Cancel(); } catch { }
            SetStatus(Loc.StatusCancelling, true);
        }

        void StopBackup()
        {
            lock (_runGate)
            {
                foreach (var kv in _ruleCts)
                {
                    try { kv.Value.Cancel(); } catch { }
                }
                if (_cts != null) { try { _cts.Cancel(); } catch { } }
            }
            SetStatus(Loc.StatusCancelling, true);
        }

        RuleCard FindCard(string ruleId)
        {
            if (_rulesFlow == null || string.IsNullOrEmpty(ruleId)) return null;
            foreach (Control c in _rulesFlow.Controls)
            {
                var card = c as RuleCard;
                if (card != null && card.Rule != null && card.Rule.Id == ruleId)
                    return card;
            }
            return null;
        }

        Control MakeEmptyState()
        {
            var empty = new RoundPanel { Height = 132, Margin = new Padding(0, 0, 0, 12) };
            empty.Controls.Add(new Label
            {
                Text = Loc.EmptyTitle,
                Font = Theme.CardTitle,
                ForeColor = Theme.Text,
                AutoSize = true,
                Location = new Point(20, 24)
            });
            var add = Theme.MakeButton(Loc.NewRule, true);
            add.Glyph = GlyphKind.Plus;
            add.Location = new Point(20, 64);
            add.Click += (s, e) => AddRule();
            empty.Controls.Add(add);
            return empty;
        }

        void SaveQuietly()
        {
            try { JsonStore.Save(_settings); }
            catch (Exception ex) { AppLog.Error("save rules", ex); }
        }

        void AddRule()
        {
            var rule = BackupRule.CreateNew();
            using (var dlg = new RuleEditForm(rule))
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
            }
            _settings.Rules.Add(rule);
            SaveQuietly();
            BeginInvoke(new Action(ReloadRulesUi));
            SetStatus(Loc.StatusAdded);
        }

        void EditRule(BackupRule rule)
        {
            using (var dlg = new RuleEditForm(rule))
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
            }
            SaveQuietly();
            BeginInvoke(new Action(ReloadRulesUi));
            SetStatus(Loc.StatusSaved);
        }

        void DeleteRule(BackupRule rule)
        {
            if (MessageBox.Show(this, Loc.DeleteConfirm(rule.Name), Loc.AppName,
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            _settings.Rules.Remove(rule);
            SaveQuietly();
            BeginInvoke(new Action(ReloadRulesUi));
            SetStatus(Loc.StatusDeleted);
        }

        void RunAllEnabled()
        {
            var list = _settings.Rules.Where(r => r != null && r.Enabled).ToList();
            if (list.Count == 0)
            {
                SetStatus(Loc.StatusNoEnabled);
                return;
            }
            StartBackupRules(list, Loc.ReasonAllEnabled);
        }

        void StartBackupRules(IEnumerable<BackupRule> rules, string reason)
        {
            var list = rules.Where(r => r != null && r.Enabled && !string.IsNullOrEmpty(r.Id)
                && !_runningIds.Contains(r.Id)).ToList();
            if (list.Count == 0)
            {
                if (_busy) SetStatus(Loc.StatusBusy, true);
                else SetStatus(Loc.StatusDisabled);
                return;
            }

            _batchReason = reason ?? "";
            if (_cts == null || _cts.IsCancellationRequested)
            {
                _cts = new CancellationTokenSource();
                _batchOk = 0;
                _batchTotal = 0;
                _batchCancelled = 0;
            }

            foreach (var rule in list)
            {
                var cts = CancellationTokenSource.CreateLinkedTokenSource(_cts.Token);
                lock (_runGate)
                {
                    _ruleCts[rule.Id] = cts;
                    _runningIds.Add(rule.Id);
                    _activeJobs++;
                    _batchTotal++;
                }
                _busy = true;
                var card = FindCard(rule.Id);
                if (card != null) card.SetRunning(true);

                var captured = rule;
                var token = cts.Token;
                Task.Factory.StartNew(() =>
                {
                    BackupResult result;
                    try
                    {
                        result = BackupEngine.RunRule(captured, token, p =>
                        {
                            SafeUi(() =>
                            {
                                var c = FindCard(captured.Id);
                                if (c != null) c.ShowCopyProgress(Loc.CardProgressLine(p));
                            });
                        });
                    }
                    catch (Exception ex)
                    {
                        AppLog.Error("backup rule", ex);
                        result = new BackupResult { Ok = false, Message = ex.Message };
                    }
                    SafeUi(() => FinishOneRule(captured, result, token.IsCancellationRequested));
                }, token);
            }

            ApplyRunningToCards();
            SetStatus(Loc.StatusWorking, true);
        }

        void FinishOneRule(BackupRule rule, BackupResult result, bool cancelled)
        {
            int left;
            lock (_runGate)
            {
                if (rule != null && !string.IsNullOrEmpty(rule.Id))
                {
                    _runningIds.Remove(rule.Id);
                    CancellationTokenSource cts;
                    if (_ruleCts.TryGetValue(rule.Id, out cts))
                    {
                        _ruleCts.Remove(rule.Id);
                        try { cts.Dispose(); } catch { }
                    }
                }
                if (_activeJobs > 0) _activeJobs--;
                left = _activeJobs;
            }

            var card = rule != null ? FindCard(rule.Id) : null;
            if (card != null)
            {
                card.SetRunning(false);
                card.RefreshData();
            }

            lock (_runGate)
            {
                if (cancelled) _batchCancelled++;
                else if (result != null && result.Ok) _batchOk++;
            }

            try { JsonStore.Save(_settings); } catch (Exception ex) { AppLog.Error("save after rule", ex); }

            if (left > 0)
            {
                SetStatus(Loc.StatusWorking, true);
                return;
            }

            int ok = _batchOk;
            int total = _batchTotal;
            int cancelledCount = _batchCancelled;
            _busy = false;
            _runningIds.Clear();
            _batchOk = 0;
            _batchTotal = 0;
            _batchCancelled = 0;
            ReloadRulesUi();
            if (cancelledCount > 0 && ok == 0)
            {
                SetStatus(Loc.Cancelled, false, true);
                return;
            }
            SetStatus(Loc.StatusCopied(ok, total), false, ok < total);
            if (_settings.NotifyOnFinish && _tray != null && ok > 0)
            {
                try
                {
                    _tray.BalloonTipTitle = Loc.AppName;
                    _tray.BalloonTipText = Loc.BalloonCopied(ok, total, _batchReason);
                    _tray.ShowBalloonTip(3500);
                }
                catch { }
            }
        }

        void SafeUi(Action action)
        {
            if (IsDisposed) return;
            try
            {
                if (InvokeRequired)
                {
                    if (!IsHandleCreated) return;
                    BeginInvoke(action);
                }
                else action();
            }
            catch (ObjectDisposedException) { }
            catch (InvalidOperationException) { }
        }

        void RefreshLog()
        {
            string text = AppLog.Tail(400);
            _logBox.Text = text.Length == 0 ? Loc.LogEmpty : text;
            _logBox.SelectionStart = 0;
            _logBox.ScrollToCaret();
        }

        void SetStatus(string text, bool busy = false, bool error = false)
        {
            _status.ShowMessage(text, busy, error);
            PositionStatus();
            if (_tray != null)
            {
                string tip = Loc.AppName + " — " + text;
                _tray.Text = tip.Length > 63 ? tip.Substring(0, 63) : tip;
            }
        }

        void PositionStatus()
        {
            if (_status == null || _content == null) return;
            const int bottomPad = 24;
            int x = Math.Max(8, (_content.ClientSize.Width - _status.Width) / 2);
            int y = Math.Max(8, _content.ClientSize.Height - _status.Height - bottomPad);
            _status.Location = new Point(x, y);
            _status.BringToFront();
        }

        void HideToTray()
        {
            Hide();
            ShowInTaskbar = false;
        }

        void ShowFromTray()
        {
            ShowInTaskbar = true;
            Show();
            WindowState = FormWindowState.Normal;
            Activate();
        }

        void OnFormClosing(object sender, FormClosingEventArgs e)
        {
            if (_allowClose) return;
            if (_settings.RunInTray && e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                HideToTray();
            }
        }

        public void QuitApp()
        {
            _allowClose = true;
            StopBackup();
            if (_watcher != null) _watcher.Dispose();
            if (_tray != null) { _tray.Visible = false; _tray.Dispose(); _tray = null; }
            Close();
            Application.Exit();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (_watcher != null) _watcher.Dispose();
                if (_tray != null) { _tray.Visible = false; _tray.Dispose(); _tray = null; }
                if (_trayMenu != null) { _trayMenu.Dispose(); _trayMenu = null; }
            }
            base.Dispose(disposing);
        }
    }
}
