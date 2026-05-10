using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessDramaEngine
{
    public class Position
    {
        public const int BOARDWIDTH = 8;
        public const int BOARDHEIGHT = 8;
        private Piece[,] grid;
        public bool blackToPlay;
        public bool closed { get; private set; }
        /// <summary>
        /// Constructs a new Position with the default chess board setup.
        /// </summary>
        public Position()
        {
            grid = new Piece[BOARDWIDTH, BOARDHEIGHT];
            grid[0, 0] = new Rook(this, 0, 0, false);
            grid[1, 0] = new Knight(this, 1, 0, false);
            grid[2, 0] = new Bishop(this, 2, 0, false);
            grid[3, 0] = new Queen(this, 3, 0, false);
            grid[4, 0] = new King(this, 4, 0, false);
            grid[5, 0] = new Bishop(this, 5, 0, false);
            grid[6, 0] = new Knight(this, 6, 0, false);
            grid[7, 0] = new Rook(this, 7, 0, false);
            for (int i = 0; i < 8; i++)
            {
                grid[i, 1] = new Pawn(this, i, 1, false, false);
            }
            for (int j = 2; j < 6; j++)
            {
                for (int i = 0; i < 8; i++)
                {
                    grid[i, j] = new Piece(this, i, j);
                }
            }
            for (int i = 0; i < 8; i++)
            {
                grid[i, 6] = new Pawn(this, i, 6, true, false);
            }
            grid[0, 7] = new Rook(this, 0, 7, true);
            grid[1, 7] = new Knight(this, 1, 7, true);
            grid[2, 7] = new Bishop(this, 2, 7, true);
            grid[3, 7] = new Queen(this, 3, 7, true);
            grid[4, 7] = new King(this, 4, 7, true);
            grid[5, 7] = new Bishop(this, 5, 7, true);
            grid[6, 7] = new Knight(this, 6, 7, true);
            grid[7, 7] = new Rook(this, 7, 7, true);
        }
        /// <summary>
        /// Constructs a new position with a given grid of pieces and relevent state-based information.
        /// Note - If you pass in the grid present in another Position, they will be shallow copies of each other.
        /// </summary>
        /// <param name="_grid">Piece[,] - The 2D grid of pieces to copy.</param>
        /// <param name="_blackToPlay">bool - Whether the next move to be played is black's.</param>
        /// <param name="_whiteCanCastle">bool - Whether the White King may castle.</param>
        /// <param name="_blackCanCastle">bool - Whether the Black King may castle</param>
        public Position(Piece[,] _grid, bool _blackToPlay)
        {
            grid = _grid;
            blackToPlay = _blackToPlay;
            for (int x = 0; x < BOARDWIDTH; x++)
            {
                for (int y = 0; y < BOARDHEIGHT; y++)
                {
                    GetAt(x, y).changePosition(this);
                }
            }
        }
        /// <summary>
        /// Assigns all the pieces in the game a reference to this grid
        /// </summary>
        public void SetAllPiecesPositions()
        {
            for (int x = 0; x < BOARDWIDTH; x++)
            {
                for (int y = 0; y < BOARDHEIGHT; y++)
                {
                    GetAt(x, y).changePosition(this);
                }
            }
        }
        /// <summary>
        /// The accessor method for pieces within the grid. Takes in the x and y position of the piece on the grid
        /// to look for.
        /// </summary>
        /// <param name="_xPos">int - The x Position of the desired tile.</param>
        /// <param name="_yPos">int - The y Position of the desired tile.</param>
        /// <returns>Piece - The Piece located at the tile indicated by the x and y position</returns>
        /// <exception cref="ArgumentException">Thrown if the given x and y positions are out of bounds</exception>
        public Piece GetAt(int _xPos, int _yPos)
        {
            if (!Inside(_xPos, _yPos))
            {
                throw new ArgumentException("Outside of bound");
            }
            return grid[_xPos, _yPos];
        }
        /// <summary>
        /// Checks whether a given tile is empty
        /// </summary>
        /// <param name="_xPos">int - The x Position of the desired tile.</param>
        /// <param name="_yPos">int - The y Position of the desired tile.</param>
        /// <returns>bool - Whether the tile in question was empty.</returns>
        public bool emptyAt(int _xPos, int _yPos)
        {
            return (GetAt(_xPos, _yPos).getPieceType() == "Empty");
        }
        /// <summary>
        /// Checks whether a given tile is either empty or occupied by an opponent's piece
        /// </summary>
        /// <param name="_xPos">int - The x Position of the desired tile.</param>
        /// <param name="_yPos">int - The y Position of the desired tile.</param>
        /// <param name="isBlack">bool - Whether the piece is Black's opponent
        /// </param>
        /// <returns>bool - Whether the tile in question is either empty or occupied by an 
        /// opponent's piece, returns false if the tile is out of bounds.</returns>
        public bool emptyOrOpposingPiece(int _xPos, int _yPos, bool isBlack)
        {
            if (!Inside(_xPos, _yPos))
            {
                return false;
            }
            return emptyAt(_xPos, _yPos) || GetAt(_xPos, _yPos).isBlack != isBlack;
        }
        /// <summary>
        /// Checks whether or not the Opponent's king is at the selected tile.
        /// </summary>
        /// <param name="_xPos"></param>
        /// <param name="_yPos"></param>
        /// <param name="isBlack"></param>
        /// <returns>Returns true if the opponent's king is at the selected tile and false if the
        /// tile doesn't contain the opponent's king or is out of bounds</returns>
        public bool isOppKingAt(int _xPos, int _yPos, bool isBlack)
        {
            return (Inside(_xPos, _yPos) && GetAt(_xPos, _yPos).getPieceType() == "King" && GetAt(_xPos, _yPos).isBlack != isBlack);
        }
        /// <summary>
        /// Checks whether or not the selected x and y positions contain a legal tile within the
        /// grid.
        /// </summary>
        /// <param name="xPos">int - The x position of the tile of inquiry.</param>
        /// <param name="yPos">int - The y position of the tile of inquiry.</param>
        /// <returns>bool - Whether the coordinates are a legal tile of the grid</returns>
        public bool Inside(int xPos, int yPos)
        {
            return xPos > -1 && xPos < BOARDWIDTH && yPos > -1 && yPos < BOARDHEIGHT;
        }

        public bool Equals(Position other)
        {
            for(int x = 0; x < BOARDWIDTH; x++)
            {
                for(int y = 0; y < BOARDHEIGHT; y++)
                {
                    if(GetAt(x, y).getPieceType() != other.GetAt(x, y).getPieceType())
                    {
                        return false;
                    }
                }
            }
            return true;
        }
        /// <summary>
        /// Checks whether the selected king is in danger.
        /// </summary>
        /// <param name="blackKing">bool - If the method is concerned with the black as opposed to
        /// the white king.</param>
        /// <returns>bool - Whether the selected king is being checked.</returns>
        public bool isKingInDanger(bool blackKing)
        {
            for (int x = 0; x < BOARDWIDTH; x++)
            {
                for (int y = 0; y < BOARDHEIGHT; y++)
                {
                    if (GetAt(x, y).isBlack != blackKing && GetAt(x, y).isChecking())
                    {
                        return true;
                    }
                }
            }
            return false;
        }
        /// <summary>
        /// Checks whether the selected king has been checkmated.
        /// </summary>
        /// <param name="blackKing">bool - If the method is concerned with the black as opposed to
        /// the white king.</param>
        /// <returns>bool - Whether the selected king has been checkmated.</returns>
        public bool isCheckMated(bool blackKing)
        {
            if (!isKingInDanger(blackKing))
            {
                return false;
            }
            if (AllMovesInPosition().Count == 0)
            {
                return true;
            }
            return false;
        }
        /// <summary>
        /// Gets all moves that all pieces could make in this Position.
        /// </summary>
        /// <returns></returns>
        public List<Move> AllMovesInPosition() //This method is really fucking bad
        {
            List<Move> toReturn = new List<Move>();
            for (int x = 0; x < BOARDWIDTH; x++)
            {
                for (int y = 0; y < BOARDHEIGHT; y++)
                {
                    toReturn.AddRange(GetAt(x, y).GetMoves());
                }
            }
            for (int i = 0; i < toReturn.Count; i++)
            {
                if (toReturn[i].skip) //Marked for change
                {
                    toReturn.RemoveAt(i);
                    i--;
                }
            }            
            return toReturn;
        }
        /// <summary>
        /// Plays the selected move in the Position.
        /// </summary>
        /// <param name="play">Move - The move to be played.</param>
        /// <returns>This position after the move has been made.</returns>
        /// <exception cref="ArgumentException">Throws if the attempted move 
        /// is out of bounds, made on an invalid target, or is moving to a piece of the same 
        /// color</exceptions
        public void makeMove(Move play)
        {
            if (closed)
            {
                throw new ArgumentException(toString());
            }
            if (play is CastleMove)
            {
                CastleMove cPlay = (CastleMove)play;
                if (!cPlay.queenside && !blackToPlay)
                {
                    if (GetAt(4, 0).getPieceType() != "King" ||
                        GetAt(7, 0).getPieceType() != "Rook" ||
                        GetAt(5, 0).getPieceType() != "Empty" ||
                        GetAt(6, 0).getPieceType() != "Empty")
                    {
                        throw new ArgumentException("Invalid Move: Cannot Castle");
                    }
                    grid[5, 0] = new Rook(this, 5, 0, false);
                    grid[6, 0] = new King(this, 6, 0, false);
                    grid[7, 0] = new Piece(this, 7, 0);
                    grid[4, 0] = new Piece(this, 4, 0);
                }
                else if (cPlay.queenside && !blackToPlay)
                {
                    if (GetAt(4, 0).getPieceType() != "King" ||
                        GetAt(0, 0).getPieceType() != "Rook" ||
                        GetAt(1, 0).getPieceType() != "Empty" ||
                        GetAt(2, 0).getPieceType() != "Empty" ||
                        GetAt(3, 0).getPieceType() != "Empty")
                    {
                        throw new ArgumentException("Invalid Move: Cannot Castle");
                    }
                    grid[2, 0] = new King(this, 5, 0, false);
                    grid[3, 0] = new Rook(this, 6, 0, false);
                    grid[1, 0] = new Piece(this, 1, 0);
                    grid[4, 0] = new Piece(this, 4, 0);
                    grid[0, 0] = new Piece(this, 0, 0);
                }
                else if (!cPlay.queenside && blackToPlay)
                {
                    if (GetAt(4, 7).getPieceType() != "King" ||
                        GetAt(7, 7).getPieceType() != "Rook" ||
                        GetAt(5, 7).getPieceType() != "Empty" ||
                        GetAt(6, 7).getPieceType() != "Empty")
                    {
                        throw new ArgumentException("Invalid Move: Cannot Castle");
                    }
                    grid[5, 7] = new Rook(this, 5, 7, false);
                    grid[6, 0] = new King(this, 6, 7, false);
                    grid[7, 7] = new Piece(this, 7, 7);
                    grid[4, 7] = new Piece(this, 4, 7);
                }
                else if (cPlay.queenside && blackToPlay)
                {
                    if (GetAt(4, 7).getPieceType() != "King" ||
                            GetAt(0, 7).getPieceType() != "Rook" ||
                            GetAt(1, 7).getPieceType() != "Empty" ||
                            GetAt(2, 7).getPieceType() != "Empty" ||
                            GetAt(3, 7).getPieceType() != "Empty")
                    {
                        throw new ArgumentException("Invalid Move: Cannot Castle");
                    }
                    grid[2, 7] = new King(this, 2, 7, false);
                    grid[3, 7] = new Rook(this, 3, 7, false);
                    grid[1, 7] = new Piece(this, 1, 7);
                    grid[4, 7] = new Piece(this, 4, 7);
                    grid[0, 0] = new Piece(this, 0, 7);
                }
                blackToPlay = !blackToPlay;
                if (isCheckMated(blackToPlay))
                {
                    closed = true;
                }
                return;
            }
            if (play is PromotionMove)
            {
                PromotionMove pPlay = (PromotionMove)(play);
                if (GetAt(pPlay.pastX, pPlay.pastY).getPieceType() != "Pawn" ||
                    GetAt(pPlay.pastX, pPlay.pastY).isBlack != blackToPlay ||
                    WhichPieceDoYouMean(pPlay.xPos, pPlay.yPos, "Pawn") == null ||
                    (pPlay.yPos != 6 && !pPlay.isPieceBlack) || (pPlay.yPos != 1 && pPlay.isPieceBlack))
                {
                    throw new ArgumentException("No suitable pawn exists");
                }
                grid[pPlay.pastX, pPlay.pastY] = new Piece(this, pPlay.pastX, pPlay.pastY);
                switch (pPlay.futurePiece)
                {
                    case "Knight":
                        grid[pPlay.xPos, pPlay.yPos] = new Knight(this, pPlay.xPos, pPlay.yPos, blackToPlay);
                        break;
                    case "Bishop":
                        grid[pPlay.xPos, pPlay.yPos] = new Bishop(this, pPlay.xPos, pPlay.yPos, blackToPlay);
                        break;
                    case "Rook":
                        grid[pPlay.xPos, pPlay.yPos] = new Rook(this, pPlay.xPos, pPlay.yPos, blackToPlay);
                        break;
                    case "Queen":
                        grid[pPlay.xPos, pPlay.yPos] = new Queen(this, pPlay.xPos, pPlay.yPos, blackToPlay);
                        break;
                    default:
                        throw new ArgumentException("You can't promote to that piece");
                }
                blackToPlay = !blackToPlay;
                if (isCheckMated(blackToPlay))
                {
                    closed = true;
                }
                return;
            }
            if (GetAt(play.pastX, play.pastY).getPieceType() == "Empty" ||
                (GetAt(play.xPos, play.yPos).getPieceType() != "Empty" &&
                GetAt(play.pastX, play.pastY).isBlack == GetAt(play.xPos, play.yPos).isBlack))
            {
                throw new ArgumentException(this.toString());
            }
            if (GetAt(play.pastX, play.pastY).isBlack != blackToPlay)
            {
                throw new ArgumentException(toString() + "\n" + blackToPlay + "\n" + play.blacksMove);
            }
            if(emptyAt(play.xPos, play.yPos) && play.isCapture)
            {
                if (blackToPlay)
                {
                    grid[play.xPos, play.yPos + 1] = new Piece(this, play.xPos, play.yPos + 1);
                }
                else
                {
                    grid[play.xPos, play.yPos - 1] = new Piece(this, play.xPos, play.yPos - 1);
                }
            }
            Piece temp = GetAt(play.xPos, play.yPos);
            grid[play.xPos, play.yPos] = grid[play.pastX, play.pastY];
            GetAt(play.xPos, play.yPos).setLocation(play.xPos, play.yPos);
            if (!play.isCapture)
            {
                grid[play.pastX, play.pastY] = temp;
                temp.setLocation(play.pastX, play.pastY);
                if (grid[play.xPos, play.yPos] is Pawn && Math.Abs(play.pastY - play.yPos) > 1)
                {
                    ((Pawn)grid[play.xPos, play.yPos]).canBePassanted = true;
                }
            }
            else
            {
                grid[play.pastX, play.pastY] = new Piece(this, play.pastX, play.pastY);
            }
            if (isKingInDanger(blackToPlay))
            {
                UndoMove(play);
                throw new ArgumentException("Your King is Hanging!" + toString());
            }
            blackToPlay = !blackToPlay;
            if (isCheckMated(blackToPlay))
            {
                closed = true;
            }
            return;
        }
        public void UndoMove(Move toUndo)
        {
            if (toUndo is CastleMove)
            {
                CastleMove cUndo = (CastleMove)toUndo;
                if (cUndo.queenside)
                {
                    if (cUndo.blacksMove)
                    {

                    }
                    else
                    {

                    }
                }
                else
                {
                    if (cUndo.blacksMove)
                    {

                    }
                    else
                    {

                    }
                }
                blackToPlay = toUndo.blacksMove;
                return;  
            }
            if (emptyAt(toUndo.xPos, toUndo.yPos) || !emptyAt(toUndo.pastX, toUndo.pastY) ||
                GetAt(toUndo.xPos, toUndo.yPos).getPieceType() != toUndo.piece || 
                toUndo.toCapture == null)
            {
                throw new ArgumentException($"\n{this.toString()} \n " +
                    $"{emptyAt(toUndo.xPos, toUndo.yPos)} {!emptyAt(toUndo.pastX, toUndo.pastY)} " +
                    $"{GetAt(toUndo.xPos, toUndo.yPos).getPieceType() != toUndo.piece} " +
                    $"{toUndo.toCapture == null}");
            }
            blackToPlay = toUndo.blacksMove;
            if (toUndo is PromotionMove)
            {
                grid[toUndo.pastX, toUndo.pastX] = new Pawn(this, toUndo.pastX, toUndo.pastY, toUndo.isPieceBlack, false);
                grid[toUndo.pastX, toUndo.pastY].setLocation(toUndo.pastX, toUndo.pastY);
                grid[toUndo.xPos, toUndo.yPos] = toUndo.toCapture;
                blackToPlay = toUndo.blacksMove;
                return;
            }
            if (toUndo.isEmPassant)
            {
                grid[toUndo.pastX, toUndo.pastY] = GetAt(toUndo.xPos, toUndo.yPos);
                GetAt(toUndo.pastX, toUndo.pastY).setLocation(toUndo.pastX, toUndo.pastY);
                grid[toUndo.xPos, toUndo.yPos] = toUndo.toCapture;
                if (toUndo.blacksMove)
                {
                    grid[toUndo.xPos, toUndo.yPos + 1] = new Pawn(this, toUndo.xPos, toUndo.yPos + 1, false, true);
                }
                else
                {
                    grid[toUndo.xPos, toUndo.yPos - 1] = new Pawn(this, toUndo.xPos, toUndo.yPos - 1, true, true);
                }
                return;
           }
            grid[toUndo.pastX, toUndo.pastY] = GetAt(toUndo.xPos, toUndo.yPos);
            GetAt(toUndo.pastX, toUndo.pastY).setLocation(toUndo.pastX, toUndo.pastY);
            grid[toUndo.xPos, toUndo.yPos] = toUndo.toCapture;
            closed = false;
        }
        public String toString()
        {
            String toReturn = "";
            for (int y = BOARDHEIGHT - 1; y >= 0; y--)
            {
                for (int x = 0; x < BOARDWIDTH; x++)
                {
                    String toAdd = " " + GetAt(x, y).rep;
                    if (!GetAt(x, y).isBlack)
                    {
                        toAdd = toAdd.ToLower();
                    }
                    toReturn += toAdd;
                }
                toReturn += "\n";
            }
            return toReturn;
        }
        /// <summary>
        /// Creates a Postion equal to this Position without being a simple reference to this 
        /// Position.
        /// </summary>
        /// <returns>Position - A Position equal to this Position.</returns>
        public Position DeepCopy()
        {
            Piece[,] toMakeGrid = new Piece[BOARDWIDTH, BOARDHEIGHT];
            bool iAmBlackToPlay = blackToPlay;
            Position toReturn = new Position();
            for (int x = 0; x < BOARDWIDTH; x++)
            {
                for (int y = 0; y < BOARDHEIGHT; y++)
                {
                    Piece subjectPiece = GetAt(x, y);
                    switch (subjectPiece.getPieceType())
                    { 
                        case "Empty":
                            toMakeGrid[x, y] = new Piece(toReturn, x, y);
                            break;
                        case "Pawn":
                            toMakeGrid[x, y] = new Pawn(toReturn, x, y, subjectPiece.isBlack, ((Pawn)subjectPiece).canBePassanted);
                            break;
                        case "Knight":
                            toMakeGrid[x, y] = new Knight(toReturn, x, y, subjectPiece.isBlack);
                            break;
                        case "Bishop":
                            toMakeGrid[x, y] = new Bishop(toReturn, x, y, subjectPiece.isBlack);
                            break;
                        case "Rook":
                            toMakeGrid[x, y] = new Rook(toReturn, x, y, subjectPiece.isBlack);
                            break;
                        case "Queen":
                            toMakeGrid[x, y] = new Queen(toReturn, x, y, subjectPiece.isBlack);
                            break;
                        case "King":
                            toMakeGrid[x, y] = new King(toReturn, x, y, subjectPiece.isBlack);
                            break;
                    }
                }
            }
            return new Position(toMakeGrid, iAmBlackToPlay);
        }
        /// <summary>
        /// Finds the piece that the given information suggests, assuming there is only one.
        /// </summary>
        /// <param name="_xPos">int - The x position of the tile the piece is moving to.</param>
        /// <param name="_yPos">int - The y position of the tile the piece is moving to.</param>
        /// <param name="pieceType">String - The code of the type of piece that is being moved</param>
        /// <returns>Piece - The piece that is being moved</returns>
        public Piece WhichPieceDoYouMean(int _xPos, int _yPos, String pieceType)
        {
            for (int x = 0; x < BOARDWIDTH; x++)
            {
                for (int y = 0; y < BOARDWIDTH; y++)
                {
                    if (GetAt(x, y).getPieceType() == pieceType && GetAt(x, y).isBlack == blackToPlay)
                    {
                        List<Move> thisPiecesMoves = GetAt(x, y).GetMoves();
                        for (int i = 0; i < thisPiecesMoves.Count; i++)
                        {
                            if (thisPiecesMoves[i].xPos == _xPos &&
                                thisPiecesMoves[i].yPos == _yPos)
                            {
                                return GetAt(x, y);
                            }
                        }
                    }
                }
            }
            return null;
        }
        /// <summary>
        /// Finds the piece that the given information suggests, assuming there is only one.
        /// </summary>
        /// <param name="_xPos">int - The x position of the tile the piece is moving to.</param>
        /// <param name="_yPos">int - The y position of the tile the piece is moving to.</param>
        /// <param name="pieceType">String - The code of the type of piece that is being moved</param>
        /// <param name="_pastX">int - The origin of the piece that is being moved</param>
        /// <returns>Piece - The piece that is being moved</returns>
        public Piece WhichPieceDoYouMean(int _xPos, int _yPos, String pieceType, int _pastX)
        {
            for (int y = 0; y < BOARDWIDTH; y++)
            {
                if (GetAt(_pastX, y).getPieceType() == pieceType)
                {
                    List<Move> thisPiecesMoves = GetAt(_pastX, y).GetMoves();
                    for (int i = 0; i < thisPiecesMoves.Count; i++)
                    {
                        if (thisPiecesMoves[i].xPos == _xPos &&
                            thisPiecesMoves[i].yPos == _yPos)
                        {
                            return GetAt(_pastX, y);
                        }
                    }
                }
            }
            return null;
        }
        /// <summary>
        /// Finds the piece that the given information suggests, assuming there is only one.
        /// </summary>
        /// <param name="_xPos">int - The x position of the tile the piece is moving to.</param>
        /// <param name="_yPos">int - The y position of the tile the piece is moving to.</param>
        /// <param name="_pastY">int - The y origin of the piece that is being moved</param>
        /// <param name="pieceType">String - The code of the type of piece that is being moved</param>
        /// <returns>Piece - The piece that is being moved</returns>
        public Piece WhichPieceDoYouMean(int _xPos, int _yPos, int _pastY, String pieceType)
        {
            for (int x = 0; x < BOARDWIDTH; x++)
            {
                if (GetAt(x, _pastY).getPieceType() == pieceType)
                {
                    List<Move> thisPiecesMoves = GetAt(x, _pastY).GetMoves();
                    for (int i = 0; i < thisPiecesMoves.Count; i++)
                    {
                        if (thisPiecesMoves[i].xPos == _xPos &&
                            thisPiecesMoves[i].yPos == _yPos)
                        {
                            return GetAt(x, _pastY);
                        }
                    }
                }
            }
            return null;
        }
        /// <summary>
        /// Finds the piece that the given information suggests, assuming there is only one.
        /// </summary>
        /// <param name="_xPos">int - The x position of the tile the piece is moving to.</param>
        /// <param name="_yPos">int - The y position of the tile the piece is moving to.</param>
        /// <param name="pieceType">String - The code of the type of piece that is being moved</param>
        /// <param name="_pastX">int - The x origin of the piece that is being moved</param>
        /// <param name="_pastY">int - The y origin of the piece that is being moved</param>
        /// <returns>Piece - The piece that is being moved</returns>
        public Piece WhichPieceDoYouMean(int _xPos, int _yPos, String pieceType, int _pastX, int _pastY)
        {
            if (GetAt(_pastX, _pastY).getPieceType() == pieceType)
            {
                List<Move> thisPiecesMoves = GetAt(_pastX, _pastY).GetMoves();
                for (int i = 0; i < thisPiecesMoves.Count; i++)
                {
                    if (thisPiecesMoves[i].xPos == _xPos &&
                        thisPiecesMoves[i].yPos == _yPos)
                    {
                        return GetAt(_pastX, _pastY);
                    }
                }
            }
            return null;
        }
        /// <summary>
        /// Returns a string correlating with the differentiation part of the algebraic notation,
        /// if there is any.
        /// </summary>
        /// <param name="play">The move in quesiton to produce differention for.</param>
        /// <returns>String - Algebraic notation of the Move's  differentiation</returns>
        public String DifferentiationInfo(Move play)
        {
            bool sameColumn = false;
            int xColumn = -1;
            bool sameRow = false;
            int yRow = -1;
            for (int x = 0; x < BOARDWIDTH; x++)
            {
                for (int y = 0; y < BOARDHEIGHT; y++)
                {
                    if (GetAt(x, y).getPieceType() == play.piece)
                    {
                        List<Move> thisPiecesMoves = GetAt(x, y).GetMoves();
                        for (int i = 0; i < thisPiecesMoves.Count; i++)
                        {
                            if (thisPiecesMoves[i].xPos == play.xPos &&
                                thisPiecesMoves[i].yPos == play.yPos)
                            {
                                if (thisPiecesMoves[i].xPos == play.xPos)
                                {
                                    xColumn = play.xPos;
                                    sameColumn = true;
                                }
                                if (thisPiecesMoves[i].yPos == play.yPos)
                                {
                                    yRow = play.yPos;
                                    sameRow = true;
                                }
                            }
                        }
                    }
                }
            }
            if (sameColumn && !sameRow)
            {
                return "" + xColumn;
            }
            else if (!sameColumn && sameRow)
            {
                return "" + yRow;
            }
            else if (!sameColumn && !sameRow)
            {
                return "" + xColumn + yRow;
            }
            else
            {
                return "";
            }
        }
    }
}
