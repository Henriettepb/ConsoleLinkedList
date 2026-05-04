using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleLinkedList
{
    public static class ConsoleTegner
    {
        public static void TegnKasseMedForbindelse(string tegn, int x, int y, int xTil, int yTil)
        {
            if (xTil != 0 || yTil != 0)
            {
                int startX = x + 5;
                int startY = y + 1;
                int slutX = xTil;
                int slutY = yTil + 1;

                TegnStreg(startX, startY, slutX, slutY);
            }
            TegnKasse(x, y, tegn);
        }
        public static void TegnKasse(int x, int y, string indhold)
        {
            Console.SetCursorPosition(x, y);
            Console.Write("┌───┐");
            Console.SetCursorPosition(x, y + 1);
            Console.Write($"│ {indhold}│");
            Console.SetCursorPosition(x, y + 2);
            Console.Write("└───┘");
        }
        public static void TegnStreg(int x1, int y1, int x2, int y2)
        {
            if (y1 == y2)
            {
                for (int i = x1; i < x2; i++)
                {
                    Print(i, y1, "─");
                }
                return;
            }
            int midtX = x1 + (x2 - x1) / 2;
            for (int i = x1; i <= midtX; i++) { Print(i, y1, "─"); }
            int retning = y1 < y2 ? 1 : -1;
            Print(midtX, y1, y1 < y2 ? "┐" : "┘");
            for (int i = y1 + retning; i != y2; i += retning)
            {
                Print(midtX, i, "│");
            }
            Print(midtX, y2, y1 < y2 ? "└" : "┌");
            for (int i = midtX + 1; i < x2; i++) { Print(i, y2, "─"); }
        }

        private static void Print(int x, int y, string s)
        {
            if (x >= 0 && y >= 0)
            {
                Console.SetCursorPosition(x, y);
                Console.Write(s);
            }
        }

        
    }
}
