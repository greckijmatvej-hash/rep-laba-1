using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp7
{
    internal class Program
    {
        static void Main() // Главный метод — точка входа в программу
        {
            // Ввод начального значения диапазона x
            Console.Write("Введите с (начало диапазона): ");
            double c = double.Parse(Console.ReadLine()); // Считываем строку, преобразуем в число и сохраняем в переменную a

            // Ввод конечного значения диапазона x
            Console.Write("Введите b (конец диапазона): ");
            double b = double.Parse(Console.ReadLine()); // Аналогично — сохраняем в переменную b

            // Ввод порогового значения c, относительно которого определяется функция y
            Console.Write("Введите a (порог функции): ");
            double a = double.Parse(Console.ReadLine()); // Сохраняем в переменную c

            // Ввод шага h — с каким интервалом будем двигаться по диапазону
            Console.Write("Введите шаг h: ");
            double h = double.Parse(Console.ReadLine()); // Сохраняем в переменную h

            // Вывод верхней рамки таблицы
            Console.WriteLine("\n┌────────────┬────────────┐");

            // Вывод заголовков столбцов: x и y
            Console.WriteLine("│     x      │     y      │");

            // Разделитель между заголовками и данными
            Console.WriteLine("├────────────┼────────────┤");

            // Цикл: перебираем значения x от a до b включительно с шагом h
            for (double x = c; x <= b; x += h)
            {
                double y; // Объявляем переменную y — сюда запишем результат вычислений

                // Условие: если x меньше порога c, то y = 0
                if (x < a)
                    y = 0;

                // Если x больше порога c, то вычисляем по формуле: (x - c) / (x + c)
                else if (x > a)
                    y = (x - a) / (x + a);

                // Если x равен c, то y = 1
                else
                    y = 1;

                // Вывод строки таблицы: значения x и y, округлённые до двух знаков после запятой
                Console.WriteLine($"│ {x,10:F2} │ {y,10:F2} │");
            }

            // Вывод нижней рамки таблицы
            Console.WriteLine("└────────────┴────────────┘");
        }
    }
}
