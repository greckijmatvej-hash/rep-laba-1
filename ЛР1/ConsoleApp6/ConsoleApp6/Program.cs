using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp6
{
    internal class Program
    {
        static void Main()
        {
            int n = 5;

            for (int i = 1; i <= n; i++) // Внешний цикл — по строкам от 1 до n
            {
                for (int j = 1; j <= i; j++) // Внутренний цикл — печатает число i j раз
                {
                    Console.Write(i + " "); // Выводим число i с пробелом
                }
                Console.WriteLine(); // Переход на новую строку после каждой строки
            }
        }
    }
}
