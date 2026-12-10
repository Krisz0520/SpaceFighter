
using System.Data.Common;

namespace SpaceFighter
{
    internal class Program
    {
        static int row = Console.WindowHeight - 1;
        static int column = Console.WindowWidth - 1;
        static char[,] space = new char[row, column];
        static char[] ship = new char[column];
        static void Main(string[] args)
        {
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
                Console.WriteLine(ship);
                Console.Clear();
            } while (teszt != 1);
        }
    }
}
