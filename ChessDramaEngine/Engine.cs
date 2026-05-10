using System.Security.Cryptography;

namespace ChessDramaEngine
{
    public class Engine
    {
        private class LeafPackage
        {
            public double eval { get; private set; }
            public Move firstMoveToPlay { get; private set; }
            public LeafPackage(double _eval, Move _firstMoveToPlay)
            {
                eval = _eval;
                firstMoveToPlay = _firstMoveToPlay;
            }
        }
        public Move findBestMove(Position myStartingpoint, int depth)
        {
            return alphabeta(myStartingpoint, depth).firstMoveToPlay;
        }
        private LeafPackage alphabeta(Position root, int depth)
        {
            return alphabeta(root, depth, double.MinValue, double.MaxValue, !root.blackToPlay, new List<Move>());
        }
        private LeafPackage alphabeta(Position now, int depth, double a, double b, bool maxing, List<Move> movesPlayed)
        {
            if (depth == 0 || now.closed)
            {
                return new LeafPackage(evaluation(now), movesPlayed[0]);
            }
            List<Move> allNextMoves = now.AllMovesInPosition();
            allNextMoves = sortOptions(allNextMoves);
            LeafPackage toReturn = null;
            if (maxing)
            {   
                double val = double.MinValue;
                for(int i = 0; i < allNextMoves.Count; i++)
                {
                    bool pastMover = now.blackToPlay;
                    now.makeMove(allNextMoves[i]);
                    movesPlayed.Add(allNextMoves[i]);
                    bool currentMover = now.blackToPlay;
                    bool somethingWrong = (pastMover == currentMover);
                    LeafPackage inQuestion = alphabeta(now, depth - 1, a, b, !maxing, movesPlayed);
                    double score = inQuestion.eval;
                    now.UndoMove(allNextMoves[i]);
                    if (now.closed)
                    {
                        bool a1 = true;
                    }
                    movesPlayed.Remove(allNextMoves[i]);
                    if(score > val)
                    {
                        val = score;
                        toReturn = inQuestion;
                    }
                    if (val >= b)
                    {
                        break;
                    }
                    a = Math.Max(a, val);
                }
                return toReturn;
            }
            else
            {
                double val = double.MaxValue;
                for (int i = 0; i < allNextMoves.Count; i++)
                {
                    bool pastMover = now.blackToPlay;
                    now.makeMove(allNextMoves[i]);
                    movesPlayed.Add(allNextMoves[i]);
                    bool currentMover = now.blackToPlay;
                    bool somethingWrong = (pastMover == currentMover);
                    LeafPackage inQuestion = alphabeta(now, depth - 1, a, b, !maxing, movesPlayed);
                    double score = inQuestion.eval;
                    now.UndoMove(allNextMoves[i]);
                    movesPlayed.RemoveAt(movesPlayed.Count - 1);
                    if (score < val)
                    {
                        val = score;
                        toReturn = inQuestion;
                    }
                    if (val <= a)
                    {
                        break;
                    }
                    b = Math.Min(b, val);
                }
                return toReturn;
            }
        }
        private List<Move> sortOptions(List<Move> arr)
        {
            for(int i = 0; i < arr.Count; i++)
            {
                if (arr[i].isCheck)
                {
                    Move temp = arr[i];
                    arr.RemoveAt(i);
                    arr.Add(temp);
                    return arr;
                }
            }
            return arr;
        }

