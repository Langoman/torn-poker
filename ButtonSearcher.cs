using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Au.Types;

class ButtonSearcher
{
    public RECT Button1 { get; set; }
    public RECT Button2{ get; set; }
    public RECT Button3 { get; set; }
    public RECT ButtonAreas { get; set; }
    public RECT CashArea { get; set; }
    public RECT YourTurnArea { get; set; }

    public ButtonSearcher()
    {
        Button1 = RECT.FromLTRB(777,871, 950,897);
        Button2 = RECT.FromLTRB(961,872, 1138,897);
        Button3 = RECT.FromLTRB(1147, 871, 1323, 897);
        ButtonAreas = RECT.FromLTRB(193, 968, 751, 1002);
        CashArea = RECT.FromLTRB(381, 787, 492, 803);
        YourTurnArea = RECT.FromLTRB(1060,678, 1160,708);
    }

    public Bitmap CaptureB1Bitmap()
    {
        var r = new Rectangle(Button1.left, Button1.top, Button1.right - Button1.left, Button1.bottom - Button1.top);
        return Scraper.CaptureRect(r);
    }

    public Bitmap CaptureB2Bitmap()
    {
        var r = new Rectangle(Button2.left, Button2.top, Button2.right - Button2.left, Button2.bottom - Button2.top);
        return Scraper.CaptureRect(r);
    }

    public Bitmap CaptureB3Bitmap()
    {
        var r = new Rectangle(Button3.left, Button3.top, Button3.right - Button3.left, Button3.bottom - Button3.top);
        return Scraper.CaptureRect(r);
    }

    public Bitmap CaptureCashBitmap()
    {
        var r = new Rectangle(CashArea.left, CashArea.top, CashArea.right - CashArea.left, CashArea.bottom - CashArea.top);
        return Scraper.CaptureRect(r);
    }
    public Bitmap CaptureTurnBitmap()
    {
        var r = new Rectangle(YourTurnArea.left, YourTurnArea.top, YourTurnArea.right - YourTurnArea.left, YourTurnArea.bottom - YourTurnArea.top);
        return Scraper.CaptureRect(r);
    }
}
