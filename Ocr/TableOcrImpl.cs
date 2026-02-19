using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Au;
using Au.Types;
using DeckOfCardsLibrary;
using GameOverlay.Drawing;

class TableOcrImpl : ITableOcr
{
    int[] potCoords = { 406, 530, 541, 565 };
    private readonly TesseractTableOcr _tess;
    private readonly TableCardSearcher[] _searchers;

    public TableOcrImpl()
    {
        _tess = new TesseractTableOcr();
        _searchers = new TableCardSearcher[7];
        for (int i = 0; i < 7; i++) _searchers[i] = new TableCardSearcher(i);
    }

    public List<Card> GetTableCards()
    {
        var res = new List<Card>();
        for (int i = 0; i < 5; i++)
        {
            var s = _searchers[i];
            using var bmpRankOriginal = s.CaptureRankBitmap();
            using var bmpSuit = s.CaptureSuitBitmap();

            // Upsample synchronously (cheaper than spawning tasks repeatedly)
            using var upsampled = UpsampleBitmap(bmpRankOriginal, 2);

            // Recognize rank synchronously (Tesseract is protected by a lock internally)
            string raw = _tess.RecognizeRank(upsampled).Trim();

            // Detect suit (fast, uses optimized LockBits implementation)
            var suit = LibreAutomateSuitDetector.DetectSuit(bmpSuit);

            var rank = ParseRank(raw);
            res.Add(new Card(rank, suit));
        }
        return res;
    }

    public List<Card> GetHandCards()
    {
        var res = new List<Card>();
        for (int i = 5; i < 7; i++)
        {
            var s = _searchers[i];
            using var bmpRankOriginal = s.CaptureRankBitmap();
            using var bmpSuit = s.CaptureSuitBitmap();

            using var upsampled = UpsampleBitmap(bmpRankOriginal, 2);
            string raw = _tess.RecognizeRank(upsampled).Trim();
            var suit = LibreAutomateSuitDetector.DetectSuit(bmpSuit);

            var rank = ParseRank(raw);
            res.Add(new Card(rank, suit));
        }
        return res;
    }

    public float GetPotValue()
    {
        var coords = potCoords;
        var r = new System.Drawing.Rectangle(coords[0], coords[1], coords[2] - coords[0], coords[3] - coords[1]);
        using var bmp = Scraper.CaptureRect(r);
        string txt = "0";

        using var up = UpsampleBitmap(bmp, 2);
        txt = _tess.Recognize(up);

        return PotParser(txt);
    }

    public float GetCallValue()
    {
        var bS = new ButtonSearcher();
        var r = new System.Drawing.Rectangle(bS.Button2.left, bS.Button2.top, bS.Button2.Width, bS.Button2.Height);
        using var bmp = Scraper.CaptureRect(r);
        using var up = UpsampleBitmap(bmp, 2);
        var txt = _tess.Recognize(up);
        float txtReturn = PotParser(txt);
        Console.WriteLine(txtReturn);
        return txtReturn;
    }

    public List<ButtonInfo.Available> GetAvailableButtons()
    {
        //placeholder seco
        var ButtonInfoList = new List<ButtonInfo.Available>();
        var bS = new ButtonSearcher();

        var rB1 = new System.Drawing.Rectangle(bS.Button1.left, bS.Button1.top, bS.Button1.Width, bS.Button1.Height);
        var bmpB1 = Scraper.CaptureRect(rB1);
        var rB2 = new System.Drawing.Rectangle(bS.Button2.left, bS.Button2.top, bS.Button2.Width, bS.Button2.Height);
        var bmpB2 = Scraper.CaptureRect(rB2);
        var rB3 = new System.Drawing.Rectangle(bS.Button3.left, bS.Button3.top, bS.Button3.Width, bS.Button3.Height);
        var bmpB3 = Scraper.CaptureRect(rB3);

        var txt1 = _tess.Recognize(bmpB1);
        var txt2 = _tess.Recognize(bmpB2);
        var txt3 = _tess.Recognize(bmpB3);

        if (txt1 != "" && txt1 != null)
        {
            if (txt1.ToLower()[0] == 'a')
            {
                ButtonInfoList.Add(ButtonInfo.Available.AllIn);
            }
            if (txt1.ToLower()[0] == 'r')
            {
                ButtonInfoList.Add(ButtonInfo.Available.Raise);
            }
            if (txt1.ToLower()[0] == 'b')
            {
                ButtonInfoList.Add(ButtonInfo.Available.Bet);
            }
        }
        else if (txt1 == "" || txt1 == null)
        {
            ButtonInfoList.Add(ButtonInfo.Available.Unreadable);
        }
        //-------------------------------
        if (txt2 != "" && txt2 != null)
        {
            if (txt2.ToLower()[1] == 'a')
            {
                ButtonInfoList.Add(ButtonInfo.Available.Call);
            }
            if (txt2.ToLower()[1] == 'h')
            {
                ButtonInfoList.Add(ButtonInfo.Available.Check);
            }
        }
        else if (txt2 == "" || txt2 == null)
        {
            ButtonInfoList.Add(ButtonInfo.Available.Unreadable);
        }

        if (txt3 != "" && txt3 != null)
        {
            ButtonInfoList.Add(ButtonInfo.Available.Fold);
        }
        else if (txt3 == "" || txt3 == null)
        {
            ButtonInfoList.Add(ButtonInfo.Available.Unreadable);
        }
        return ButtonInfoList;
    }

