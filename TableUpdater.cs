using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DeckOfCardsLibrary;

class TableUpdater
{
    public static void Update(Self bot)
    {
        TableOcrImpl Ocr = new TableOcrImpl();
        //-------
        var h = Ocr.GetHandCards();
        var t = Ocr.GetTableCards();
        List<Card> li = new List<Card>();
        for (int i = 0; i < h.Count; i++) {
            if (h[i].rank != 0)
            {
                li.Add(h[i]);
            }
        }
        for (int i = 0; i < t.Count; i++)
        {
            if (t[i].rank != 0)
            {
                li.Add(t[i]);
            }
        }

        for (int i = 0; i < li.Count; i++) {
            if (li[i].rank == 0)
            {
                li.RemoveAt(i);
            }
        }


        bot.Hand = li;
        //-------
        bot.PotSize = Ocr.GetPotValue();
        //-------
        //aggro vai ser aleatório por enquanto //TODO > aggro dependente do dinheiro
        //-------
        bot.CallValue = Ocr.GetCallValue();
        //-------
        ThinkController.Think(bot);
        //-------
    }

    public static void Act(Self bot)
    {
        TableOcrImpl Ocr = new TableOcrImpl();
        ButtonSearcher bS = new ButtonSearcher();
        var buttons = Ocr.GetAvailableButtons();
        var buttonsPrint = new StringBuilder();
        for (int i = 0; i < buttons.Count; i++)
        {
            buttonsPrint.Append(buttons[i].ToString());
        }
        Console.WriteLine(buttonsPrint.ToString());
        if(bot.decision == Self.Options.RaiseMin)
        {
            if (buttons.Contains(ButtonInfo.Available.Raise))
            {
                ClickHandler.ClickRect(bS.Button1);
            }
            if (buttons.Contains(ButtonInfo.Available.AllIn))
            {
                ClickHandler.ClickRect(bS.Button3);
            }
            if (buttons.Contains(ButtonInfo.Available.Bet))
            {
                ClickHandler.ClickRect(bS.Button1);
            }
            if (buttons.Contains(ButtonInfo.Available.Unreadable))
            {
                ClickHandler.ClickRect(bS.Button3);
            }
        }
        //----------------------------------
        if (bot.decision == Self.Options.Call)
        {
            if (buttons.Contains(ButtonInfo.Available.Call))
            {
                ClickHandler.ClickRect(bS.Button2);
            }
            if (buttons.Contains(ButtonInfo.Available.Check))
            {
                ClickHandler.ClickRect(bS.Button2);
            }
            if (buttons.Contains(ButtonInfo.Available.Unreadable))
            {
                ClickHandler.ClickRect(bS.Button3);
            }
        }
        //-----------------------------
        if (bot.decision == Self.Options.Fold)
        {
            ClickHandler.ClickRect(bS.Button3);
        }
        if (bot.decision == Self.Options.Error)
        {
            ClickHandler.ClickRect(bS.Button3);
        }
    }
}