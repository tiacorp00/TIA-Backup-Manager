using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

// Generates several memorable TIA Backup icon candidates into a folder.
class MakeIconVariants {
    const int Size = 256;

    static int Main(string[] args) {
        string dir = args.Length > 0 ? args[0] : "icons";
        Directory.CreateDirectory(dir);

        Save(dir, "01-circle-spin.png", Draw01_CircleSpin);
        Save(dir, "02-squircle-orbit.png", Draw02_SquircleOrbit);
        Save(dir, "03-circle-arrow-disk.png", Draw03_CircleArrowDisk);
        Save(dir, "04-squircle-spiral.png", Draw04_SquircleSpiral);
        Save(dir, "05-hex-spin.png", Draw05_HexSpin);
        Save(dir, "06-circle-bold-arrow.png", Draw06_CircleBoldArrow);

        // Contact sheet for easy picking
        MakeSheet(dir, new[] {
            "01-circle-spin.png",
            "02-squircle-orbit.png",
            "03-circle-arrow-disk.png",
            "04-squircle-spiral.png",
            "05-hex-spin.png",
            "06-circle-bold-arrow.png"
        });
        Console.WriteLine("OK " + Path.GetFullPath(dir));
        return 0;
    }

    delegate void Drawer(Graphics g, float S);

    static void Save(string dir, string name, Drawer draw) {
        using (var bmp = new Bitmap(Size, Size, PixelFormat.Format32bppArgb))
        using (var g = Graphics.FromImage(bmp)) {
            Prep(g);
            g.Clear(Color.Transparent);
            draw(g, Size);
            bmp.Save(Path.Combine(dir, name), ImageFormat.Png);
        }
        Console.WriteLine("  " + name);
    }

    static void Prep(Graphics g) {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        g.CompositingQuality = CompositingQuality.HighQuality;
    }

    static void MakeSheet(string dir, string[] names) {
        int cell = 200, pad = 16, cols = 3, rows = 2;
        int w = cols * cell + (cols + 1) * pad;
        int h = rows * cell + (rows + 1) * pad + 28;
        using (var sheet = new Bitmap(w, h, PixelFormat.Format32bppArgb))
        using (var g = Graphics.FromImage(sheet)) {
            Prep(g);
            g.Clear(Color.FromArgb(13, 17, 23));
            using (var font = new Font("Segoe UI", 11f, FontStyle.Bold))
            for (int i = 0; i < names.Length; i++) {
                int col = i % cols, row = i / cols;
                int x = pad + col * (cell + pad);
                int y = pad + row * (cell + pad);
                using (var img = Image.FromFile(Path.Combine(dir, names[i])))
                    g.DrawImage(img, x + 20, y + 8, 140, 140);
                string label = Path.GetFileNameWithoutExtension(names[i]);
                var sz = g.MeasureString(label, font);
                using (var br = new SolidBrush(Color.FromArgb(200, 210, 220)))
                    g.DrawString(label, font, br, x + (cell - sz.Width) / 2f, y + 152f);
            }
            sheet.Save(Path.Combine(dir, "_preview-all.png"), ImageFormat.Png);
        }
    }

    // ── shared helpers ──

    static void FillCircleGrad(Graphics g, RectangleF tile, Color a, Color b) {
        using (var path = new GraphicsPath()) {
            path.AddEllipse(tile);
            using (var br = new LinearGradientBrush(tile, a, b, 48f)) g.FillPath(br, path);
            Glow(g, path, tile);
            using (var pen = new Pen(Color.FromArgb(50, 255, 255, 255), 3.5f)) g.DrawPath(pen, path);
        }
    }

    static void FillRoundGrad(Graphics g, RectangleF tile, float rad, Color a, Color b) {
        using (var path = RoundRect(tile, rad)) {
            using (var br = new LinearGradientBrush(tile, a, b, 52f)) g.FillPath(br, path);
            Glow(g, path, tile);
            using (var pen = new Pen(Color.FromArgb(50, 255, 255, 255), 3.5f)) g.DrawPath(pen, path);
        }
    }

