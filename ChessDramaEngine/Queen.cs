using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessDramaEngine
{
    public class Queen : Piece
    {
        /// <summary>
        /// Creates a new Queen with the given features.
        /// </summary>
        /// <param name="grid">Position - The board on which this Queen is placed.</param>
        /// <param name="_xPos">int - The x position this Queen is located at.</param>
        /// <param name="_yPos">int - The y position this Queen is located at.</param>
        /// <param name="_isBlack">bool - Whether this Queen is black. (false implies white)
        /// </param>
        public Queen(Position grid, int _xPos, int _yPos, bool _isBlack)
            : base(grid, _xPos, _yPos)
        {
            isBlack = _isBlack;
            rep = 'Q';
        }
        /// <summary>
        /// Returns the type of piece this piece is (In this case, it will always be "Queen")
        /// </summary>
        /// <returns>String - "Queen"</returns>
        public override string getPieceType()
        {
            return "Queen";
        }
        /// <summary>
        /// Checks whether this Queen is currently checking the opponent's Queen.
        /// </summary>
        /// <returns>Bool - Whether this Queen is checking the opposing King</returns>
        public override bool isChecking()
        {
            return shootCheckLine(xPos + 1, yPos, 1, 0) ||
                 shootCheckLine(xPos + 1, yPos + 1, 1, 1) ||
                 shootCheckLine(xPos + 1, yPos - 1, 1, -1) ||
                 shootCheckLine(xPos - 1, yPos, -1, 0) ||
                 shootCheckLine(xPos - 1, yPos + 1, -1, 1) ||
                 shootCheckLine(xPos - 1, yPos - 1, -1, -1) ||
                 shootCheckLine(xPos, yPos + 1, 0, 1) ||
                 shootCheckLine(xPos, yPos - 1, -1, 1);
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
            shootMoveLine(xPos + 1, yPos + 1, 1, 1, toReturn);
            shootMoveLine(xPos + 1, yPos - 1, 1, -1, toReturn);
            shootMoveLine(xPos - 1, yPos + 1, -1, 1, toReturn);
            shootMoveLine(xPos - 1, yPos - 1, -1, -1, toReturn);
            shootMoveLine(xPos + 1, yPos, 1, 0, toReturn);
            shootMoveLine(xPos - 1, yPos, -1, 0, toReturn);
            shootMoveLine(xPos, yPos + 1, 0, 1, toReturn);
            shootMoveLine(xPos, yPos - 1, 0, -1, toReturn);
            return toReturn;
        }
    }
}
