using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    internal class Program
    {
        static void Main() // Главный метод — точка входа
        {
            Console.Write("Введите A: "); // Запрос значения A
            int a = int.Parse(Console.ReadLine()); // Считываем строку и преобразуем в целое число

            Console.Write("Введите B: "); // Запрос значения B
            int b = int.Parse(Console.ReadLine()); // Считываем строку и преобразуем в целое число

            if (a > b) // Проверка: A должно быть меньше или равно B
            {
                Console.WriteLine("Ошибка: A должно быть меньше или равно B."); // Сообщение об ошибке
                return; // Прерываем выполнение программы
            }

            Console.WriteLine("Числа, оканчивающиеся на чётную цифру:"); // Заголовок перед выводом

            for (int i = a; i <= b; i++) // Цикл от a до b включительно
            {
                if (i % 2 == 0 && i != 0) // Проверяем, чётная ли последняя цифра
                {
                    Console.WriteLine(i); // Если да — выводим число
                }
            }

        }
    }
}
