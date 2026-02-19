using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Au.Types;
using System.Drawing;

public class Coords
{
    public RECT colorSearch {  get; set; }

    public Coords() 
    {
        //772,996,889,1003
        colorSearch = new RECT(772,996,889-772,1003-996);
    }

    public static int TakeAction(Coords c)
    {
        var bt = new ButtonSearcher();
        var r = new Rectangle(c.colorSearch.left, c.colorSearch.top, c.colorSearch.Width, c.colorSearch.Height);
        var col = LibreAutomateSuitDetector.getAverageColor(Scraper.CaptureRect(r));

        Console.WriteLine(col.R+" "+col.G + " "+col.B);
        if (col.R > 150 && col.G > 140 && col.B >80)
        {
            Console.WriteLine("clicando botao2 - amarelo");
            ClickHandler.ClickRect(bt.Button2);
            return 2;
        }
        if (col.R > 160)
        {
            Console.WriteLine("clicando botao3 - vermelho");
            ClickHandler.ClickRect(bt.Button3);
            return 3;
        }
        if (col.G > 160)
        {
            Console.WriteLine("clicando botao1 - verde");
            ClickHandler.ClickRect(bt.Button1);
            return 1;
        }
        else 
        { 
            Console.WriteLine("no condition matched!!!");
            return 0;
        }
        
    }
}
