using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessDramaEngine
{
    public class Client
    {
        public static void Main(String[] args)
        {
            Position cannonPosition = new Position();
            cannonPosition.SetAllPiecesPositions();
            Console.WriteLine(cannonPosition.toString());
            Engine bot = new Engine();
            while (!cannonPosition.closed)
            {
                if (cannonPosition.blackToPlay)
                {
                    Console.WriteLine("Black to Play");
                }
                else
                {
                    Console.WriteLine("White to Play");
                }
                String result = Console.ReadLine();
                Move nextMove = null;
                while (!cannonPosition.blackToPlay)
                {
                    try
                    {
                        nextMove = tryCreateMove(result, cannonPosition);
                        cannonPosition.makeMove(nextMove); //Marked for change
                    }
                    catch (ArgumentException ex)
                    {
                        Console.WriteLine(ex.Message);
                        if (cannonPosition.blackToPlay)
                        {
                            Console.WriteLine("Black to Play");
                        }
                        else
                        {
                            Console.WriteLine("White to Play");
                        }
                        result = Console.ReadLine();
                        nextMove = tryCreateMove(result, cannonPosition);
                        if (cannonPosition.closed)
                        {
                            return;
                        }
                    }
                }
                if (cannonPosition.closed)
                {
                    break;
                }
                Console.WriteLine(cannonPosition.toString());
                Move toMake = bot.findBestMove(cannonPosition, 2);
                try
                {
                    cannonPosition.makeMove(toMake); //Marked for change
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine("It doesn't work" + toMake.toNotation());
                    Console.ReadLine();
                }
                Console.WriteLine(cannonPosition.toString());
            }
            Console.WriteLine("Game Over");
        }

        public static Move tryCreateMove(String Notation, Position pos)
        {
            if (Notation == "O-O" || Notation == "O-O-O")
            {
                return new CastleMove(Notation, pos);
            }
            if (Notation.IndexOf("=") != -1)
            {
                return new PromotionMove(Notation, pos);
            }
            return new Move(Notation, pos);
        }
    }
}
