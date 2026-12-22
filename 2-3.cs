using System;

namespace Task_2_3
{
    internal static class Program
    {
        /// <summary>
        /// Точка входа в программу.
        /// </summary>
        /// <param name="args">Список формальных параметров.</param>
        static void Main(string[] args)
        {
            int day = GetIntNumber("Введите день = ");
            int month = GetIntNumber("Введите месяц = ");
            int year = GetIntNumber("Введите год = ");

            if (IsValidDate(day, month, year))
            {
                Console.WriteLine($"Дата {day}.{month}.{year} корректна.");
            }
            else
            {
                Console.WriteLine($"Дата {day}.{month}.{year} некорректна.");
            }
        }

        /// <summary>
        /// Получает целое число.
        /// </summary>
        /// <param name="message">Сообщение пользователю.</param>
        /// <returns>Целое число, введенное с клавиатуры.</returns>
        static int GetIntNumber(string message = "")
        {
            while (true)
            {
                Console.Write(message);
                string input = Console.ReadLine();

                int number;
                if (int.TryParse(input, out number))
                {
                    return number;
                }

                Console.WriteLine("Ошибка: введите целое число.");
            }
        }

        /// <summary>
        /// Проверяет, является ли год високосным.
        /// </summary>
        /// <param name="year">Год.</param>
        /// <returns>true, если год високосный; иначе false.</returns>
        static bool IsLeapYear(int year)
        {
            return (year % 4 == 0 && year % 100 != 0) || (year % 400 == 0);
        }

        /// <summary>
        /// Возвращает количество дней в указанном месяце и году.
        /// </summary>
        /// <param name="month">Номер месяца.</param>
        /// <param name="year">Год.</param>
        /// <returns>Количество дней в месяце.</returns>
        static int GetDaysInMonth(int month, int year)
        {
            switch (month)
            {
                case 1:
                case 3:
                case 5:
                case 7:
                case 8:
                case 10:
                case 12:
                    return 31;

                case 4:
                case 6:
                case 9:
                case 11:
                    return 30;

                case 2:
                    if (IsLeapYear(year))
                    {
                        return 29;
                    }
                    else
                    {
                        return 28;
                    }

                default:
                    return 0;
            }
        }

        /// <summary>
        /// Проверяет корректность даты.
        /// </summary>
        /// <param name="day">День.</param>
        /// <param name="month">Месяц.</param>
        /// <param name="year">Год.</param>
        /// <returns>true, если дата корректна; иначе false.</returns>
        static bool IsValidDate(int day, int month, int year)
        {
            if (year < 1 || month < 1 || month > 12 || day < 1)
            {
                return false;
            }

            int maxDays = GetDaysInMonth(month, year);
            return day <= maxDays;
        }
    }
}
