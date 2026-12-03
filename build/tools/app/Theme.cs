using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace TiaBackup
{
    interface ISurface
    {
        Color SurfaceColor { get; }
    }

    static class Theme
    {
        public static readonly Color Bg = Color.FromArgb(0x0D, 0x11, 0x17);
        public static readonly Color Rail = Color.FromArgb(0x0A, 0x0D, 0x12);
        public static readonly Color Panel = Color.FromArgb(0x16, 0x1B, 0x22);
        public static readonly Color Panel2 = Color.FromArgb(0x1C, 0x22, 0x30);
        public static readonly Color Border = Color.FromArgb(0x2A, 0x31, 0x3C);
        public static readonly Color BorderStrong = Color.FromArgb(0x3A, 0x42, 0x50);
        public static readonly Color Text = Color.FromArgb(0xE6, 0xED, 0xF3);
        public static readonly Color Muted = Color.FromArgb(0x8B, 0x94, 0x9E);
        public static readonly Color Accent = Color.FromArgb(0xA3, 0x71, 0xF7);
        public static readonly Color AccentStrong = Color.FromArgb(0x89, 0x57, 0xE5);
        public static readonly Color AccentText = Color.FromArgb(0xEC, 0xDF, 0xFF);
        public static readonly Color Ok = Color.FromArgb(0x3F, 0xB9, 0x50);
        public static readonly Color Warn = Color.FromArgb(0xD2, 0x99, 0x22);
        public static readonly Color Danger = Color.FromArgb(0xF8, 0x51, 0x49);

        public static readonly Font Ui = new Font("Segoe UI", 9.75f, FontStyle.Regular);
        public static readonly Font UiBold = new Font("Segoe UI Semibold", 9.75f, FontStyle.Regular);
        public static readonly Font CardTitle = new Font("Segoe UI Semibold", 11.25f, FontStyle.Regular);
        public static readonly Font Title = new Font("Segoe UI Semibold", 15f, FontStyle.Regular);
        public static readonly Font Small = new Font("Segoe UI", 8.75f, FontStyle.Regular);
        public static readonly Font SmallSemi = new Font("Segoe UI Semibold", 8.75f, FontStyle.Regular);
        public static readonly Font RailFont = new Font("Segoe UI Semibold", 8.25f, FontStyle.Regular);

        [DllImport("dwmapi.dll")]
        static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);

        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
        static extern int SetWindowTheme(IntPtr hwnd, string appName, string idList);

        public static void StyleForm(Form f)
        {
            f.BackColor = Bg;
            f.ForeColor = Text;
            f.Font = Ui;
            if (f.IsHandleCreated) DarkTitleBar(f.Handle);
            f.HandleCreated += (s, e) => DarkTitleBar(f.Handle);
        }

        static void DarkTitleBar(IntPtr hwnd)
        {
            try
            {
                int on = 1;
                // 20 = DWMWA_USE_IMMERSIVE_DARK_MODE (Win10 20H1+), 19 = same attribute on older builds.
                if (DwmSetWindowAttribute(hwnd, 20, ref on, 4) != 0)
                    DwmSetWindowAttribute(hwnd, 19, ref on, 4);
                // 35/36 = caption and title text colors, Windows 11 only; ignored on Windows 10.
                int caption = ColorRef(Bg);
                DwmSetWindowAttribute(hwnd, 35, ref caption, 4);
                int text = ColorRef(Text);
                DwmSetWindowAttribute(hwnd, 36, ref text, 4);
            }
            catch { }
        }

        static int ColorRef(Color c)
        {
            return c.R | (c.G << 8) | (c.B << 16);
        }

        public static void DarkScrollbars(Control c)
        {
            if (c.IsHandleCreated) ApplyDarkScroll(c);
            c.HandleCreated += (s, e) => ApplyDarkScroll(c);
        }

        static void ApplyDarkScroll(Control c)
        {
            try { SetWindowTheme(c.Handle, "DarkMode_Explorer", null); }
            catch { }
        }

        public static Color SurfaceOf(Control c)
        {
            for (Control p = c.Parent; p != null; p = p.Parent)
            {
                var s = p as ISurface;
                if (s != null) return s.SurfaceColor;
                if (p.BackColor.A == 255) return p.BackColor;
            }
            return Bg;
        }

        public static Color Mix(Color a, Color b, float t)
        {
            return Color.FromArgb(
                255,
                (int)(a.R + (b.R - a.R) * t),
                (int)(a.G + (b.G - a.G) * t),
                (int)(a.B + (b.B - a.B) * t));
        }

        public static RoundButton MakeButton(string text, bool primary)
        {
            return new RoundButton
            {
                Text = text,
                Primary = primary,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink
            };
        }

        public static RoundButton MakeIconButton(GlyphKind glyph, bool primary, bool danger)
        {
            return new RoundButton
            {
                Glyph = glyph,
                Primary = primary,
                Danger = danger,
                Size = new Size(40, 40)
            };
        }

        public static GraphicsPath RoundRect(RectangleF r, float radius)
        {
            var path = new GraphicsPath();
            float d = radius * 2f;
            if (d > r.Width) d = r.Width;
            if (d > r.Height) d = r.Height;
            if (d <= 0f)
            {
                path.AddRectangle(r);
                return path;
            }
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
