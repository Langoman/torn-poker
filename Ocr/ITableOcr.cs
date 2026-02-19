using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Au.Types;
using DeckOfCardsLibrary;

public class CardInfo
{
    public int Rank;
    public Card.Suit Suit;
    public RECT Area;
}

public class ButtonInfo
{
    public enum Available
    {
        Fold,
        Call,
        Raise,
        Bet,
        AllIn,
        Check,
        Unreadable
    }
}

public interface ITableOcr
{
    List<Card> GetTableCards();
    List<Card> GetHandCards();
    float GetPotValue();
    float GetCallValue();
    List<ButtonInfo.Available> GetAvailableButtons();
}