    static void Glow(Graphics g, GraphicsPath path, RectangleF tile) {
        using (var glow = new PathGradientBrush(path)) {
            glow.CenterPoint = new PointF(tile.X + tile.Width * 0.3f, tile.Y + tile.Height * 0.25f);
            glow.CenterColor = Color.FromArgb(80, 255, 255, 255);
            glow.SurroundColors = new[] { Color.FromArgb(0, 255, 255, 255) };
            g.FillPath(glow, path);
        }
    }

    static GraphicsPath RoundRect(RectangleF r, float radius) {
        float d = radius * 2f;
        var path = new GraphicsPath();
        path.AddArc(r.X, r.Y, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    static void DrawArcArrow(Graphics g, PointF c, float r, float stroke, float start, float sweep,
        float headHalf, float headLen) {
        using (var pen = new Pen(Color.White, stroke)) {
            pen.StartCap = LineCap.Round;
            pen.EndCap = LineCap.Flat;
            g.DrawArc(pen, c.X - r, c.Y - r, r * 2f, r * 2f, start, sweep);
        }
        double end = (start + sweep) * Math.PI / 180.0;
        var p = new PointF(c.X + r * (float)Math.Cos(end), c.Y + r * (float)Math.Sin(end));
        var tan = new PointF(-(float)Math.Sin(end), (float)Math.Cos(end));
        var n = new PointF((float)Math.Cos(end), (float)Math.Sin(end));
        var tip = new PointF(p.X + tan.X * headLen, p.Y + tan.Y * headLen);
        var a = new PointF(p.X + n.X * headHalf - tan.X * 4f, p.Y + n.Y * headHalf - tan.Y * 4f);
        var b = new PointF(p.X - n.X * headHalf - tan.X * 4f, p.Y - n.Y * headHalf - tan.Y * 4f);
        using (var path = new GraphicsPath()) {
            path.AddPolygon(new[] { tip, a, b });
            using (var br = new SolidBrush(Color.White)) g.FillPath(br, path);
            using (var pen = new Pen(Color.White, 7f) { LineJoin = LineJoin.Round }) g.DrawPath(pen, path);
        }
    }

    static Color PurpleA { get { return Color.FromArgb(0xC4, 0x9A, 0xFF); } }
    static Color PurpleB { get { return Color.FromArgb(0x4C, 0x1D, 0xB0); } }
    static Color PurpleA2 { get { return Color.FromArgb(0xB3, 0x86, 0xFF); } }
    static Color PurpleB2 { get { return Color.FromArgb(0x5E, 0x2F, 0xC4); } }

    // 1) Current style: circle + one spin arrow + core
    static void Draw01_CircleSpin(Graphics g, float S) {
        var tile = new RectangleF(10, 10, S - 20, S - 20);
        FillCircleGrad(g, tile, PurpleA, PurpleB);
        var c = new PointF(S / 2f, S / 2f);
        float core = 34f;
        using (var br = new SolidBrush(Color.FromArgb(245, 255, 255, 255)))
            g.FillEllipse(br, c.X - core, c.Y - core, core * 2, core * 2);
        DrawArcArrow(g, c, 74f, 26f, 125f, 295f, 34f, 44f);
    }

    // 2) Squircle + orbiting arrow around two stacked plates (backup layers)
    static void Draw02_SquircleOrbit(Graphics g, float S) {
        var tile = new RectangleF(10, 10, S - 20, S - 20);
        FillRoundGrad(g, tile, 56f, PurpleA2, PurpleB2);
        var c = new PointF(S / 2f, S / 2f);
        // stacked plates
        for (int i = 0; i < 3; i++) {
            float y = c.Y - 10f + i * 14f;
            float w = 52f - i * 2f;
            using (var br = new SolidBrush(Color.FromArgb(230 - i * 20, 255, 255, 255)))
                g.FillEllipse(br, c.X - w, y - 10f, w * 2f, 22f);
        }
        DrawArcArrow(g, c, 78f, 22f, 200f, 250f, 30f, 38f);
    }

    // 3) Circle + thick arrow wrapping a hard-disk style cylinder
    static void Draw03_CircleArrowDisk(Graphics g, float S) {
        var tile = new RectangleF(10, 10, S - 20, S - 20);
        FillCircleGrad(g, tile, PurpleA, PurpleB);
        var c = new PointF(S / 2f, S / 2f);
        // cylinder (disk)
        float dw = 48f, dh = 18f;
        using (var br = new SolidBrush(Color.White)) {
            g.FillEllipse(br, c.X - dw, c.Y - 28f, dw * 2, dh);
            g.FillRectangle(br, c.X - dw, c.Y - 20f, dw * 2, 36f);
            g.FillEllipse(br, c.X - dw, c.Y + 10f, dw * 2, dh);
        }
        using (var pen = new Pen(Color.FromArgb(60, 76, 29, 176), 2.5f)) {
            g.DrawEllipse(pen, c.X - dw, c.Y - 28f, dw * 2, dh);
            g.DrawEllipse(pen, c.X - dw, c.Y - 6f, dw * 2, dh);
        }
        DrawArcArrow(g, c, 80f, 24f, 40f, 280f, 32f, 42f);
    }

    // 4) Squircle + spiral-like double turn (one continuous feel, two arcs)
    static void Draw04_SquircleSpiral(Graphics g, float S) {
        var tile = new RectangleF(10, 10, S - 20, S - 20);
        FillRoundGrad(g, tile, 56f, PurpleA2, PurpleB2);
        var c = new PointF(S / 2f, S / 2f);
        // Same place/size as original; arc only under the hub (bottom).
        using (var pen = new Pen(Color.FromArgb(90, 255, 255, 255), 10f)) {
            pen.StartCap = LineCap.Round;
            pen.EndCap = LineCap.Round;
            // Left side, nudged a bit counter-clockwise from 115°.
            g.DrawArc(pen, c.X - 42, c.Y - 42, 84, 84, 78f, 160f);
        }
        DrawArcArrow(g, c, 72f, 24f, 30f, 300f, 32f, 40f);
        using (var br = new SolidBrush(Color.White))
            g.FillEllipse(br, c.X - 16, c.Y - 16, 32, 32);
    }

    // 5) Hexagon badge + spin arrow (very distinctive silhouette)
    static void Draw05_HexSpin(Graphics g, float S) {
        var c = new PointF(S / 2f, S / 2f);
        float R = 112f;
        using (var path = new GraphicsPath()) {
            var pts = new PointF[6];
            for (int i = 0; i < 6; i++) {
                double a = Math.PI / 6.0 + i * Math.PI / 3.0;
                pts[i] = new PointF(c.X + R * (float)Math.Cos(a), c.Y + R * (float)Math.Sin(a));
            }
            path.AddPolygon(pts);
            var bounds = path.GetBounds();
            using (var br = new LinearGradientBrush(bounds, PurpleA, PurpleB, 50f)) g.FillPath(br, path);
            Glow(g, path, bounds);
            using (var pen = new Pen(Color.FromArgb(55, 255, 255, 255), 4f)) g.DrawPath(pen, path);
        }
        using (var br = new SolidBrush(Color.White))
            g.FillEllipse(br, c.X - 28, c.Y - 28, 56, 56);
        DrawArcArrow(g, c, 68f, 24f, 110f, 290f, 30f, 40f);
    }

    // 6) Circle + oversized single arrow (almost full ring, max recognition)
    static void Draw06_CircleBoldArrow(Graphics g, float S) {
        var tile = new RectangleF(8, 8, S - 16, S - 16);
        FillCircleGrad(g, tile, Color.FromArgb(0xD0, 0xA8, 0xFF), Color.FromArgb(0x3B, 0x0F, 0x9A));
        var c = new PointF(S / 2f, S / 2f);
        // soft inner disc
        using (var br = new SolidBrush(Color.FromArgb(35, 255, 255, 255)))
            g.FillEllipse(br, c.X - 50, c.Y - 50, 100, 100);
        DrawArcArrow(g, c, 70f, 32f, 135f, 305f, 40f, 52f);
        using (var br = new SolidBrush(Color.White))
            g.FillEllipse(br, c.X - 22, c.Y - 22, 44, 44);
    }
}
