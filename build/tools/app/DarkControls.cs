using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace TiaBackup
{
    enum CheckStyle
    {
        Box,
        Switch,
        Chip
    }

    class RoundPanel : Panel, ISurface
    {
        Color _fill = Theme.Panel;

        public RoundPanel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            BorderColor = Theme.Border;
            Radius = 14;
            BackColor = _fill;
            ForeColor = Theme.Text;
            Padding = new Padding(16);
        }

        public Color Fill
        {
            get { return _fill; }
            set { _fill = value; BackColor = value; Invalidate(); }
        }

        public Color BorderColor { get; set; }
        public int Radius { get; set; }

        public Color SurfaceColor
        {
            get { return _fill; }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Theme.SurfaceOf(this));
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            var r = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);
            using (var path = Theme.RoundRect(r, Radius))
            {
                using (var b = new SolidBrush(_fill)) g.FillPath(b, path);
                if (BorderColor.A > 0)
                    using (var pen = new Pen(BorderColor)) g.DrawPath(pen, path);
            }
        }
    }

    sealed class RoundButton : Button
    {
        bool _hover;
        bool _down;

        public RoundButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Cursor = Cursors.Hand;
            Font = Theme.UiBold;
            ForeColor = Theme.Text;
            Height = 40;
            Radius = 12;
        }

        public bool Primary { get; set; }
        public bool Danger { get; set; }
        public GlyphKind Glyph { get; set; }
        public int Radius { get; set; }

        public override Size GetPreferredSize(Size proposedSize)
        {
            bool hasText = !string.IsNullOrEmpty(Text);
            int w = 0;
            int h = 20;
            if (hasText)
            {
                var ts = TextRenderer.MeasureText(Text, Font, new Size(int.MaxValue, int.MaxValue),
                    TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
                w = ts.Width;
                h = ts.Height;
            }
            if (Glyph != GlyphKind.None) w += hasText ? 26 : 18;
            return new Size(w + (hasText ? 40 : 22), Math.Max(40, h + 20));
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; _down = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs mevent) { _down = true; Invalidate(); base.OnMouseDown(mevent); }
        protected override void OnMouseUp(MouseEventArgs mevent) { _down = false; Invalidate(); base.OnMouseUp(mevent); }
        protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            Color surface = Theme.SurfaceOf(this);
            g.Clear(surface);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            Color fill;
            Color border;
            Color fore;
            if (Primary)
            {
                fill = _down ? Color.FromArgb(0x7A, 0x48, 0xD6) : _hover ? Color.FromArgb(0x9B, 0x6A, 0xF0) : Theme.AccentStrong;
                border = fill;
                fore = Color.White;
            }
            else if (Danger)
            {
                fill = _down ? Theme.Mix(surface, Theme.Danger, 0.28f) : _hover ? Theme.Mix(surface, Theme.Danger, 0.16f) : Theme.Mix(surface, Color.White, 0.04f);
                border = _hover ? Theme.Mix(surface, Theme.Danger, 0.5f) : Theme.Border;
                fore = Theme.Danger;
            }
            else
            {
                fill = _down ? Theme.Mix(surface, Color.White, 0.14f) : _hover ? Theme.Mix(surface, Color.White, 0.09f) : Theme.Mix(surface, Color.White, 0.04f);
                border = _hover ? Theme.BorderStrong : Theme.Border;
                fore = Theme.Text;
            }
            if (!Enabled)
            {
                fill = Theme.Mix(surface, Color.White, 0.03f);
                border = Theme.Border;
                fore = Theme.Muted;
            }
            if (Focused && ShowFocusCues) border = Theme.Accent;

            var r = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);
            using (var path = Theme.RoundRect(r, Radius))
            {
                using (var b = new SolidBrush(fill)) g.FillPath(b, path);
                using (var pen = new Pen(border)) g.DrawPath(pen, path);
            }

            bool hasText = !string.IsNullOrEmpty(Text);
            if (!hasText)
            {
                const float s = 18f;
                Glyphs.Draw(g, Glyph, new RectangleF((Width - s) / 2f, (Height - s) / 2f, s, s), fore, 2f);
                return;
            }

            var flags = TextFormatFlags.SingleLine | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.VerticalCenter;
            var ts = TextRenderer.MeasureText(g, Text, Font, new Size(int.MaxValue, int.MaxValue), flags);
            int glyphW = Glyph != GlyphKind.None ? 26 : 0;
            int x = Math.Max(10, (Width - ts.Width - glyphW) / 2);
            if (Glyph != GlyphKind.None)
                Glyphs.Draw(g, Glyph, new RectangleF(x, (Height - 18) / 2f, 18f, 18f), fore, 2f);
            TextRenderer.DrawText(g, Text, Font, new Rectangle(x + glyphW, 0, Width - x - glyphW, Height), fore,
                flags | TextFormatFlags.EndEllipsis);
        }
    }

    sealed class DarkCheckBox : CheckBox
    {
        bool _hover;

        public DarkCheckBox()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            Font = Theme.Ui;
            ForeColor = Theme.Text;
            Cursor = Cursors.Hand;
            AutoSize = true;
        }

        public CheckStyle Style { get; set; }

        public override Size GetPreferredSize(Size proposedSize)
        {
            Size ts = string.IsNullOrEmpty(Text)
                ? Size.Empty
                : TextRenderer.MeasureText(Text, Font, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
            switch (Style)
            {
                case CheckStyle.Switch:
                    return new Size(ts.Width == 0 ? 42 : 52 + ts.Width + 2, Math.Max(26, ts.Height + 4));
                case CheckStyle.Chip:
                    return new Size(ts.Width + 34, 36);
                default:
                    return new Size(30 + ts.Width + 2, Math.Max(26, ts.Height + 4));
            }
        }

        protected override void OnMouseEnter(EventArgs eventargs) { _hover = true; Invalidate(); base.OnMouseEnter(eventargs); }
        protected override void OnMouseLeave(EventArgs eventargs) { _hover = false; Invalidate(); base.OnMouseLeave(eventargs); }
        protected override void OnCheckedChanged(EventArgs e) { Invalidate(); base.OnCheckedChanged(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            Color surface = Theme.SurfaceOf(this);
            g.Clear(surface);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            bool on = Checked;

            switch (Style)
            {
                case CheckStyle.Switch:
                {
                    var r = new RectangleF(0.5f, (Height - 22) / 2f, 40f, 22f);
                    Color track = on
                        ? (_hover ? Theme.Accent : Theme.AccentStrong)
                        : (_hover ? Theme.Mix(Theme.BorderStrong, Color.White, 0.1f) : Theme.BorderStrong);
                    using (var path = Theme.RoundRect(r, 11f))
                    using (var b = new SolidBrush(track))
                        g.FillPath(b, path);
                    const float k = 16f;
                    float kx = on ? r.Right - k - 3f : r.X + 3f;
                    using (var kb = new SolidBrush(on ? Color.White : Color.FromArgb(0xC9, 0xD1, 0xD9)))
                        g.FillEllipse(kb, kx, r.Y + 3f, k, k);
                    if (!string.IsNullOrEmpty(Text)) DrawLabel(g, 52);
                    break;
                }
                case CheckStyle.Chip:
                {
                    var r = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);
                    Color fill = on
                        ? Theme.Mix(surface, Theme.Accent, 0.22f)
                        : Theme.Mix(surface, Color.White, _hover ? 0.08f : 0.04f);
                    Color border = on ? Theme.Accent : (_hover ? Theme.BorderStrong : Theme.Border);
                    using (var path = Theme.RoundRect(r, (Height - 1) / 2f))
                    {
                        using (var b = new SolidBrush(fill)) g.FillPath(b, path);
                        using (var pen = new Pen(border, 1.2f)) g.DrawPath(pen, path);
                    }
                    TextRenderer.DrawText(g, Text, Font, ClientRectangle, on ? Theme.AccentText : Theme.Text,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
                    break;
                }
                default:
                {
                    var r = new RectangleF(1.5f, (Height - 20) / 2f, 19f, 19f);
                    using (var path = Theme.RoundRect(r, 5.5f))
                    {
                        if (on)
                        {
                            using (var b = new SolidBrush(_hover ? Theme.Accent : Theme.AccentStrong)) g.FillPath(b, path);
                            Glyphs.Draw(g, GlyphKind.Check, new RectangleF(r.X + 2f, r.Y + 2f, 15f, 15f), Color.White, 3f);
                        }
                        else
                        {
                            using (var b = new SolidBrush(Theme.Mix(surface, Color.White, 0.05f))) g.FillPath(b, path);
                            using (var pen = new Pen(_hover ? Theme.Accent : Theme.BorderStrong, 1.5f)) g.DrawPath(pen, path);
                        }
                    }
                    DrawLabel(g, 30);
                    break;
                }
            }
        }

        void DrawLabel(Graphics g, int x)
        {
            TextRenderer.DrawText(g, Text, Font, new Rectangle(x, 0, Math.Max(0, Width - x), Height),
                Enabled ? ForeColor : Theme.Muted,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine
                    | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }
    }

    /// <summary>Non-interactive chip/tag matching the selected trigger chips in the editor.</summary>
    sealed class TagBadge : Control
    {
        bool _active = true;

        public TagBadge()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            Font = Theme.Small;
            ForeColor = Theme.AccentText;
            Cursor = Cursors.Default;
            TabStop = false;
            Size = new Size(80, 24);
        }

        public bool Active
        {
            get { return _active; }
            set { if (_active == value) return; _active = value; Invalidate(); }
        }

        public override Size GetPreferredSize(Size proposedSize)
        {
            Size ts = string.IsNullOrEmpty(Text)
                ? new Size(8, 12)
                : TextRenderer.MeasureText(Text, Font, new Size(int.MaxValue, int.MaxValue),
                    TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
            return new Size(ts.Width + 22, 24);
        }

        public void FitText(int maxWidth)
        {
            Size pref = GetPreferredSize(Size.Empty);
            Width = Math.Max(40, Math.Min(pref.Width, Math.Max(40, maxWidth)));
            Height = pref.Height;
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            Color surface = Theme.SurfaceOf(this);
            g.Clear(surface);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            var r = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);
            Color fill = _active
                ? Theme.Mix(surface, Theme.Accent, 0.22f)
                : Theme.Mix(surface, Color.White, 0.04f);
            Color border = _active ? Theme.Accent : Theme.Border;
            Color text = _active ? Theme.AccentText : Theme.Muted;
            using (var path = Theme.RoundRect(r, (Height - 1) / 2f))
            {
                using (var b = new SolidBrush(fill)) g.FillPath(b, path);
                using (var pen = new Pen(border, 1.2f)) g.DrawPath(pen, path);
            }
            TextRenderer.DrawText(g, Text, Font, ClientRectangle, text,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
                | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
        }
    }

    sealed class DarkInput : Panel
    {
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        const int EM_SETCUEBANNER = 0x1501;
        static readonly Color Fill = Theme.Panel;

        readonly TextBox _box;
        string _placeholder;
        bool _focused;
        bool _hover;

        public DarkInput()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.ResizeRedraw, true);
            Height = 40;
            BackColor = Fill;
            Cursor = Cursors.IBeam;
            _box = new TextBox
            {
                BorderStyle = BorderStyle.None,
                BackColor = Fill,
                ForeColor = Theme.Text,
                Font = Theme.Ui
            };
            _box.GotFocus += (s, e) => { _focused = true; Invalidate(); };
            _box.LostFocus += (s, e) => { _focused = false; Invalidate(); };
            _box.MouseEnter += (s, e) => { _hover = true; Invalidate(); };
            _box.MouseLeave += (s, e) => { _hover = false; Invalidate(); };
            _box.HandleCreated += (s, e) => ApplyPlaceholder();
            Controls.Add(_box);
        }

        public TextBox Box
        {
            get { return _box; }
        }

        public override string Text
        {
            get { return _box.Text; }
            set { _box.Text = value; }
        }

        public string Placeholder
        {
            get { return _placeholder; }
            set { _placeholder = value; ApplyPlaceholder(); }
        }

        void ApplyPlaceholder()
        {
            if (_box.IsHandleCreated && !string.IsNullOrEmpty(_placeholder))
                SendMessage(_box.Handle, EM_SETCUEBANNER, (IntPtr)1, _placeholder);
        }

        protected override void OnLayout(LayoutEventArgs levent)
        {
            base.OnLayout(levent);
            if (_box == null) return;
            _box.SetBounds(12, Math.Max(0, (Height - _box.Height) / 2), Math.Max(10, Width - 24), _box.Height);
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            _box.Focus();
            _box.SelectionStart = _box.TextLength;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Theme.SurfaceOf(this));
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            var r = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);
            Color border = _focused ? Theme.Accent : (_hover ? Theme.BorderStrong : Theme.Border);
            using (var path = Theme.RoundRect(r, 10f))
            {
                using (var b = new SolidBrush(Fill)) g.FillPath(b, path);
                using (var pen = new Pen(border, _focused ? 1.5f : 1f)) g.DrawPath(pen, path);
            }
        }
    }

    sealed class RailButton : Button
    {
        bool _hover;

        public RailButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.ResizeRedraw, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Size = new Size(72, 66);
            Margin = new Padding(0, 0, 0, 6);
            Font = Theme.RailFont;
            Cursor = Cursors.Hand;
            TabStop = false;
        }

        public bool IsActive { get; set; }
        public GlyphKind Glyph { get; set; }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Theme.Rail);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            var r = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);
            if (IsActive || _hover)
            {
                Color fill = IsActive ? Theme.Mix(Theme.Rail, Theme.Accent, 0.16f) : Theme.Mix(Theme.Rail, Color.White, 0.05f);
                using (var path = Theme.RoundRect(r, 12f))
                using (var b = new SolidBrush(fill))
                    g.FillPath(b, path);
            }
            Color fore = IsActive ? Theme.AccentText : (_hover ? Theme.Text : Theme.Muted);
            Glyphs.Draw(g, Glyph, new RectangleF((Width - 24) / 2f, 11f, 24f, 24f), fore, 1.7f);
            TextRenderer.DrawText(g, Text, Font, new Rectangle(0, 39, Width, 20), fore,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.Top | TextFormatFlags.SingleLine
                    | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }
    }

    sealed class BrandView : Control
    {
        Image _logo;

        public BrandView()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.ResizeRedraw, true);
            try
            {
                string path = Path.Combine(AppPaths.BrandingDir, "app.png");
                if (File.Exists(path))
                {
                    using (var fs = File.OpenRead(path))
                    using (var img = Image.FromStream(fs))
                        _logo = new Bitmap(img);
                }
            }
            catch { _logo = null; }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Theme.Rail);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            var r = new RectangleF((Width - 46) / 2f, 16f, 46f, 46f);
            if (_logo != null)
            {
                g.DrawImage(_logo, r);
                return;
            }
            using (var path = Theme.RoundRect(r, 13f))
            using (var brush = new SolidBrush(Theme.AccentStrong))
                g.FillPath(brush, path);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && _logo != null) { _logo.Dispose(); _logo = null; }
            base.Dispose(disposing);
        }
    }

    /// <summary>Short bottom status toast (no progress bar — progress lives on rule cards).</summary>
    sealed class StatusPill : Control
    {
        readonly System.Windows.Forms.Timer _hide = new System.Windows.Forms.Timer { Interval = 4000 };
        bool _busy;
        bool _error;

        public StatusPill()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.ResizeRedraw, true);
            Font = Theme.Small;
            Height = 32;
            Visible = false;
            _hide.Tick += (s, e) =>
            {
                _hide.Stop();
                if (!_busy) Visible = false;
            };
        }

        public void ShowMessage(string text, bool busy, bool error)
        {
            _busy = busy;
            _error = error;
            Text = text ?? "";
            Height = 32;
            Width = TextRenderer.MeasureText(Text, Font).Width + 36;
            Visible = true;
            Invalidate();
            _hide.Stop();
            if (!busy) _hide.Start();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            Color surface = Theme.SurfaceOf(this);
            g.Clear(surface);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            var r = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);
            using (var path = Theme.RoundRect(r, (Height - 1) / 2f))
            {
                using (var b = new SolidBrush(Theme.Mix(surface, Color.White, 0.05f))) g.FillPath(b, path);
                using (var pen = new Pen(Theme.Border)) g.DrawPath(pen, path);
            }
            Color dot = _busy ? Theme.Warn : (_error ? Theme.Danger : Theme.Ok);
            using (var b = new SolidBrush(dot))
                g.FillEllipse(b, 13f, Height / 2f - 4f, 8f, 8f);
            TextRenderer.DrawText(g, Text, Font, new Rectangle(27, 0, Width - 31, Height), Theme.Text,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _hide.Dispose();
            base.Dispose(disposing);
        }
    }

    sealed class DarkMenuColors : ProfessionalColorTable
    {
        static readonly Color Hover = Theme.Mix(Theme.Panel, Theme.Accent, 0.2f);

        public override Color MenuItemSelected { get { return Hover; } }
        public override Color MenuItemSelectedGradientBegin { get { return Hover; } }
        public override Color MenuItemSelectedGradientEnd { get { return Hover; } }
        public override Color MenuItemBorder { get { return Hover; } }
        public override Color MenuBorder { get { return Theme.Border; } }
        public override Color ToolStripDropDownBackground { get { return Theme.Panel; } }
        public override Color ImageMarginGradientBegin { get { return Theme.Panel; } }
        public override Color ImageMarginGradientMiddle { get { return Theme.Panel; } }
        public override Color ImageMarginGradientEnd { get { return Theme.Panel; } }
        public override Color SeparatorDark { get { return Theme.Border; } }
        public override Color SeparatorLight { get { return Theme.Panel; } }
    }

    sealed class RuleCard : RoundPanel
    {
        public BackupRule Rule { get; private set; }
        public event Action<BackupRule> EditRequested;
        public event Action<BackupRule> DeleteRequested;
        public event Action<BackupRule> RunRequested;
        public event Action<BackupRule> StopRequested;
        public event Action<BackupRule> ToggleRequested;

        const int TextLeft = 74;

        readonly DarkCheckBox _enabled;
        readonly Label _title;
        readonly Label _fromCap;
        readonly Label _from;
        readonly Label _toCap;
        readonly Label _to;
        readonly TagBadge _meta;
        readonly Label _last;
        readonly RoundButton _run;
        readonly RoundButton _edit;
        readonly RoundButton _del;
        readonly ToolTip _tips = new ToolTip();
        bool _running;

        public RuleCard(BackupRule rule)
        {
            Rule = rule;
            Height = 138;
            Margin = new Padding(0, 0, 0, 12);
            Radius = 14;

            _enabled = new DarkCheckBox { Style = CheckStyle.Switch, Text = "", Checked = rule.Enabled, Location = new Point(18, 18) };
            _enabled.CheckedChanged += (s, e) =>
            {
                Rule.Enabled = _enabled.Checked;
                RefreshData();
                if (ToggleRequested != null) ToggleRequested(Rule);
            };

            _title = MakeLabel(Theme.CardTitle, Theme.Text, 14, 26);
            _fromCap = MakeCaption(46);
            _toCap = MakeCaption(66);
            _from = MakeLabel(Theme.Small, Theme.Text, 46, 18);
            _to = MakeLabel(Theme.Small, Theme.Text, 66, 18);
            WirePathLabel(_from, () => Rule.SourcePath);
            WirePathLabel(_to, () => Rule.DestPath);
            _meta = new TagBadge { Location = new Point(TextLeft, 98) };
            // Bottom-right under action buttons: last backup date/time (green).
            _last = new Label
            {
                AutoSize = false,
                AutoEllipsis = false,
                Font = Theme.Small,
                ForeColor = Theme.Ok,
                TextAlign = ContentAlignment.MiddleRight,
                UseMnemonic = false,
                Visible = false
            };

            _run = Theme.MakeIconButton(GlyphKind.Play, true, false);
            _run.Click += (s, e) =>
            {
                if (_running)
                {
                    if (StopRequested != null) StopRequested(Rule);
                }
                else if (RunRequested != null) RunRequested(Rule);
            };
            _edit = Theme.MakeIconButton(GlyphKind.Edit, false, false);
            _edit.Click += (s, e) => { if (EditRequested != null) EditRequested(Rule); };
            _del = Theme.MakeIconButton(GlyphKind.Trash, false, true);
            _del.Click += (s, e) => { if (DeleteRequested != null) DeleteRequested(Rule); };
            _tips.SetToolTip(_run, Loc.TipRun);
            _tips.SetToolTip(_edit, Loc.TipEdit);
            _tips.SetToolTip(_del, Loc.TipDelete);
            _tips.SetToolTip(_enabled, Loc.TipToggle);

            Controls.Add(_run);
            Controls.Add(_edit);
            Controls.Add(_del);
            Controls.Add(_enabled);
            Controls.Add(_title);
            Controls.Add(_fromCap);
            Controls.Add(_from);
            Controls.Add(_toCap);
            Controls.Add(_to);
            Controls.Add(_meta);
            Controls.Add(_last);
            RefreshData();
        }

        Label MakeCaption(int top)
        {
            return new Label
            {
                AutoSize = true,
                Font = Theme.Small,
                ForeColor = Theme.Muted,
                Location = new Point(TextLeft, top),
                UseMnemonic = false
            };
        }

        Label MakeLabel(Font font, Color color, int top, int height)
        {
            return new Label
            {
                AutoSize = false,
                AutoEllipsis = true,
                Font = font,
                ForeColor = color,
                Location = new Point(TextLeft, top),
                Size = new Size(300, height),
                UseMnemonic = false
            };
        }

        protected override void OnResize(EventArgs eventargs)
        {
            base.OnResize(eventargs);
            LayoutChildren();
        }

        void LayoutChildren()
        {
            if (_del == null) return;
            int x = Width - 18;
            _del.Location = new Point(x - _del.Width, 18);
            x = _del.Left - 8;
            _edit.Location = new Point(x - _edit.Width, 18);
            x = _edit.Left - 8;
            _run.Location = new Point(x - _run.Width, 18);
            int textWidth = Math.Max(80, _run.Left - 14 - TextLeft);
            _title.Width = textWidth;
            LayoutPathRow(_fromCap, _from, 46, textWidth);
            LayoutPathRow(_toCap, _to, 66, textWidth);
            if (_meta != null)
            {
                _meta.Location = new Point(TextLeft, 98);
                _meta.FitText(textWidth);
            }
            // Bottom-right status: last copy (green) or live progress (amber).
            int right = Width - 18;
            int need = 0;
            if (!string.IsNullOrEmpty(_last.Text))
                need = TextRenderer.MeasureText(_last.Text, _last.Font).Width + 4;
            int minLeft = _running ? TextLeft : Math.Max(TextLeft, right - Math.Max(need, 120));
            int left = Math.Max(minLeft, right - Math.Max(need, 120));
            if (_running) left = TextLeft;
            _last.SetBounds(left, Height - 28, Math.Max(40, right - left), 20);
        }

        void LayoutPathRow(Label cap, Label path, int top, int textWidth)
        {
            cap.Location = new Point(TextLeft, top);
            int gap = 6;
            int pathLeft = TextLeft + cap.Width + gap;
            int pathWidth = Math.Max(40, TextLeft + textWidth - pathLeft);
            path.SetBounds(pathLeft, top, pathWidth, 18);
        }

        public void SetRunning(bool running)
        {
            _running = running;
            if (running)
            {
                _run.Glyph = GlyphKind.Stop;
                _run.Primary = false;
                _run.Danger = true;
                _tips.SetToolTip(_run, Loc.TipStop);
                _last.ForeColor = Theme.Warn;
                _last.Text = Loc.StatusWorking;
                _last.Visible = true;
            }
            else
            {
                _run.Glyph = GlyphKind.Play;
                _run.Primary = true;
                _run.Danger = false;
                _tips.SetToolTip(_run, Loc.TipRun);
                ShowLastCopyOnly();
            }
            _run.Invalidate();
            LayoutChildren();
        }

        public void ShowCopyProgress(string text)
        {
            if (!_running) return;
            _last.Text = text ?? Loc.StatusWorking;
            _last.ForeColor = Theme.Warn;
            _last.Visible = true;
            LayoutChildren();
        }

        void ShowLastCopyOnly()
        {
            if (Rule.LastRunUtc.HasValue)
            {
                DateTime local = Rule.LastRunUtc.Value.ToLocalTime();
                _last.Text = Loc.LastCopyAt(local);
                _last.ForeColor = Theme.Ok;
                _last.Visible = true;
            }
            else
            {
                _last.Text = "";
                _last.Visible = false;
            }
        }

        public void RefreshData()
        {
            bool on = Rule.Enabled;
            _title.Text = string.IsNullOrWhiteSpace(Rule.Name) ? Loc.Untitled : Rule.Name;
            _title.ForeColor = on ? Theme.Text : Theme.Muted;
            _fromCap.Text = Loc.From.Trim();
            _toCap.Text = Loc.To.Trim();
            _from.Text = string.IsNullOrEmpty(Rule.SourcePath) ? Loc.EmDash : Rule.SourcePath;
            _to.Text = string.IsNullOrEmpty(Rule.DestPath) ? Loc.EmDash : Rule.DestPath;
            StylePathLabel(_from, !string.IsNullOrWhiteSpace(Rule.SourcePath), false);
            StylePathLabel(_to, !string.IsNullOrWhiteSpace(Rule.DestPath), false);
            _meta.Text = TriggerLabel(Rule);
            _meta.Active = on;
            if (!_running) ShowLastCopyOnly();
            if (_enabled.Checked != on) _enabled.Checked = on;
            LayoutChildren();
        }

        static void StylePathLabel(Label label, bool clickable, bool hover)
        {
            if (clickable)
            {
                label.Font = Theme.SmallSemi;
                label.ForeColor = hover ? Theme.AccentText : Theme.Accent;
                label.Cursor = Cursors.Hand;
            }
            else
            {
                label.Font = Theme.Small;
                label.ForeColor = Theme.Muted;
                label.Cursor = Cursors.Default;
            }
        }

        void WirePathLabel(Label label, Func<string> getPath)
        {
            _tips.SetToolTip(label, Loc.TipOpenFolder);
            label.MouseEnter += (s, e) =>
            {
                string p = getPath == null ? null : getPath();
                StylePathLabel(label, !string.IsNullOrWhiteSpace(p), true);
            };
            label.MouseLeave += (s, e) =>
            {
                string p = getPath == null ? null : getPath();
                StylePathLabel(label, !string.IsNullOrWhiteSpace(p), false);
            };
            label.Click += (s, e) =>
            {
                string p = getPath == null ? null : getPath();
                OpenFolderInExplorer(p);
            };
        }

        static void OpenFolderInExplorer(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) return;
            path = path.Trim();
            try
            {
                string open = path;
                if (!Directory.Exists(open))
                {
                    // Open nearest existing parent if the folder was deleted / not mounted yet.
                    string parent = path;
                    while (!string.IsNullOrEmpty(parent))
                    {
                        parent = Path.GetDirectoryName(parent);
                        if (!string.IsNullOrEmpty(parent) && Directory.Exists(parent))
                        {
                            open = parent;
                            break;
                        }
                        if (string.IsNullOrEmpty(parent)) break;
                    }
                    if (!Directory.Exists(open)) return;
                }
                Process.Start(new ProcessStartInfo
                {
                    FileName = "explorer.exe",
                    Arguments = "\"" + open + "\"",
                    UseShellExecute = true
                });
            }
            catch
            {
                // ignore — path may be offline (USB unplugged)
            }
        }

        public static string TriggerLabel(BackupRule r)
        {
            switch (r.Trigger)
            {
                case TriggerKind.BeforeShutdown: return Loc.TriggerShutdownPc;
                case TriggerKind.AfterStartup: return Loc.TriggerStartupPc;
                case TriggerKind.Schedule:
                    string days = (r.Days == null || r.Days.Count == 0 || r.Days.Count == 7) ? Loc.EveryDay : DaysShort(r.Days);
                    return Loc.SchedulePrefix + (r.Time ?? "") + " · " + days;
                default: return Loc.TriggerManual;
            }
        }

        static string DaysShort(List<int> days)
        {
            string[] names = Loc.DayShort;
            int[] order = { 1, 2, 3, 4, 5, 6, 0 };
            var parts = new List<string>();
            foreach (int d in order)
                if (days.Contains(d)) parts.Add(names[d]);
            return string.Join(", ", parts.ToArray());
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _tips.Dispose();
            base.Dispose(disposing);
        }
    }
}
