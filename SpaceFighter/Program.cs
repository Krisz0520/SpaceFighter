
using System.Data.Common;
using System.Threading;

namespace SpaceFighter
{
    internal class Program
    {
        static int row = Console.WindowHeight - 2;
        static int column = Console.WindowWidth - 1;
        static char[,] space = new char[row, column];
        static char[,] prevSpace = new char[row, column];
        static char[] ship = new char[column];
        static char[] prevShip = new char[column];
        static void PrintSpace()
        {
            for (int i = 0; i < space.GetLength(0); i++)
            {
                for (int j = 0; j < space.GetLength(1); j++)
                {
                    if (space[i,j] != prevSpace[i,j])
                    {
                        Console.SetCursorPosition(j, i);
                        Console.Write(space[i,j]);
                        prevSpace[i, j] = space[i, j];
                    }
                }
            }
        }
        static void PrintBoard()
        {
            for (int i = ship.Length - 1; i >= 0; i--)
            {
                    if (ship[i] != prevShip[i])
                    {
                        Console.SetCursorPosition(i, Console.WindowHeight-1);
                        Console.Write(ship[i]);
                        prevShip[i] = ship[i];
                    }
            }
            
        }
        static void Spacefill()
        {
            for (int i = 0; i < space.GetLength(0); i++)
            {
                for (int j = 0; j < space.GetLength(1); j++)
                {
                    space[i, j] = 'V';
                }
            }
        }


        
        static void Main(string[] args)
        {
            Spacefill();
            Console.CursorVisible = false;
            int status = column / 2;
            int teszt = 0;
            do
            {

                for (int i = 0; i < column; i++)
                {
                    ship[i] = ' ';
                }
                ship[status] = 'A';
                while (Console.KeyAvailable)
                {
                    ConsoleKey keys = Console.ReadKey(true).Key;

                    if (keys == ConsoleKey.LeftArrow &&
                        status > 0)
                        status--;

                    if (keys == ConsoleKey.RightArrow &&
                        status < column - 1)
                        status++;
                }
                PrintSpace();
                PrintBoard();
                Thread.Sleep(10);

            } while (teszt != 1);
        }
    }
}