    public static bool IsYourTurn()
    {
        var bS = new ButtonSearcher();
        var r = new RECT(bS.YourTurnArea.left, bS.YourTurnArea.top, bS.YourTurnArea.Width, bS.YourTurnArea.Height);
        var bmp = Scraper.CaptureRect(r);
        Bitmap bmpTimer = new Bitmap(System.Drawing.Image.FromFile("C:\\timer.png"));
        var result = uiimage.find(r, bmpTimer, 0, 10);
        if (result != null)
        {
            Console.WriteLine("Your turn found!");
            bmp.Dispose();
            bmpTimer.Dispose();
            return true;
        }
        bmp.Dispose();
        bmpTimer.Dispose();
        return false;
    }

    Card.Rank ParseRank(string raw)
    {
        int v = 0;
        raw = raw.Replace("\n", "").Replace("\r", "").Trim();
        if (raw.Length == 0) return 0;
        raw = raw.ToUpper();
        if (raw == "A") return Card.Rank.Ace;
        if (raw == "K") return Card.Rank.King;
        if (raw == "Q") return Card.Rank.Queen;
        if (raw == "J") return Card.Rank.Jack;
        if (raw == "T" || raw == "10") return Card.Rank.Ten;
        if (int.TryParse(raw, out v)) { if (int.Parse(raw) > 10 || int.Parse(raw) < 2) { return 0; } }
        if (int.TryParse(raw, out v)) return (Card.Rank)v;
        // tenta achar numeros dentro
        var digits = new string(raw.Where(c => char.IsDigit(c)).ToArray());
        if (int.TryParse(digits, out v)) return (Card.Rank)v;
        return 0;
    }

    public static Bitmap ConvertToGrayscale(Bitmap original)//COPIADO DO GIST
    {
        // Create a new bitmap with the same dimensions
        Bitmap grayscaleImage = new Bitmap(original.Width, original.Height);

        for (int y = 0; y < original.Height; y++)
        {
            for (int x = 0; x < original.Width; x++)
            {
                System.Drawing.Color pixelColor = original.GetPixel(x, y);
                int r = pixelColor.R;
                int g = pixelColor.G;
                int b = pixelColor.B;

                // Calculate the grayscale value using the luminosity method
                int grayValue = (int)(0.2126 * r + 0.7152 * g + 0.0722 * b); //

                // Set the new pixel color (R, G, and B are the same for grayscale)
                grayscaleImage.SetPixel(x, y, System.Drawing.Color.FromArgb(grayValue, grayValue, grayValue));
            }
        }
        return grayscaleImage;
    }

    public static Bitmap BinarizeThreshold(Bitmap original)//orgulho do país
    {
        // Create a new bitmap with the same dimensions
        Bitmap bin = new Bitmap(original.Width, original.Height);
        int threshold = 180;
        original = ConvertToGrayscale(original);
        for (int y = 0; y < original.Height; y++)
        {
            for (int x = 0; x < original.Width; x++)
            {
                System.Drawing.Color pixelColor = original.GetPixel(x, y);
                int r = pixelColor.R;
                int g = pixelColor.G;
                int b = pixelColor.B;
                int average = (r + g + b) / 3;

                if (average < threshold)
                {
                    bin.SetPixel(x, y, System.Drawing.Color.FromArgb(255, 255, 255));
                    return bin;
                }
                else
                {
                    bin.SetPixel(x, y, System.Drawing.Color.FromArgb(0, 0, 0));
                    return bin;
                }

                // Set the new pixel color (R, G, and B are the same for grayscale)
            }
        }
        return bin;
    }

    public static Bitmap UpsampleBitmap(Bitmap original, int factor)
    {
        // Create a new bitmap with the desired dimensions
        Bitmap newImage = new Bitmap(original.Width * factor, original.Height * factor);

        // Match resolution (optional)
        newImage.SetResolution(original.HorizontalResolution, original.VerticalResolution);

        using (System.Drawing.Graphics gr = System.Drawing.Graphics.FromImage(newImage))
        {
            gr.SmoothingMode = SmoothingMode.HighQuality;
            gr.InterpolationMode = InterpolationMode.HighQualityBicubic;
            gr.PixelOffsetMode = PixelOffsetMode.HighQuality;

            gr.DrawImage(original, new System.Drawing.Rectangle(0, 0, original.Width * factor, original.Height * factor));
        }

        return newImage;
    }

    public float PotParser(string pot)
    {
        string fl = System.Text.RegularExpressions.Regex.Replace(pot, "[^.0-9]", "").ToString();
        if (float.TryParse(fl, System.Globalization.CultureInfo.InvariantCulture, out float num) == true)
        {
            return float.Parse(fl, CultureInfo.InvariantCulture);
        }
        return 0f;
    }
}
