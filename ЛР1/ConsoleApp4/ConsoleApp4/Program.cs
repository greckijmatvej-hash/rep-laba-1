using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    internal class Program
    {
    static void Main() // Главный метод — точка входа в программу
        {
            Console.Write("Введите номер карты (от 6 до 14): "); // Просим пользователя ввести номер карты
            int k = int.Parse(Console.ReadLine()); // Считываем ввод с консоли и преобразуем его в целое число

            string name; // Переменная для хранения названия карты

            // Используем оператор switch — он удобен, когда есть фиксированный набор значений
            switch (k)
            {
                case 6: // Если k = 6
                    name = "шестерка"; // Присваиваем соответствующее название
                    break; // Выходим из switch

                case 7:
                    name = "семерка";
                    break;

                case 8:
                    name = "восьмерка";
                    break;

                case 9:
                    name = "девятка";
                    break;

                case 10:
                    name = "десятка";
                    break;

                case 11:
                    name = "валет";
                    break;

                case 12:
                    name = "дама";
                    break;

                case 13:
                    name = "король";
                    break;

                case 14:
                    name = "туз";
                    break;

                default: // Если введено число вне диапазона 6–14
                    name = "некорректный номер карты"; // Сообщаем об ошибке
                    break;
            }

            Console.WriteLine($"Достоинство карты: {name}"); // Выводим результат пользователю
        }
    }
}
