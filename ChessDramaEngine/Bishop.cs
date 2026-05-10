using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessDramaEngine
{
    public class Bishop : Piece
    {
        /// <summary>
        /// Creates a new Bishop with the given features.
        /// </summary>
        /// <param name="grid">Position - The board on which this Bishop is placed.</param>
        /// <param name="_xPos">int - The x position this Bishop is located at.</param>
        /// <param name="_yPos">int - The y position this Bishop is located at.</param>
        /// <param name="_isBlack">bool - Whether this Bishop is black. (false implies white)
        /// </param>
        public Bishop(Position grid, int _xPos, int _yPos, bool _isBlack)
            : base(grid, _xPos, _yPos)
        {
            isBlack = _isBlack;
            rep = 'B';
        }
        /// <summary>
        /// Returns the type of piece this piece is (In this case, it will always return "Bishop")
        /// </summary>
        /// <returns>String - "Bishop"</returns>
        public override string getPieceType()
        {
            return "Bishop";
        }
        /// <summary>
        /// Checks whether this Bishop is currently checking the opponent's King.
        /// </summary>
        /// <returns>Bool - Whether this Bishop is checking the opposing King</returns>
        public override bool isChecking()
        {
            return shootCheckLine(xPos + 1, yPos + 1, 1, 1) ||
                shootCheckLine(xPos - 1, yPos - 1, -1, -1) ||
                shootCheckLine(xPos + 1, yPos - 1, 1, -1) ||
                shootCheckLine(xPos - 1, yPos + 1, -1, 1);
        }
        /// <summary>
        /// (Helper Method) Recursively checks each tile in a given direction until it hits an 
        /// invalid target or the opposing King.
        /// </summary>
        private bool shootCheckLine(int x, int y, int _xStep, int _yStep)
        {
            if (!myGrid.Inside(x, y))
            {
                return false;
            }
            Piece lookingAt = myGrid.GetAt(x, y);
            if (lookingAt.getPieceType() == "Empty")
            {
                return shootCheckLine(x + _xStep, y + _yStep, _xStep, _yStep);
            }
            else if (myGrid.isOppKingAt(x, y, isBlack))
            {
                return true;
            }
            return false;
        }
        public override List<Move> GetMoves()
        {
            List<Move> toReturn = new List<Move>();
            toReturn = shootMoveLine(xPos + 1, yPos + 1, 1, 1, toReturn);
            toReturn = shootMoveLine(xPos + 1, yPos - 1, 1, -1, toReturn);
            toReturn = shootMoveLine(xPos - 1, yPos + 1, -1, 1, toReturn);
            toReturn = shootMoveLine(xPos - 1, yPos - 1, -1, -1, toReturn);
            return toReturn;
        }

    }
}
