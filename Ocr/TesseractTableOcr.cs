using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing.Imaging;
using Tesseract;
using DeckOfCardsLibrary;
using Au.Types;

// Simple OCR adapter using Tesseract. Assumes tessdata is available in ./tessdata
class TesseractTableOcr
{
    // Reuse a single TesseractEngine to avoid expensive repeated initialization.
    // Protect access to _engine.Process with a lock because Tesseract's managed wrapper isn't guaranteed thread-safe for concurrent Process calls.
    private static readonly Lazy<TesseractEngine> _lazyEngine = new(() => new TesseractEngine("C:\\Tesseract\\tessdata", "eng", EngineMode.Default));
    private static TesseractEngine Engine => _lazyEngine.Value;
    private static readonly object _engineLock = new();

    public TesseractTableOcr(string tessdataPath = null, string language = null)
    {
        // ensure engine is created and has desired defaults
        var eng = Engine; // force creation
        eng.DefaultPageSegMode = PageSegMode.SingleLine;
    }

    public string Recognize(Bitmap bmp)
    {
        using var ms = new MemoryStream();
        bmp.Save(ms, System.Drawing.Imaging.ImageFormat.Bmp);
        var data = ms.ToArray();
        using var pix = Pix.LoadFromMemory(data);
        lock (_engineLock)
        {
            using var page = Engine.Process(pix, PageSegMode.SingleLine);
            return page.GetText();
        }
    }

    public int RecognizeInt(Bitmap bmp)
    {
        var txt = Recognize(bmp);
        if (int.TryParse(new string(txt.Where(c => char.IsDigit(c)).ToArray()), out int v)) return v;
        return 0;
    }

    // Recognize rank string (e.g. "A", "K", "10", "2") optimized by whitelisting chars
    public string RecognizeRank(Bitmap bmp)
    {
        using var ms = new MemoryStream();
        bmp.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
        var data = ms.ToArray();
        using var pix = Pix.LoadFromMemory(data);
        lock (_engineLock)
        {
            using var page = Engine.Process(pix, PageSegMode.SingleChar);
            var txt = page.GetText();
            return txt.Trim();
        }
    }
}
