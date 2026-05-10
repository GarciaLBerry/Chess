using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessDramaEngine
{
    public class Move
    {
        public int pastX { get; protected set; }
        public int pastY { get; protected set; }
        public int xPos { get; protected set; }
        public int yPos { get; protected set; }
        public string piece { get; protected set; }
        public bool isPieceBlack { get; private set; }
        public bool blacksMove { get; protected set; }
        public bool isCheck { get; private set; }
        public bool isCheckMate { get; private set; }
        public bool isCapture { get; private set; }
        public bool isCastle { get; protected set; }
        public bool isPromotion { get; protected set; }
        public bool skip { get; protected set; }
        public Piece toCapture { get; protected set; }
        public bool isEmPassant { get; protected set; }

        public Position pos;
        public List<Move> otherMoves;
        /// <summary>
        /// Constructs a move with no data. (Don't call this constructor)
        /// </summary>
        public Move()
        {

        }
        /// <summary>
        /// Constructs the Move object from all data that would be nessecary to execture the move.
        /// </summary>
        /// <param name="_xPos">int - The x position the piece is moving to.</param>
        /// <param name="_yPos">int - The y position the piece is moving to.</param>
        /// <param name="_pastX">int - The x position the piece is moving from.</param>
        /// <param name="_pastY">int - The y position the piece is moving from.</param>
        /// <param name="_pos">Position - The board the piece is placed on.</param>
        /// <exception cref="ArgumentException"></exception>
        public Move(int _xPos, int _yPos, int _pastX, int _pastY, Position _pos)
        {
            pos = _pos;
            //Validate that the move is legal in the position.
            if (!pos.Inside(_xPos, _yPos) || !pos.Inside(_pastX, _pastY) || pos.GetAt(_pastX, _pastY).getPieceType() == "Empty"
            || (pos.GetAt(_xPos, _yPos).isBlack == pos.GetAt(_pastX, _pastY).isBlack && pos.GetAt(_xPos, _yPos).getPieceType() != "Empty"))
            {
                skip = true;
            }
            isCastle = false;
            isPromotion = false;
            xPos = _xPos;
            yPos = _yPos;
            pastX = _pastX;
            pastY = _pastY;
            piece = _pos.GetAt(pastX, pastY).getPieceType();
            isPieceBlack = _pos.GetAt(pastX, pastY).isBlack;
            blacksMove = _pos.blackToPlay;
            pos = _pos;
            toCapture = pos.GetAt(xPos, yPos);
            if (pos.GetAt(xPos, yPos).getPieceType() != "Empty")
            {
                isCapture = true;
            }
            try
            {
                pos.makeMove(this);
                isCheck = pos.isKingInDanger(!blacksMove);
                if (isCheck)
                {
                    isCheckMate = pos.closed;
                }
                pos.UndoMove(this);
            }
            catch (ArgumentException ex)
            {
                skip = true;
                return;
            }
        }
        /// <summary>
        /// Constructs a Move object from Algebraic Chess Notation, and the Position in which the 
        /// move was played. Requires the input to be in correct Algebraic notation.
        /// </summary>
        /// <param name="Notation">String - The Algebraic Chess Notation for the given move.</param>
        /// <param name="pos">Position - The Position in which the suject move was played.</param>
        public Move(string Notation, Position _pos)
        {
            String columns = "abcdefgh";
            pos = _pos;
            string pieceMoving;
            String[] parts = Notation.Split("x");
            if (parts.Length != 1)
            {
                isCapture = true;
                parts[0] += parts[1];
                Notation = parts[0];
            }
            if (Notation.IndexOf('+') != -1)
            {
                String[] partsAgain = Notation.Split('+');
                Notation = partsAgain[0] + partsAgain[1];
                isCheck = true;
            }
            if (Notation.IndexOf('#') != -1)
            {
                String[] partsAgain = Notation.Split('#');
                Notation = partsAgain[0] + partsAgain[1];
                isCheckMate = true;
            }
            if(Notation.Length == 3 || Notation.Length == 2)
            {
                piece = getPiece(Notation[0]);
                pieceMoving = piece;
                if(piece == "Pawn" && !isCapture)
                {
                    Notation = "P" + Notation;
                }
                xPos = columns.IndexOf(Notation[1]);
                yPos = Int32.Parse("" + Notation[2]) - 1;
                Piece fPiece = null;
                fPiece = pos.WhichPieceDoYouMean(xPos, yPos, piece);
                if (fPiece == null)
                {
                    Console.WriteLine(pos.toString());
                    throw new ArgumentException("No Piece Can Move There Lol");
                }
                pastX = fPiece.xPos;
                pastY = fPiece.yPos;
                isPieceBlack = fPiece.isBlack;
            }
            else if (Notation.Length == 4)
            {
                //Differentiation
                if (Notation[1] == '0' || Notation[1] == '1' || Notation[1] == '2' ||
                    Notation[1] == '3' || Notation[1] == '4' || Notation[1] == '5' ||
                    Notation[1] == '6' || Notation[1] == '7')
                {
                    //Y Differentiation
                    piece = getPiece(Notation[0]);
                    pieceMoving = piece;
                    if (piece == "Pawn" && !isCapture)
                    {
                        Notation = "P" + Notation;
                    }
                    pastY = Int32.Parse("" + Notation[1]) - 1;
                    xPos = columns.IndexOf(Notation[2]);
                    yPos = Int32.Parse("" + Notation[3]) - 1;
                    Piece fPiece = null;
                    fPiece = pos.WhichPieceDoYouMean(xPos, yPos, pastY, piece);
                    if (fPiece == null)
                    {
                        throw new ArgumentException("No Piece Can Move There Lol");
                    }
                    pastX = fPiece.xPos;
                    pastY = fPiece.yPos;
                    isPieceBlack = fPiece.isBlack;
                }
                else
                {
                    //X Differentiation
                    piece = getPiece(Notation[0]);
                    pieceMoving = piece;
                    if (piece == "Pawn" && !isCapture)
                    {
                        Notation = "P" + Notation;
                    }
                    pastX = columns.IndexOf(Notation[1]);
                    xPos = columns.IndexOf(Notation[2]);
                    yPos = Int32.Parse("" + Notation[3]) - 1;
                    Piece fPiece = null;
                    fPiece = pos.WhichPieceDoYouMean(xPos, yPos, piece, pastX);
                    if (fPiece == null)
                    {
                        throw new ArgumentException("No Piece Can Move There Lol");
                    }
                    pastX = fPiece.xPos;
                    pastY = fPiece.yPos;
                    isPieceBlack = fPiece.isBlack;
                }
            }
            else if (Notation.Length == 5)
            {
                //Double Differentiation
                piece = getPiece(Notation[0]);
                pieceMoving = piece;
                if (piece == "Pawn" && !isCapture)
                {
                    Notation = "P" + Notation;
                }
                pastY = Notation[1];
                pastX = Int32.Parse("" + Notation[2]) - 1;
                xPos = columns.IndexOf(Notation[3]);
                yPos = Int32.Parse("" + Notation[4]) - 1;
                Piece fPiece = null;
                fPiece = pos.WhichPieceDoYouMean(xPos, yPos, piece, pastX, pastY);
                if (fPiece == null)
                {
                    throw new ArgumentException("No Piece Can Move There Lol");
                }
                pastX = fPiece.xPos;
                pastY = fPiece.yPos;
                isPieceBlack = fPiece.isBlack;
            }
            toCapture = pos.GetAt(xPos, yPos);
        }
        private String getPiece(char code)
        {
            switch (code)
            {
                case 'N':
                    return "Knight";
                case 'B':
                    return "Bishop";
                case 'R':
                    return "Rook";
                case 'Q':
                    return "Queen";
                case 'K':
                    return "King";
                default:
                    return "Pawn";
            }
        }
        /// <summary>
        /// Converts the Move object to standard Algebraic Chess Notation.
        /// </summary>
        /// <returns>String - Algebraic chess notation version of the Move.</returns>
        public String toNotation() //TOADD: Differentiation in Notation
        {
            String fileTranslation = "abcdefgh";
            String toReturn = "";
            String fileComponent = "" + fileTranslation[xPos];
            String rankComponent = "" + (yPos + 1);
            String pieceComponent = "";
            switch (piece)
            {
                case "Pawn":
                    if (isCapture)
                    {
                        pieceComponent = fileComponent.ToUpper();
                    }
                    break;
                case "Knight":
                    pieceComponent = "N";
                    break;
                case "Bishop":
                    pieceComponent = "B";
                    break;
                case "Rook":
                    pieceComponent = "R";
                    break;
                case "Queen":
                    pieceComponent = "Q";
                    break;
                case "King":
                    pieceComponent = "K";
                    break;
            }
            toReturn += pieceComponent;
            toReturn += pos.DifferentiationInfo(this);
            if (isCapture)
            {
                toReturn += "x";
            }
            toReturn += fileComponent;
            toReturn += rankComponent;
            if (isCheckMate)
            {
                toReturn += "#";
            }
            else if (isCheck)
            {
                toReturn += "+";
            }
            return toReturn;
        }
    }
}
