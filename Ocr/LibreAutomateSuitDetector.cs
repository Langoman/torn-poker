using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Au.Types;
using DeckOfCardsLibrary;

class LibreAutomateSuitDetector
{
    // Read a pixel color from screen using Au.A via reflection if available, otherwise use Screenshot sampling
    static Color GetScreenPixel(int x, int y)
    {
        try
        {
            var aType = Type.GetType("Au.A, Au");
            if (aType != null)
            {
                var mi = aType.GetMethod("ScreenGetPixel", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
                if (mi != null)
                {
                    var val = mi.Invoke(null, new object[] { x, y });
                    if (val is uint u)
                    {
                        int r = (int)(u & 0xFF);
                        int g = (int)((u >> 8) & 0xFF);
                        int b = (int)((u >> 16) & 0xFF);
                        return Color.FromArgb(r, g, b);
                    }
                }
            }
        }
        catch { }
        // capturar bitmap 1x1 como fallback
        var bmp = Scraper.CaptureRect(new Rectangle(x, y, 1, 1));
        var c = bmp.GetPixel(0, 0);
        bmp.Dispose();
        return c;
    }


    public static Color getAverageColor(Bitmap bmp)
    {
        // Safe, fast pixel access using LockBits + Marshal.Copy
        try
        {
            var rect = new Rectangle(0, 0, bmp.Width, bmp.Height);
            var bmpData = bmp.LockBits(rect, System.Drawing.Imaging.ImageLockMode.ReadOnly, bmp.PixelFormat);
            try
            {
                int bytesPerPixel = System.Drawing.Image.GetPixelFormatSize(bmp.PixelFormat) / 8;
                int height = Math.Abs(bmpData.Height);
                int width = bmpData.Width;
                int stride = Math.Abs(bmpData.Stride);
                int byteCount = stride * bmpData.Height;
                var pixels = new byte[byteCount];
                System.Runtime.InteropServices.Marshal.Copy(bmpData.Scan0, pixels, 0, byteCount);

                long sumR = 0, sumG = 0, sumB = 0;
                for (int y = 0; y < bmpData.Height; y++)
                {
                    int row = y * stride;
                    for (int x = 0; x < width; x++)
                    {
                        int idx = row + x * bytesPerPixel;
                        byte b = pixels[idx + 0];
                        byte g = pixels[idx + 1];
                        byte r = pixels[idx + 2];
                        sumR += r;
                        sumG += g;
                        sumB += b;
                    }
                }
                int total = width * bmpData.Height;
                return Color.FromArgb((int)(sumR / total), (int)(sumG / total), (int)(sumB / total));
            }
            finally
            {
                bmp.UnlockBits(bmpData);
            }
        }
        catch
        {
            // fallback: safe but slower
            int r = 0, g = 0, b = 0;
            int total = 0;
            for (int x = 0; x < bmp.Width; x++)
            {
                for (int y = 0; y < bmp.Height; y++)
                {
                    Color clr = bmp.GetPixel(x, y);
                    r += clr.R;
                    g += clr.G;
                    b += clr.B;
                    total++;
                }
            }
            return Color.FromArgb(r / total, g / total, b / total);
        }
    }

    // cores dos naipes: S:353535; C:3DBA55; D:1C7CCF; H: EA4545;
    public static DeckOfCardsLibrary.Card.Suit DetectSuit(Bitmap bmp)
    {
        // Do not dispose bmp here; caller should manage lifetime.
        Color c = getAverageColor(bmp);
        // compara as cores após um certo limiar
        if (c.R > 160) return DeckOfCardsLibrary.Card.Suit.Hearts;
        if (c.B > 140) return DeckOfCardsLibrary.Card.Suit.Diamonds;
        if (c.G > 130) return DeckOfCardsLibrary.Card.Suit.Clubs;
        if (c.R < 90 && c.G < 90 && c.B < 90) return DeckOfCardsLibrary.Card.Suit.Spades;
        return Card.Suit.Spades;
    }
}
