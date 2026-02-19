using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DeckOfCardsLibrary;

class PreflopThinker
{
    public static Self.Options Think(Self bot)
    {
        if (bot.Hand.Count > 2)
        {
            Console.WriteLine("ERROR: Hand size over 2 in preflop");
            return Self.Options.Error;
        }

        if(bot.Hand.Count == 0 || bot.Hand.Count == 1) { return Self.Options.Fold; }
        //algoritmo de maos iniciais steve selvebrede
        int c1 = ((int)bot.Hand[0].rank);
        int c2 = ((int)bot.Hand[1].rank);
        int score = 0;

        //dobrar o valor da carta mais alta e somar os dois valores das cartas
        if (c1 > c2) { score = c1 * 2 + c2; } else if (c1 < c2) { score = c1 + c2 * 2; } else if (c1 == c2) { score = c1 * 2 + c2; }

        //se o naipe for igual adicionar 8
        if (bot.Hand[0].suit == bot.Hand[1].suit) { score = score + 8; }

        //adicionar 5 pontos se um straight for possível entre as duas cartas da mão
        if (c1 != c2)
        {
            if (c1 > c2) { if (c1 - c2 < 5) { score = score + 5; } }
            if (c1 < c2) { if (c2 - c1 < 5) { score = score + 5; } }
        }
        //se as cartas forem iguais adicionar 23 pontos
        if (c1 == c2) { score = score + 23; }

        //broadway bonus (+8 se for AK, AQ ou KQ)
        if(c1+c2>=25) { score = score + 8; }

        //dependendo da posição aumentar a quantidade de pontos minima pra raise
        if (score > 36 + 2*(1 - bot.Aggro)) 
        {
            bot.handStrength = Self.HandStrength.Medium;
            return Self.Options.RaiseMin;
        }
        else
        {
            bot.handStrength = Self.HandStrength.Weak;
            return Self.Options.Fold;
        }

    }
}
