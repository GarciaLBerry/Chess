using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessDramaEngine
{
    public class PromotionMove : Move
    {
        public String futurePiece { get; private set; }
        public PromotionMove(int _xPos, String _futurePiece)
        {
            xPos = _xPos;
            yPos = 7;
            pastY = 6;
            piece = _futurePiece;
        }
        public PromotionMove(String Notation, Position _pos)
        {
            String referenceColumns = "abcdefgh";
            pos = _pos;
            blacksMove = pos.blackToPlay;
            if (Notation.IndexOf("x") == -1)
            {
                xPos = referenceColumns.IndexOf(Notation[0]);
                pastX = referenceColumns.IndexOf(Notation[0]);
            }
            else
            {
                pastX = referenceColumns.IndexOf(Notation[0]);
                String[] parts = Notation.Split("x");
                Notation = parts[1];
                xPos = referenceColumns.IndexOf(Notation[0]);
            }
            Console.WriteLine(Notation);
            switch (Notation[3])
            {
                case 'N':
                    futurePiece = "Knight";
                    break;
                case 'B':
                    futurePiece = "Bishop";
                    break;
                case 'R':
                    futurePiece = "Rook";
                    break;
                case 'Q':
                    futurePiece = "Queen";
                    break;
            }
            yPos = 7;
            pastY = 6;
        }
    }
}
