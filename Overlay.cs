using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DeckOfCardsLibrary;
using GameOverlay.Drawing;
using GameOverlay.Windows;

class Overlay : IDisposable
{
    public readonly GraphicsWindow _window; //cria uma janela do DWM, magia obscura não sei como funciona

    private readonly Dictionary<string, SolidBrush> _brushes;//cria a estrutura pros pares chave-valor de string e SolidBrush, ex: "rosa":Object_29=pink
    private readonly Dictionary<string, Font> _fonts;
    private readonly Dictionary<string, Image> _images;
    public string strOverlay {  get; set; }
    private Geometry _gridGeometry;//inutilizado
    private Rectangle _gridBounds;  //inutilizado

    private Random _random; //inutilizado

    public Overlay() //overlay por incrível que pareça é um OBJETO. não tem um método estático nessa classe
    {
        _brushes = new Dictionary<string, SolidBrush>();
        _fonts = new Dictionary<string, Font>();
        _images = new Dictionary<string, Image>();
        strOverlay = "";

        var gfx = new Graphics()//invoca o construtor do objeto graphics
        {
            MeasureFPS = true,
            PerPrimitiveAntiAliasing = true,
            TextAntiAliasing = true
        };

        _window = new GraphicsWindow(0, 0, 1920, 1080, gfx) //invoca a janela, que usa o objeto graphics
        {
            FPS = 60,
            IsTopmost = true,
            IsVisible = true
        };

        _window.DestroyGraphics += _window_DestroyGraphics;//autoexplicativo
        _window.DrawGraphics += _window_DrawGraphics;//autoexplicativo
        _window.SetupGraphics += _window_SetupGraphics;//explicativo?
    }
    private void _window_SetupGraphics(object sender, SetupGraphicsEventArgs e)//finge que entendeu
    {
        var gfx = e.Graphics;

        if (e.RecreateResources)
        {
            foreach (var pair in _brushes) pair.Value.Dispose();//descarta objetos inutilizados (tela azul.......)
            foreach (var pair in _images) pair.Value.Dispose();
        }

        _brushes["black"] = gfx.CreateSolidBrush(0, 0, 0);//cria chaves-valor pro dicionário
        _brushes["white"] = gfx.CreateSolidBrush(255, 255, 255);
        _brushes["red"] = gfx.CreateSolidBrush(255, 0, 0);
        _brushes["green"] = gfx.CreateSolidBrush(0, 255, 0);
        _brushes["blue"] = gfx.CreateSolidBrush(0, 0, 255);
        _brushes["background"] = gfx.CreateSolidBrush(0x33, 0x36, 0x3F);
        _brushes["grid"] = gfx.CreateSolidBrush(255, 255, 255, 0.2f);
        _brushes["random"] = gfx.CreateSolidBrush(0, 0, 0);

        _fonts["arial"] = gfx.CreateFont("Arial", 12);//msm coisa mas pra fontes
        _fonts["consolas"] = gfx.CreateFont("Consolas", 14);

    }
    private void _window_DestroyGraphics(object sender, DestroyGraphicsEventArgs e)
    {
        foreach (var pair in _brushes) pair.Value.Dispose();
        foreach (var pair in _fonts) pair.Value.Dispose();
        foreach (var pair in _images) pair.Value.Dispose();
    }

    private void _window_DrawGraphics(object sender, DrawGraphicsEventArgs e)
    {
        var gfx = e.Graphics;
        var padding = 8;
        var infoText = new StringBuilder()
            .Append("FPS: ").Append(gfx.FPS.ToString().PadRight(padding))
            .Append("")
            .ToString();

        gfx.ClearScene();
        gfx.DrawTextWithBackground(_fonts["consolas"], _brushes["green"], _brushes["black"], 58, 20, infoText);

        int[] potCoords = { 406, 530, 541, 565 };
        gfx.DrawRectangle(_brushes["red"], potCoords[0], potCoords[1], potCoords[2], potCoords[3], 1f);
        for (int i = 0; i < 7; i++) {//cria o display, invocando um TableCardSearcher e um ButtonSearcher e usando os parâmetros que se pega através do switch que fiz
            var c = new TableCardSearcher(i);
            var b = new ButtonSearcher();
            var rCa = new Rectangle(c.cardArea.left, c.cardArea.top, c.cardArea.right, c.cardArea.bottom);
            gfx.DrawRectangle(_brushes["red"], rCa, 1f);
            var rCs = new Rectangle(c.suitArea.left, c.suitArea.top, c.suitArea.right, c.suitArea.bottom);
            gfx.DrawRectangle(_brushes["red"], rCs, 1f);
            var rCr = new Rectangle(c.rankArea.left, c.rankArea.top, c.rankArea.right, c.rankArea.bottom);
            gfx.DrawRectangle(_brushes["red"], rCr, 1f);

            var b1 = new Rectangle(b.Button1.left, b.Button1.top, b.Button1.right, b.Button1.bottom);
            gfx.DrawRectangle(_brushes["green"], b1, 1f);
            var b2 = new Rectangle(b.Button2.left, b.Button2.top, b.Button2.right, b.Button2.bottom);
            gfx.DrawRectangle(_brushes["green"], b2, 1f);
            var b3 = new Rectangle(b.Button3.left, b.Button3.top, b.Button3.right, b.Button3.bottom);
            gfx.DrawRectangle(_brushes["green"], b3, 1f);
            var ba = new Rectangle(b.ButtonAreas.left, b.ButtonAreas.top, b.ButtonAreas.right, b.ButtonAreas.bottom);
            gfx.DrawRectangle(_brushes["green"], ba, 1f);
            var ca = new Rectangle(b.CashArea.left, b.CashArea.top, b.CashArea.right, b.CashArea.bottom);
            gfx.DrawRectangle(_brushes["green"], ca, 1f);
            var yta = new Rectangle(b.YourTurnArea.left, b.YourTurnArea.top, b.YourTurnArea.right, b.YourTurnArea.bottom);
            gfx.DrawRectangle(_brushes["green"], yta, 1f);
        }//todos os dados 
        gfx.DrawTextWithBackground(_fonts["consolas"], 14, _brushes["white"], _brushes["black"], 244, 611, "Table Area:");
        gfx.DrawTextWithBackground(_fonts["consolas"], 14, _brushes["white"], _brushes["black"], 26, 980, "Button Area:");
    }
    public void Run()
    {
        _window.Create();
        _window.Join();
    }






    #region IDisposable implementation
    private bool disposedValue;
    protected virtual void Dispose(bool disposing)
    {
        if (!disposedValue)
        {
            _window.Dispose();

            disposedValue = true;
        }
    }
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
    #endregion

}
