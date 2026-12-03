using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace TiaBackup
{
    enum GlyphKind
    {
        None,
        Play,
        Edit,
        Trash,
        Plus,
        Rules,
        Settings,
        Log,
        Folder,
        Check,
        Shield,
        Refresh,
        Stop
    }

    static class Glyphs
    {
        /// <summary>Draws a line icon designed on a 24x24 grid, scaled into <paramref name="box"/>.</summary>
        public static void Draw(Graphics g, GlyphKind kind, RectangleF box, Color color, float stroke)
        {
            if (kind == GlyphKind.None) return;
            var state = g.Save();
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TranslateTransform(box.X, box.Y);
            g.ScaleTransform(box.Width / 24f, box.Height / 24f);
            using (var pen = new Pen(color, stroke))
            using (var brush = new SolidBrush(color))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                pen.LineJoin = LineJoin.Round;
                switch (kind)
                {
                    case GlyphKind.Play:
                    {
                        var tri = new[] { P(8.5f, 6f), P(18f, 12f), P(8.5f, 18f) };
                        g.FillPolygon(brush, tri);
                        g.DrawPolygon(pen, tri);
                        break;
                    }
                    case GlyphKind.Edit:
                    {
                        g.DrawPolygon(pen, new[] { P(4.5f, 19.5f), P(5.3f, 15.7f), P(15.6f, 5.4f), P(18.6f, 8.4f), P(8.3f, 18.7f) });
                        g.DrawLine(pen, 13.4f, 7.6f, 16.4f, 10.6f);
                        break;
                    }
                    case GlyphKind.Trash:
                    {
                        g.DrawLine(pen, 4.5f, 7f, 19.5f, 7f);
                        g.DrawLines(pen, new[] { P(9.5f, 7f), P(9.5f, 4.5f), P(14.5f, 4.5f), P(14.5f, 7f) });
                        g.DrawLines(pen, new[] { P(6.5f, 7f), P(7.4f, 19.5f), P(16.6f, 19.5f), P(17.5f, 7f) });
                        g.DrawLine(pen, 10.2f, 10.8f, 10.2f, 16f);
                        g.DrawLine(pen, 13.8f, 10.8f, 13.8f, 16f);
                        break;
                    }
                    case GlyphKind.Plus:
                    {
                        g.DrawLine(pen, 12f, 5f, 12f, 19f);
                        g.DrawLine(pen, 5f, 12f, 19f, 12f);
                        break;
                    }
                    case GlyphKind.Rules:
                    {
                        using (var front = Theme.RoundRect(new RectangleF(9f, 9f, 11f, 11f), 2.2f))
                            g.DrawPath(pen, front);
                        g.DrawLines(pen, new[] { P(6.5f, 15f), P(5.6f, 15f), P(4f, 13.4f), P(4f, 5.6f), P(5.6f, 4f), P(13.4f, 4f), P(15f, 5.6f), P(15f, 6.5f) });
                        break;
                    }
                    case GlyphKind.Settings:
                    {
                        g.DrawEllipse(pen, 9.2f, 9.2f, 5.6f, 5.6f);
                        g.DrawEllipse(pen, 5.8f, 5.8f, 12.4f, 12.4f);
                        for (int i = 0; i < 8; i++)
                        {
                            double a = i * Math.PI / 4.0;
                            float cos = (float)Math.Cos(a);
                            float sin = (float)Math.Sin(a);
                            g.DrawLine(pen, 12f + 6.2f * cos, 12f + 6.2f * sin, 12f + 8.8f * cos, 12f + 8.8f * sin);
                        }
                        break;
                    }
                    case GlyphKind.Log:
                    {
                        using (var doc = Theme.RoundRect(new RectangleF(5f, 3.5f, 14f, 17f), 2.5f))
                            g.DrawPath(pen, doc);
                        g.DrawLine(pen, 8.5f, 8.5f, 15.5f, 8.5f);
                        g.DrawLine(pen, 8.5f, 12f, 15.5f, 12f);
                        g.DrawLine(pen, 8.5f, 15.5f, 12.5f, 15.5f);
                        break;
                    }
                    case GlyphKind.Folder:
                    {
                        g.DrawPolygon(pen, new[] { P(3.5f, 6.5f), P(4.5f, 5f), P(9.2f, 5f), P(11f, 7f), P(19.5f, 7f), P(20.5f, 8f), P(20.5f, 18f), P(19.5f, 19f), P(4.5f, 19f), P(3.5f, 18f) });
                        break;
                    }
                    case GlyphKind.Check:
                    {
                        g.DrawLines(pen, new[] { P(5.5f, 12.5f), P(10f, 17f), P(18.5f, 7.5f) });
                        break;
                    }
                    case GlyphKind.Shield:
                    {
                        g.DrawPolygon(pen, new[] { P(12f, 3.5f), P(19f, 6.2f), P(19f, 11.5f), P(16.2f, 16.6f), P(12f, 20f), P(7.8f, 16.6f), P(5f, 11.5f), P(5f, 6.2f) });
                        g.DrawLines(pen, new[] { P(9f, 12f), P(11.2f, 14.2f), P(15.2f, 9.8f) });
                        break;
                    }
                    case GlyphKind.Refresh:
                    {
                        g.DrawArc(pen, 5f, 5f, 14f, 14f, 40f, 280f);
                        g.DrawLines(pen, new[] { P(18.8f, 4.2f), P(18.8f, 8.4f), P(14.6f, 8.4f) });
                        break;
                    }
                    case GlyphKind.Stop:
                    {
                        using (var sq = Theme.RoundRect(new RectangleF(7f, 7f, 10f, 10f), 1.8f))
                        {
                            g.FillPath(brush, sq);
                            g.DrawPath(pen, sq);
                        }
                        break;
                    }
                }
            }
            g.Restore(state);
        }

        static PointF P(float x, float y)
        {
            return new PointF(x, y);
        }
    }
}
