using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessDramaEngine
{
    public class Knight : Piece
    {
        /// <summary>
        /// Creates a new Knight with the given features.
        /// </summary>
        /// <param name="grid">Position - The board on which this Knight is placed</param>
        /// <param name="_xPos">int - The x position this Knight is located at</param>
        /// <param name="_yPos">int - The y position this Knight is located at</param>
        /// <param name="_isBlack">bool - Whether this Knight is black (false implies white)
        /// </param>
        public Knight(Position grid, int _xPos, int _yPos, bool _isBlack)
            : base(grid, _xPos, _yPos)
        {
            isBlack = _isBlack;
            rep = 'N';
        }
        /// <summary>
        /// Returns the type of piece this is (In this case, it will always return "Knight")
        /// </summary>
        /// <returns>String - "Knight"</returns>
        public override string getPieceType()
        {
            return "Knight";
        }
        /// <summary>
        /// Checks whether this Knight is currently checking the opponent's King.
        /// </summary>
        /// <returns>bool - Whether this Knight is checking the opposing King</returns>
        public override bool isChecking()
        {
            if (myGrid.isOppKingAt(xPos + 2, yPos + 1, isBlack) ||
                myGrid.isOppKingAt(xPos + 2, yPos - 1, isBlack) ||
                myGrid.isOppKingAt(xPos - 2, yPos + 1, isBlack) ||
                myGrid.isOppKingAt(xPos - 2, yPos - 1, isBlack) ||
                myGrid.isOppKingAt(xPos + 1, yPos + 2, isBlack) ||
                myGrid.isOppKingAt(xPos + 1, yPos - 2, isBlack) ||
                myGrid.isOppKingAt(xPos - 1, yPos + 2, isBlack) ||
                myGrid.isOppKingAt(xPos - 1, yPos - 2, isBlack))
            {
                return true;
            }
            return false;
        }
        public override List<Move> GetMoves()
        {
            List<Move> toReturn = new List<Move>();
            if (myGrid.emptyOrOpposingPiece(xPos + 2, yPos + 1, isBlack))
            {
                toReturn.Add(new Move(xPos + 2, yPos + 1, xPos, yPos, myGrid));
            }
            if (myGrid.emptyOrOpposingPiece(xPos + 2, yPos - 1, isBlack))
            {
                toReturn.Add(new Move(xPos + 2, yPos - 1, xPos, yPos, myGrid));
            }
            if (myGrid.emptyOrOpposingPiece(xPos - 2, yPos + 1, isBlack))
            {
                toReturn.Add(new Move(xPos - 2, yPos + 1, xPos, yPos, myGrid));
            }
            if (myGrid.emptyOrOpposingPiece(xPos - 2, yPos - 1, isBlack))
            {
                toReturn.Add(new Move(xPos - 2, yPos - 1, xPos, yPos, myGrid));
            }
            if (myGrid.emptyOrOpposingPiece(xPos + 1, yPos + 2, isBlack))
            {
                toReturn.Add(new Move(xPos + 1, yPos + 2, xPos, yPos, myGrid));
            }
            if (myGrid.emptyOrOpposingPiece(xPos + 1, yPos - 2, isBlack))
            {
                toReturn.Add(new Move(xPos + 1, yPos - 2, xPos, yPos, myGrid));
            }
            if (myGrid.emptyOrOpposingPiece(xPos - 1, yPos + 2, isBlack))
            {
                toReturn.Add(new Move(xPos - 1, yPos + 2, xPos, yPos, myGrid));
            }
            if (myGrid.emptyOrOpposingPiece(xPos - 1, yPos - 2, isBlack))
            {
                toReturn.Add(new Move(xPos - 1, yPos - 2, xPos, yPos, myGrid));
            }
            return toReturn;
        }
    }
}
