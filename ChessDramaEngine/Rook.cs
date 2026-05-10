using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessDramaEngine
{
    public class Rook : Piece
    {
        /// <summary>
        /// Creates a new Rook with the given features.
        /// </summary>
        /// <param name="grid">Position - The board on which this Rook is placed.</param>
        /// <param name="_xPos">int - The x position this Rook is located at.</param>
        /// <param name="_yPos">int - The y position this Rook is located at.</param>
        /// <param name="_isBlack">bool - Whether this Rook is black. (false implies white)
        /// </param>
        public Rook(Position grid, int _xPos, int _yPos, bool _isBlack)
            : base(grid, _xPos, _yPos)
        {
            isBlack = _isBlack;
            rep = 'R';
        }
        /// <summary>
        /// Returns the type of piece this piece is (In this case, it will always be "Rook")
        /// </summary>
        /// <returns>String - "Rook"</returns>
        public override string getPieceType()
        {
            return "Rook";
        }
        /// <summary>
        /// Checks whether this Rook is currently checking the opponent's King.
        /// </summary>
        /// <returns>Bool - Whether this Rook is checking the opposing King</returns>
        public override bool isChecking()
        {
            return shootCheckLine(xPos + 1, yPos, 1, 0) ||
                shootCheckLine(xPos - 1, yPos, -1, 0) ||
                shootCheckLine(xPos, yPos - 1, 0, -1) ||
                shootCheckLine(xPos, yPos + 1, 0, 1);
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
            shootMoveLine(xPos + 1, yPos, 1, 0, toReturn);
            shootMoveLine(xPos - 1, yPos, -1, 0, toReturn);
            shootMoveLine(xPos, yPos + 1, 0, 1, toReturn);
            shootMoveLine(xPos, yPos - 1, 0, -1, toReturn);
            return toReturn;
        }
    }
}
