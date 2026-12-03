using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

class PngToIco {
    static int Main(string[] args) {
        if (args.Length < 2) {
            Console.Error.WriteLine("Usage: PngToIco in.png out.ico");
            return 1;
        }
        string inPath = args[0];
        string outPath = args[1];
        int[] sizes = { 16, 32, 48, 64, 128, 256 };
        using (var src = new Bitmap(inPath)) {
            var images = new List<byte[]>();
            foreach (int s in sizes) {
                using (var bmp = new Bitmap(s, s, PixelFormat.Format32bppArgb))
                using (var g = Graphics.FromImage(bmp)) {
                    g.Clear(Color.Transparent);
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.SmoothingMode = SmoothingMode.HighQuality;
                    g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    g.DrawImage(src, 0, 0, s, s);
                    using (var ms = new MemoryStream()) {
                        bmp.Save(ms, ImageFormat.Png);
                        images.Add(ms.ToArray());
                    }
                }
            }
            WriteIco(outPath, images, sizes);
        }
        Console.WriteLine("OK " + outPath);
        return 0;
    }

    static void WriteIco(string path, List<byte[]> pngs, int[] sizes) {
        using (var fs = File.Create(path))
        using (var bw = new BinaryWriter(fs)) {
            bw.Write((short)0);
            bw.Write((short)1);
            bw.Write((short)pngs.Count);
            int dataOffset = 6 + 16 * pngs.Count;
            var offsets = new int[pngs.Count];
            for (int i = 0; i < pngs.Count; i++) {
                offsets[i] = dataOffset;
                dataOffset += pngs[i].Length;
            }
            for (int i = 0; i < pngs.Count; i++) {
                int sz = sizes[i];
                bw.Write((byte)(sz >= 256 ? 0 : sz));
                bw.Write((byte)(sz >= 256 ? 0 : sz));
                bw.Write((byte)0);
                bw.Write((byte)0);
                bw.Write((short)1);
                bw.Write((short)32);
                bw.Write(pngs[i].Length);
                bw.Write(offsets[i]);
            }
            for (int i = 0; i < pngs.Count; i++) bw.Write(pngs[i]);
        }
    }
}
