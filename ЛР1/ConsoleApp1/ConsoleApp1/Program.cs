using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    class Program
    {
        static void Main() // Главный метод Main, с которого начинается выполнение программы.
        {
            Console.Write("x= "); // Вывод приглашения пользователю ввести значение x.
            double x = double.Parse(Console.ReadLine()); // Считывание строки из консоли и преобразование её в число типа double.

            // Проверка: если x равен 0 или находится в интервале (-1; 0), то функция не определена.
            if (x == 0 || x > -1 &&  x < 1)
            {
                Console.WriteLine("Функция не определена"); // Сообщение об ошибке — функция не определена для этих значений x.
            }
            else // В остальных случаях — вычисление значения функции.
            {
                // Вычисление значения функции: y = √(x² - 1)
                double y = Math.Sqrt(Math.Pow(x, 2) - 1);

                // Вывод результата с форматированием: x и y отображаются с двумя знаками после запятой.
                Console.WriteLine("y({0:f2})={1:f2}", x, y);
            }
        }
    }
}
