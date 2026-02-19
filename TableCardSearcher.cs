using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Au.Types;
using System.Drawing;

class TableCardSearcher
{
    public RECT cardArea { get; set; }
    public RECT suitArea { get; set; }
    public RECT rankArea { get; set; }

    public TableCardSearcher(int c)//todo
    {
        int[] fCC = { 335, 574, 383, 640 };//first coords card
        int[] fCS = { 346, 587, 355, 596 };//first coords suit
        int[] fCR = { 346, 608, 381, 640 };//first coords rank
        int factor = 56;//perfeito :D
        int[] hCC = { 442, 811, 508, 908 };//hand card coords
        int[] hCS = { 446, 840, 463, 849 };//hand card suit
        int[] hCR = { 444, 811, 475, 835 };//hand card rank
        int factorHand = 73;//testar

        switch (c) {
            case 0:
                cardArea = RECT.FromLTRB(fCC[0], fCC[1], fCC[2], fCC[3]);
                suitArea = RECT.FromLTRB(fCS[0], fCS[1], fCS[2], fCS[3]);
                rankArea = RECT.FromLTRB(fCR[0], fCR[1], fCR[2], fCR[3]);
                break;
            case 1:
                cardArea = RECT.FromLTRB(fCC[0] + factor * 1, fCC[1], fCC[2] + factor * 1, fCC[3]);
                suitArea = RECT.FromLTRB(fCS[0] + factor * 1, fCS[1], fCS[2] + factor * 1, fCS[3]);
                rankArea = RECT.FromLTRB(fCR[0] + factor * 1, fCR[1], fCR[2] + factor * 1, fCR[3]);
                break;
            case 2:
                cardArea = RECT.FromLTRB(fCC[0] + factor * 2, fCC[1], fCC[2] + factor * 2, fCC[3]);
                suitArea = RECT.FromLTRB(fCS[0] + factor * 2, fCS[1], fCS[2] + factor * 2, fCS[3]);
                rankArea = RECT.FromLTRB(fCR[0] + factor * 2, fCR[1], fCR[2] + factor * 2, fCR[3]);
                break;
            case 3:
                cardArea = RECT.FromLTRB(fCC[0] + factor * 3, fCC[1], fCC[2] + factor * 3, fCC[3]);
                suitArea = RECT.FromLTRB(fCS[0] + factor * 3, fCS[1], fCS[2] + factor * 3, fCS[3]);
                rankArea = RECT.FromLTRB(fCR[0] + factor * 3, fCR[1], fCR[2] + factor * 3, fCR[3]);
                break;
            case 4:
                cardArea = RECT.FromLTRB(fCC[0] + factor * 4, fCC[1], fCC[2] + factor * 4, fCC[3]);
                suitArea = RECT.FromLTRB(fCS[0] + factor * 4, fCS[1], fCS[2] + factor * 4, fCS[3]);
                rankArea = RECT.FromLTRB(fCR[0] + factor * 4, fCR[1], fCR[2] + factor * 4, fCR[3]);
                break;
            case 5://cartas da mão
                cardArea = RECT.FromLTRB(hCC[0], hCC[1], hCC[2], hCC[3]);
                suitArea = RECT.FromLTRB(hCS[0], hCS[1], hCS[2], hCS[3]);
                rankArea = RECT.FromLTRB(hCR[0], hCR[1], hCR[2], hCR[3]);
                break;
            case 6:
                cardArea = RECT.FromLTRB(hCC[0] + factorHand, hCC[1], hCC[2] + factorHand, hCC[3]);
                suitArea = RECT.FromLTRB(hCS[0] + factorHand, hCS[1], hCS[2] + factorHand, hCS[3]);
                rankArea = RECT.FromLTRB(hCR[0] + factorHand, hCR[1], hCR[2] + factorHand, hCR[3]);
                break;
            default:
                cardArea = RECT.FromLTRB(0,0,0,0);
                suitArea = RECT.FromLTRB(0,0,0,0);
                rankArea = RECT.FromLTRB(0,0,0,0);
                break;
        }
    }

    // retorna um bitmap capturado com a função Scraper, do tamanho e conteudo das áreas acima
    public Bitmap CaptureCardBitmap()
    {
        var r = new Rectangle(cardArea.left, cardArea.top, cardArea.right - cardArea.left, cardArea.bottom - cardArea.top);
        return Scraper.CaptureRect(r);
    }

    public Bitmap CaptureSuitBitmap()
    {
        var r = new Rectangle(suitArea.left, suitArea.top, suitArea.right - suitArea.left, suitArea.bottom - suitArea.top);
        return Scraper.CaptureRect(r);
    }

    public Bitmap CaptureRankBitmap()
    {
        var r = new Rectangle(rankArea.left, rankArea.top, rankArea.right - rankArea.left, rankArea.bottom - rankArea.top);
        return Scraper.CaptureRect(r);
    }
}
