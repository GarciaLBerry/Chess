using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessDramaEngine
{
    public class CastleMove : Move
    {
        public bool queenside { get; private set; }
        /// <summary>
        /// Creates a new castle move with all the info nessecary to execute the move
        /// </summary>
        /// <param name="_blackCastle">bool - Whether it's the black king that's castling 
        /// (false implies white)</param>
        /// <param name="_queenside">bool - Whether the King is caslting queenside
        /// (false implies kingside)</param>
        public CastleMove(bool _queenside, Position _pos)
        {
            pos = _pos;
            isCastle = true;
            isPromotion = false;
            queenside = _queenside;
        }
        public CastleMove()
        {

        }
        public CastleMove(String Notation, Position _pos)
        {
            pos = _pos;
            blacksMove = pos.blackToPlay;
            if (Notation == "O-O")
            {
                queenside = false;
            }
            else if (Notation == "O-O-O")
            {
                queenside = true;
            }
            else
            {
                throw new ArgumentException("");
            }
        }
    }
}
