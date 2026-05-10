using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessDramaEngine
{
    public class Piece
    {
        protected Position myGrid;
        public int xPos { get; protected set; }
        public int yPos { get; protected set; }
        public bool isBlack { get; protected set; }
        public char rep { get; protected set; }
        /// <summary>
        /// Instantiates a new empty tile Piece. i.e. A square with nothing on it.
        /// </summary>
        /// <param name="grid">Position - The Position the piece lies on.</param>
        /// <param name="_xPos">int - The xPosition of this piece.</param>
        /// <param name="_yPos">int - The yPosition of this piece.</param>
        public Piece(Position grid, int _xPos, int _yPos)
        {
            myGrid = grid;
            xPos = _xPos;
            yPos = _yPos;
            rep = ' ';
            //It's a blank piece so color shouldn't matter here
        }
        /// <summary>
        /// Changes the Position on which this piece lies.
        /// </summary>
        /// <param name="myNewGrid">Position - The new Position that this piece is on.</param>
        public void changePosition(Position myNewGrid)
        {
            myGrid = myNewGrid;
        }
        /// <summary>
        /// Returns whether the piece has an assigned grid (Mostly used in testing)
        /// </summary>
        /// <returns>bool - Whether the piece has an assigned grid</returns>
        public bool gridIsNotNull()
        {
            return myGrid != null;
        }
        /// <summary>
        /// Changes the x and y positions of this piece on the same grid
        /// </summary>
        /// <param name="_xPos">The new x position for this piece</param>
        /// <param name="_yPos">The new y position for this piece</param>
        public void setLocation(int _xPos, int _yPos)
        {
            xPos = _xPos;
            yPos = _yPos;
        }
        /// <summary>
        /// Returns the Piece type. In this case "Empty" since the default is a blank tile.
        /// </summary>
        /// <returns>String - "Empty"</returns>
        public virtual String getPieceType()
        {
            return "Empty";
        }
        /// <summary>
        /// Returns whether or not this Piece is Checking the opponent's king. Since this is
        /// a blank tile, the default is false.
        /// </summary>
        /// <returns>bool - False</returns>
        public virtual bool isChecking()
        {
            return false;
        }
        /// <summary>
        /// Returns the Moves that the piece can possibly make. The default is an empty list.
        /// </summary>
        /// <returns>List<Move> - []</returns>
        public virtual List<Move> GetMoves()
        {
            return new List<Move>();
        }
        /// <summary>
        /// Finds which moves are viable moving along a given axis with given increments
        /// </summary>
        /// <param name="x">The x position the function is currently looking at</param>
        /// <param name="y">The y position the function is currently looking at</param>
        /// <param name="_xStep">The x position that the path gets incremented by on every check</param>
        /// <param name="_yStep">The y position that the path gets incremented by on every check</param>
        /// <param name="toReturn">List<Move> - The Moves that the function has found so far</param>
        /// <returns>List<Move> - All the Moves that can be played between the start position and the end 
        /// of the line on the given axis</returns>
        protected List<Move> shootMoveLine(int x, int y, int _xStep, int _yStep, List<Move> toReturn)
        {
            if (!myGrid.Inside(x, y))
            {
                return toReturn;
            }
            if (!myGrid.emptyAt(x, y))
            {
                if (myGrid.emptyOrOpposingPiece(x, y, isBlack))
                {
                    toReturn.Add(new Move(x, y, xPos, yPos, myGrid));
                }
                return toReturn;
            }
            toReturn.Add(new Move(x, y, xPos, yPos, myGrid));
            toReturn = shootMoveLine(x + _xStep, y + _yStep, _xStep, _yStep, toReturn);
            return toReturn;
        }
    }
}