        public double evaluation(Position toEvaluate)
        {
            if (toEvaluate.closed)
            {
                if (toEvaluate.blackToPlay)
                {
                    return 10000;
                }
                else
                {
                    return -10000;
                }
            }
            double toReturn = 0;
            int numWhitePieces = 0;
            int numBlackPieces = 0;
            int totalNumPawns = 0; //Endgame tracker
            double whiteMaterial = 0;
            double blackMaterial = 0;
            //Material Advantage
            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    Piece inQuestion = toEvaluate.GetAt(i, j);
                    switch (inQuestion.getPieceType())
                    {
                        case "Pawn":
                            totalNumPawns++;
                            if (inQuestion.isBlack)
                            {
                                blackMaterial++;
                                numBlackPieces++;
                                if(totalNumPawns < 8)
                                {
                                    toReturn -= (7 - j) / 2.0;
                                }
                                else if (totalNumPawns > 13)
                                {
                                    if(i == 4 && j == 4)
                                    {
                                        toReturn -= 0.1;
                                    }
                                    else if (i == 3 && j == 4)
                                    {
                                        toReturn -= 0.1;
                                    }
                                    else if (i == 2 && j == 4)
                                    {
                                        toReturn -= 0.05;
                                    }
                                    else if (i == 5 && j == 4)
                                    {
                                        toReturn -= 0.05;
                                    }
                                }
                            }
                            else
                            {
                                whiteMaterial++;
                                numWhitePieces++;
                                if (totalNumPawns < 8)
                                {
                                    toReturn += j / 2.0;
                                }
                                else if (totalNumPawns > 13)
                                {
                                    if (i == 4 && j == 3)
                                    {
                                        toReturn += 0.1;
                                    }
                                    else if (i == 3 && j == 3)
                                    {
                                        toReturn += 0.1;
                                    }
                                    else if (i == 2 && j == 3)
                                    {
                                        toReturn += 0.05;
                                    }
                                    else if (i == 5 && j == 3)
                                    {
                                        toReturn += 0.05;
                                    }
                                }
                            }
                            break;
                        case "Knight":
                            if (inQuestion.isBlack)
                            {
                                blackMaterial += 3.01;
                                numBlackPieces++;
                            }
                            else
                            {
                                whiteMaterial += 3.01;
                                numWhitePieces++;
                            }
                            break;
                        case "Bishop":
                            if (inQuestion.isBlack)
                            {
                                blackMaterial += 3.15;
                                numBlackPieces++;
                            }
                            else
                            {
                                whiteMaterial += 3.15;
                                numWhitePieces++;
                            }
                            break;
                        case "Rook":
                            if (inQuestion.isBlack)
                            {
                                blackMaterial += 5;
                                numBlackPieces++;
                            }
                            else
                            {
                                whiteMaterial += 5;
                                numWhitePieces++;
                            }
                            break;
                        case "Queen":
                            if (inQuestion.isBlack)
                            {
                                blackMaterial += 9;
                                numBlackPieces++;
                            }
                            else
                            {
                                whiteMaterial += 9;
                                numWhitePieces++;
                            }
                            break;
                    }
                }
            }
            //Positional Advantage
            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    Piece inQuestion = toEvaluate.GetAt(i, j);
                    switch (inQuestion.getPieceType())
                    {
                        case "Pawn":
                            if (inQuestion.isBlack)
                            {
                                if (totalNumPawns < 8)
                                {
                                    toReturn -= (7 - j) / 2.0;
                                }
                                else if (totalNumPawns > 13)
                                {
                                    if (i == 4 && j == 4)
                                    {
                                        toReturn -= 0.075;
                                    }
                                    else if (i == 3 && j == 4)
                                    {
                                        toReturn -= 0.075;
                                    }
                                    else if (i == 2 && j == 4)
                                    {
                                        toReturn -= 0.05;
                                    }
                                    else if (i == 5 && j == 4)
                                    {
                                        toReturn -= 0.05;
                                    }
                                }
                            }
                            else
                            {
                                if (totalNumPawns < 8)
                                {
                                    toReturn += j / 2.0;
                                }
                                else if (totalNumPawns > 13)
                                {
                                    if (i == 4 && j == 3)
                                    {
                                        toReturn += 0.075;
                                    }
                                    else if (i == 3 && j == 3)
                                    {
                                        toReturn += 0.075;
                                    }
                                    else if (i == 2 && j == 3)
                                    {
                                        toReturn += 0.05;
                                    }
                                    else if (i == 5 && j == 3)
                                    {
                                        toReturn += 0.05;
                                    }
                                }
                            }
                            break;
                        case "Knight":
                            if (inQuestion.isBlack)
                            {
                                if (totalNumPawns > 14)
                                {
                                    if (i == 2 && j == 2)
                                    {
                                        toReturn -= 0.075;
                                    }
                                    else if (i == 5 && j == 2)
                                    {
                                        toReturn -= 0.075;
                                    }
                                    else if (i == 3 && j == 1)
                                    {
                                        toReturn -= 0.05;
                                    }
                                    else if (i == 4 && j == 1)
                                    {
                                        toReturn -= 0.05;
                                    }
                                }
                            }
                            else
                            {
                                if (totalNumPawns > 14)
                                {
                                    if (i == 2 && j == 2)
                                    {
                                        toReturn += 0.075;
                                    }
                                    else if (i == 5 && j == 2)
                                    {
                                        toReturn += 0.075;
                                    }
                                    else if (i == 3 && j == 1)
                                    {
                                        toReturn += 0.05;
                                    }
                                    else if (i == 4 && j == 1)
                                    {
                                        toReturn += 0.05;
                                    }
                                }
                            }
                            break;
                        case "Bishop":
                            if (inQuestion.isBlack)
                            {
                                if(i == 7 || j == 7)
                                {
                                    toReturn += 0.075;
                                }
                            }
                            else
                            {
                                if (i == 7 || j == 7)
                                {
                                    toReturn -= 0.075;
                                }
                            }
                            break;
                        case "Rook":
                            break;
                        case "Queen":
                            break;
                    }
                }
            }
            toReturn += (whiteMaterial - blackMaterial);
            return toReturn;
        }
    }
}
