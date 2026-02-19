using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

class Player
{
    int RelativePosition { get; set; } //Posição relativa ao jogador (sentido horário, jogador é o 0)
    bool IsPlaying { get; set; }
    string Name { get; set; }
    float Money { get; set; }
    float PlayedMoney { get; set; }

    public Player(int pos, string name, float money)
    {
        this.RelativePosition=pos;
        this.IsPlaying = true;
        this.Name=name;
        this.Money=money;
        this.PlayedMoney=0;
    }
    public Player() {
        this.Name = "not playing";
        this.IsPlaying=false;
    }
}
