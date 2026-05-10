using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessDramaEngine
{
    public class King : Piece
    {
        /// <summary>
        /// Creates a new King with the given features.
        /// </summary>
        /// <param name="grid">Position - The board on which this King is placed.</param>
        /// <param name="_xPos">int - The x position this King is located at.</param>
        /// <param name="_yPos">int - The y position this King is located at.</param>
        /// <param name="_isBlack">bool - Whether this King is black. (false implies white)
        /// </param>
        public King(Position grid, int _xPos, int _yPos, bool _isBlack)
            : base(grid, _xPos, _yPos)
        {
            isBlack = _isBlack;
            rep = 'K';
        }
        /// <summary>
        /// Returns the type of piece this piece is (In this case, it will always be "King")
        /// </summary>
        /// <returns>String - "King"</returns>
        public override string getPieceType()
        {
            return "King";
        }
        /// <summary>
        /// Checks whether this King is currently checking the opponent's King. 
        /// (In this case, it will always be false because that is impossible.)
        /// </summary>
        /// <returns>Bool - Whether this King is checking the opposing King</returns>
        public override bool isChecking() //This method only tests for illegal hypotheticals, since a king can never check another in a real position
        {
            return myGrid.isOppKingAt(xPos + 1, yPos - 1, isBlack) || myGrid.isOppKingAt(xPos + 1, yPos, isBlack) || myGrid.isOppKingAt(xPos + 1, yPos + 1, isBlack) ||
                myGrid.isOppKingAt(xPos, yPos - 1, isBlack) || myGrid.isOppKingAt(xPos, yPos + 1, isBlack) || myGrid.isOppKingAt(xPos - 1, yPos + 1, isBlack) ||
                myGrid.isOppKingAt(xPos - 1, yPos - 1, isBlack) || myGrid.isOppKingAt(xPos - 1, yPos, isBlack);
        }
        public override List<Move> GetMoves()
        {
            List<Move> toReturn = new List<Move>();
            if (myGrid.emptyOrOpposingPiece(xPos + 1, yPos - 1, isBlack))
            {
                Move toMove = new Move(xPos + 1, yPos - 1, xPos, yPos, myGrid);
                try
                {
                    myGrid.makeMove(toMove);
                    if (!myGrid.isKingInDanger(isBlack))
                    {
                        toReturn.Add(toMove);
                    }
                    myGrid.UndoMove(toMove);

                }
                catch (ArgumentException)
                {
                }

            }
            if (myGrid.emptyOrOpposingPiece(xPos + 1, yPos, isBlack))
            {
                Move toMove = new Move(xPos + 1, yPos, xPos, yPos, myGrid);
                try
                {
                    myGrid.makeMove(toMove);
                    if (!myGrid.isKingInDanger(isBlack))
                    {
                        toReturn.Add(toMove);
                    }
                    myGrid.UndoMove(toMove);
                }
                catch (ArgumentException)
                {
                }
            }
            if (myGrid.emptyOrOpposingPiece(xPos + 1, yPos + 1, isBlack))
            {
                Move toMove = new Move(xPos + 1, yPos + 1, xPos, yPos, myGrid);
                try
                {
                    myGrid.makeMove(toMove);
                    if (!myGrid.isKingInDanger(isBlack))
                    {
                        toReturn.Add(toMove);
                    }
                    myGrid.UndoMove(toMove);
                }
                catch (ArgumentException)
                {
                }
            }
            if (myGrid.emptyOrOpposingPiece(xPos, yPos - 1, isBlack))
            {
                Move toMove = new Move(xPos, yPos - 1, xPos, yPos, myGrid);
                try
                {
                    myGrid.makeMove(toMove);
                    if (!myGrid.isKingInDanger(isBlack))
                    {
                        toReturn.Add(toMove);
                    }
                    myGrid.UndoMove(toMove);
                }
                catch (ArgumentException)
                {
                }
            }
            if (myGrid.emptyOrOpposingPiece(xPos, yPos + 1, isBlack))
            {
                Move toMove = new Move(xPos, yPos + 1, xPos, yPos, myGrid);
                try
                {
                    myGrid.makeMove(toMove);
                    if (!myGrid.isKingInDanger(isBlack))
                    {
                        toReturn.Add(toMove);
                    }
                    myGrid.UndoMove(toMove);
                }
                catch (ArgumentException)
                {
                }
            }
            if (myGrid.emptyOrOpposingPiece(xPos - 1, yPos - 1, isBlack))
            {
                Move toMove = new Move(xPos - 1, yPos - 1, xPos, yPos, myGrid);
                try
                {
                    myGrid.makeMove(toMove);
                    if (!myGrid.isKingInDanger(isBlack))
                    {
                        toReturn.Add(toMove);
                    }
                    myGrid.UndoMove(toMove);
                }
                catch (ArgumentException)
                {
                }
            }
            if (myGrid.emptyOrOpposingPiece(xPos - 1, yPos + 1, isBlack))
            {
                Move toMove = new Move(xPos - 1, yPos + 1, xPos, yPos, myGrid);
                try
                {
                    myGrid.makeMove(toMove);
                    if (!myGrid.isKingInDanger(isBlack))
                    {
                        toReturn.Add(toMove);
                    }
                    myGrid.UndoMove(toMove);
                }
                catch (ArgumentException)
                {
                }
            }
            if (myGrid.emptyOrOpposingPiece(xPos - 1, yPos, isBlack))
            {
                Move toMove = new Move(xPos - 1, yPos, xPos, yPos, myGrid);
                try
                {
                    myGrid.makeMove(toMove);
                    if (!myGrid.isKingInDanger(isBlack))
                    {
                        toReturn.Add(toMove);
                    }
                    myGrid.UndoMove(toMove);
                }
                catch (ArgumentException)
                {
                }
            }
            return toReturn;
        }
    }
}
