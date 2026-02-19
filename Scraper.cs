using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

class Scraper
{
    // Captura uma área retangular
    public static Bitmap CaptureRect(Rectangle area)
    {
        var bmp = new Bitmap(area.Width, area.Height, System.Drawing.Imaging.PixelFormat.Format24bppRgb);
        using (var g = Graphics.FromImage(bmp))
        {
            g.CopyFromScreen(area.Left, area.Top, 0, 0, area.Size, CopyPixelOperation.SourceCopy);
        }
        return bmp;
    }

    // Capturar a tela cheia (chama o método capturerect mas pra tela cheia)
    public static Bitmap CaptureScreen()
    {
        var screenBounds = System.Windows.Forms.Screen.PrimaryScreen.Bounds;
        return CaptureRect(screenBounds);
    }
}
