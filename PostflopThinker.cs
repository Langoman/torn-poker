using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PokerLibrary;
using DeckOfCardsLibrary;

class PostflopThinker
{
    // Calcula a equidade simplificada baseada na força da mão
    public static float EstimateEquity(Self bot)
    {
        switch (bot.handStrength)
        {
            case Self.HandStrength.VeryStrong: return 0.85f;
            case Self.HandStrength.Strong: return 0.7f;
            case Self.HandStrength.Medium: return 0.4f;
            case Self.HandStrength.Weak: return 0.15f;
            default: return 0.0f;
        }
    }

    // Calcula as pot odds em porcentagem
    public static float CalculatePotOdds(float pot, float callAmount)
    {
        if (callAmount <= 0) return 0;
        return (callAmount / (pot + callAmount));
    }

    public static Self.Options Think(Self bot)
    {
        bot.handStrength = AnalyzeHand(bot);
        float equity = EstimateEquity(bot);
        float potOdds = CalculatePotOdds(bot.PotSize, bot.CallValue);
        float aggro = bot.Aggro;

        // Decisão baseada em equidade, pot odds e agressividade
        if (equity > potOdds + 0.15f * aggro)
        {
            if (equity >= 0.7f && aggro >= 0.5f)
            {
                return Self.Options.RaiseMin;
            }
            else
            {
                return Self.Options.Call;
            }
        }
        else if (equity > potOdds * 1.2f)
        {
            return Self.Options.Call;
        }
        else
        {
            return Self.Options.Fold;
        }
    }

    public static Self.HandStrength AnalyzeHand(Self bot)
    {
        var bestHand = PokerHand.getBestHand(bot.Hand);
        List<Card> lowPair = new List<Card>();
        lowPair.Add(new Card(Card.Rank.Six, Card.Suit.Spades));
        lowPair.Add(new Card(Card.Rank.Six, Card.Suit.Hearts)); //qualquer mão melhor que 66 é média
        if (!(bool)bestHand.winsAgainst(PokerHand.getBestHand(lowPair))) //se a mão não ganhar de um par de 6, retorna mão fraca
        {
            return Self.HandStrength.Weak;
        }
        else if(bestHand.handRank < PokerHand.HandRank.TwoPair)
        {
            return Self.HandStrength.Medium;
        }
        else if(bestHand.handRank < PokerHand.HandRank.Flush)
        {
            return Self.HandStrength.Strong;
        }
        else
        {
            return Self.HandStrength.VeryStrong;
        }
    }
}
