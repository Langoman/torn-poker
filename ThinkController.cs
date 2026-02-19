using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

class ThinkController
{
    // Adicione parâmetros para pot e callAmount conforme necessário
    public static void Think(Self player)
    {
        if (player.Hand.Count > 2) //checar  e mudar gamestate 
        {
            switch (player.Hand.Count) {
                case 5:
                    player.State = GameState.State.Flop;
                    break;
                case 6:
                    player.State = GameState.State.Turn;
                    break;
                case 7:
                    player.State = GameState.State.River;
                    break;

            }
        } else if (player.Hand.Count == 2)
        {
            player.State = GameState.State.Preflop;
        }

        if (player.State == GameState.State.Preflop)
        {
            player.decision = PreflopThinker.Think(player);
        }
        else
        {
            if (player.Hand.Count > 2)
            {
                player.decision = PostflopThinker.Think(player);
            }
            else
            {
                player.State = GameState.State.Preflop;
            }
        }
    }
}