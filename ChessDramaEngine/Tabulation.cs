using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessDramaEngine
{
    public class Tabulation
    {
        const int NUM_SQUARES = 64;
        const int NUM_PIECES = 12;
        const int CASTLING_POSSIBILITIES = 4;
        const int EM_PASSANT_FILES = 8;
        static ulong[] lookupNums = new ulong[(NUM_PIECES * NUM_SQUARES) + CASTLING_POSSIBILITIES + EM_PASSANT_FILES + 1];
            //Numbers 0-767 refer to piece positions
                //0-63 refers to white pawn on sqares a1 through h8 in file-row order,
                //followed by the white knight, white bishop, white rook, ..., black king 
            //Numbers 768-771 refer to castling rights
            //Numbers 772-779 refer to possible em-passant files
            //Number 780 represents black to move
        public static ulong[] assignNums()
        {
            Random rand = new Random();
            HashSet<ulong> usedNums = new HashSet<ulong>();
            for(int i = 0; i < (NUM_PIECES * NUM_SQUARES) + CASTLING_POSSIBILITIES + EM_PASSANT_FILES + 1; i++)
            {
                ulong toAdd = (ulong)rand.NextInt64();
                while (usedNums.Contains(toAdd))
                {
                    toAdd = (ulong)rand.NextInt64();
                }
                lookupNums[i] = toAdd;
            }
            return lookupNums;
        }
        public static ulong Hash(Position toHash)
        {
            ulong toReturn = 0;
            for(int i = 0; i < 8; i++)
            {
                for(int j = 0; j < 8; j++)
                {
                    int toXORwith = 0;
                    Piece at = toHash.GetAt(i, j);
                    if(!at.isBlack)
                    {
                        toXORwith = 384;
                    }
                    switch (at.getPieceType())
                    {
                        case "Knight":
                            toXORwith += 64;
                            break;
                        case "Bishop":
                            toXORwith += 128;
                            break;
                        case "Rook":
                            toXORwith += 192;
                            break;
                        case "Queen":
                            toXORwith += 256;
                            break;
                        case "King":
                            toXORwith += 320;
                            break;
                    }
                    toXORwith += (j * 8);
                    toXORwith += i;
                    toReturn = toReturn ^ lookupNums[toXORwith];
                }
            }
            return toReturn;
        }
    }
}
