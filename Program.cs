using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using System.Windows.Controls;
using System.Windows.Forms;
using Au.Types;
using DeckOfCardsLibrary;
using PokerLibrary;

class Program
{

    public static void Main(string[] args)
    {
        while (true)
        {
            var c = new Coords();

            printColor(c);
            if (TableOcrImpl.IsYourTurn())
            {
                Thread.Sleep(2000);
                Coords.TakeAction(c);
                Thread.Sleep(3000);
            }


        }
    }

    public static int printColor(Coords c)
    {
        Thread.Sleep(1000);
        var bt = new ButtonSearcher();
        var r = new Rectangle(c.colorSearch.left, c.colorSearch.top, c.colorSearch.Width, c.colorSearch.Height);
        var col = LibreAutomateSuitDetector.getAverageColor(Scraper.CaptureRect(r));
        Console.WriteLine(col.R + " " + col.G + " " + col.B);
        if (col.R > 150 && col.G > 140 && col.B > 80)
        {
            Console.WriteLine("botao2 - amarelo");
            return 2;
        }
        if (col.R > 160)
        {
            Console.WriteLine("botao3 - vermelho");
            return 3;
        }
        if (col.G > 160)
        {
            Console.WriteLine("botao1 - verde");
            return 1;
        }
        return 0;
        
    }
        /*
        GameOverlay.TimerService.EnableHighPrecisionTimers();
        var overlay = new Overlay();
        Self bot = new Self();
        string displayStr = "";
        Random r = new Random();
        
        Task updating = Task.Run(() =>
        {
            Thread.Sleep(100);
            bot.Aggro = float.Round((float)r.NextDouble(), 3);
            TableUpdater.Update(bot);
        });
        Task getStrings = Task.Run(() =>
        {
            while (true) 
            {
                Thread.Sleep(200);
                displayStr = GetBotStrings(bot);
                //overlay.strOverlay = displayStr;
            }
        });
        
        Task rendering = Task.Run(() =>
        {
            overlay.Run();
        });


        while (true) {
            bot.Aggro = float.Round((float)r.NextDouble(), 3);
            TableUpdater.Update(bot);
            Console.WriteLine(displayStr);
            if (TableOcrImpl.IsYourTurn())
            {
                /*bot.Aggro = (float)r.NextDouble();
                TableUpdater.Update(bot);
        TableUpdater.Act(bot);
                Thread.Sleep(500);
            }
        }

        
    }

    public static string testScrape()
    {
        //CARTAS //método temporário
        TableOcrImpl detector = new TableOcrImpl();
        List<Card> hCards = new List<Card>();
        List<Card> cards = new List<Card>();
        cards = detector.GetTableCards();
        hCards = detector.GetHandCards();
        //-----------
        var cardsText = new StringBuilder();
        cardsText.Append(" Cards: ");
        for (int i = 0; i < hCards.Count; i++)
        {
            cardsText.Append(hCards[i].getDisplayString(true) + " ");
        }
        for (int i = 0; i < cards.Count; i++)
        {
            cardsText.Append(cards[i].getDisplayString(true) + " ");
        }
        //------------
        cardsText.Append("  Pot: ");
        float potValue = detector.GetPotValue();
        cardsText.Append(potValue);
        return cardsText.ToString();
    }

    public static string GetBotStrings(Self bot)
    {
        string str = "";
        TableOcrImpl Ocr = new TableOcrImpl();
        var gameText = new StringBuilder();
        //bool yourTurn = true;
        List<ButtonInfo.Available> buttons = new List<ButtonInfo.Available>();
        string buttonsFinallyPrint ="";
        Task ocr = Task.Run(() =>
        {
            while (true)
            {
                //yourTurn = TableOcrImpl.IsYourTurn();
                buttons = Ocr.GetAvailableButtons();
                var buttonsPrint = new StringBuilder();
                for (int i = 0; i < buttons.Count; i++)
                {
                    buttonsPrint.Append(buttons[i].ToString());
                }
                buttonsFinallyPrint = buttonsPrint.ToString();
            }
        });

        gameText.Append("Cards: ");
        for (int i = 0; i < bot.Hand.Count; i++)
        {
            gameText.Append(bot.Hand[i].getDisplayString(true) + " ");
        }
        gameText.Append("   Pot: ");
        gameText.Append(bot.PotSize);
        gameText.Append("   Money:");
        gameText.Append(bot.Money);
        gameText.Append("   Decision: ");
        gameText.Append(bot.decision);
        gameText.Append("   Aggression: ");
        gameText.Append(bot.Aggro);
        gameText.Append("   YourTurn?: ");
        //gameText.Append(yourTurn);
        gameText.Append("   \nButtons: ");
        gameText.Append(buttonsFinallyPrint);
        gameText.Append("   CallValue: ");
        gameText.Append(bot.CallValue);
        str = gameText.ToString();
        return str;
    }*/
}