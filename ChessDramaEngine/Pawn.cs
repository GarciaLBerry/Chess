using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessDramaEngine
{
    public class Pawn : Piece
    {
        public bool canBePassanted;
        /// <summary>
        /// Constructs a new pawn piece with the given features.
        /// </summary>
        /// <param name="grid">Position - The position on which this pawn is placed.</param>
        /// <param name="_xPos">int - The x position at which this pawn is located.</param>
        /// <param name="_yPos">int - The y position at which this pawn is located.</param>
        /// <param name="_isBlack">bool - Whether the pawn is black (An impulse of false 
        /// implies a white pawn)</param>
        /// <param name="_canBePassanted">bool - Whether the pawn can be en-passanted</param>
        public Pawn(Position grid, int _xPos, int _yPos, bool _isBlack, bool _canBePassanted)
            : base(grid, _xPos, _yPos)
        {
            isBlack = _isBlack;
            canBePassanted = _canBePassanted;
            rep = 'P';
        }
        /// <summary>
        /// Returns the Piece type of this Piece (In this case it will always return "Pawn")
        /// </summary>
        /// <returns>String - "Pawn"</returns>
        public override String getPieceType()
        {
            return "Pawn";
        }
        /// <summary>
        /// Checks whether this pawn is currently checking the opponent's King.
        /// </summary>
        /// <returns>bool - whether this pawn is checking the opposing King.</returns>
        public override bool isChecking()
        {
            int m;
            if (isBlack)
            {
                m = -1;
            }
            else
            {
                m = 1;
            }
            if (myGrid.isOppKingAt(xPos + 1, yPos + m, isBlack) ||
                myGrid.isOppKingAt(xPos - 1, yPos + m, isBlack))
            {
                return true;
            }
            return false;
        }
        public override List<Move> GetMoves()
        {
            List<Move> toReturn = new List<Move>();
            if (isBlack != myGrid.blackToPlay)
            {
                return toReturn;
            }
            int m;
            if (isBlack)
            {
                m = -1;
            }
            else
            {
                m = 1;
            }
            //Regular Move
            if (myGrid.Inside(xPos, yPos + m) && myGrid.emptyAt(xPos, yPos + m))
            {
                //Promotion Variation
                if ((yPos + m == 7 && !isBlack) || (yPos + m == 0 && isBlack))
                {
                    toReturn.Add(new PromotionMove(xPos, "Knight"));
                    toReturn.Add(new PromotionMove(xPos, "Bishop"));
                    toReturn.Add(new PromotionMove(xPos, "Rook"));
                    toReturn.Add(new PromotionMove(xPos, "Queen"));
                }
                else //Regular Variation
                {
                    toReturn.Add(new Move(xPos, yPos + m, xPos, yPos, myGrid));
                }
            }
            //Traditional Attack Moves
            if (myGrid.Inside(xPos + 1, yPos + m) && !myGrid.emptyAt(xPos + 1, yPos + m) &&
                myGrid.GetAt(xPos + 1, yPos + m).isBlack != isBlack)
            {
                toReturn.Add(new Move(xPos + 1, yPos + m, xPos, yPos, myGrid));
            }
            if (myGrid.Inside(xPos - 1, yPos + m) && !myGrid.emptyAt(xPos - 1, yPos + m) &&
                myGrid.GetAt(xPos - 1, yPos + m).isBlack != isBlack)
            {
                toReturn.Add(new Move(xPos - 1, yPos + m, xPos, yPos, myGrid));
            }
            //Double Forward Move
            if (myGrid.Inside(xPos, yPos + m + m) && myGrid.emptyAt(xPos, yPos + m + m)
                && myGrid.emptyAt(xPos, yPos + m) && ((yPos == 1 && !isBlack) || (yPos == 6 && isBlack)))
            {
                toReturn.Add(new Move(xPos, yPos + m + m, xPos, yPos, myGrid));
            }
            //En-Passant Moves
            if (myGrid.Inside(xPos + 1, yPos + m) && myGrid.emptyAt(xPos + 1, yPos + m) &&
                myGrid.GetAt(xPos + 1, yPos).getPieceType() == "Pawn" &&
                ((Pawn)myGrid.GetAt(xPos + 1, yPos)).canBePassanted &&
                myGrid.GetAt(xPos + 1, yPos).isBlack != isBlack)
            {
                toReturn.Add(new Move(xPos + 1, yPos + m, xPos, yPos, myGrid));
            }
            if (myGrid.Inside(xPos - 1, yPos + m) && myGrid.emptyAt(xPos - 1, yPos + m) &&
                myGrid.GetAt(xPos - 1, yPos).getPieceType() == "Pawn" &&
                ((Pawn)myGrid.GetAt(xPos - 1, yPos)).canBePassanted && 
                myGrid.GetAt(xPos - 1, yPos).isBlack != isBlack)
            {
                toReturn.Add(new Move(xPos - 1, yPos + m, xPos, yPos, myGrid));
            }
            return toReturn;
        }
    }
}
