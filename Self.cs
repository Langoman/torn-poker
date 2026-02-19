using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DeckOfCardsLibrary;

class Self
{
    public float Money { get; set; }
    public int AbsolutePosition { get; set; } //menor = pior
    public List<Card> Hand {  get; set; }
    public Options decision { get; set; }
    public GameState.State State { get; set; }
    public float Aggro { get; set; } //0-1
    public HandStrength handStrength { get; set; }
    public float PotSize {  get; set; }
    public float CallValue { get; set; }
    public enum Options
    {
        Call,
        Check,
        Bet,
        RaiseMin,
        RaisePot,
        RaiseMax,
        Fold,
        AllIn,
        Error
    }

    public enum HandStrength
    {
        VeryStrong,
        Strong,
        Medium,
        Weak
    }

    public Self()
    {
        Money = 0f;
        Hand = new List<Card>(); 
        Aggro = 0.5f;
        State = GameState.State.Preflop;
        Options decision;
        HandStrength handStrength;
        float PotSize;
        float CallValue;
    }
}
