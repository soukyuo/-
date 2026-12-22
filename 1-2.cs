using System;

namespace Task_1_2
{
    internal static class Program
    {
        /// <summary>
        /// Точка входа в программу.
        /// </summary>
        /// <param name="args">Список формальных параметров.</param>
        static void Main(string[] args)
        {
            double a = GetNumber("Введите a = ");
            double b = GetNumber("Введите b = ");
            double c = GetNumber("Введите c = ");

            double average = GetAverage(a, b, c);

            Console.WriteLine($"a = {a}; b = {b}; c = {c}; average = {average}");
        }

        /// <summary>
        /// Получает число.
        /// </summary>
        /// <param name="message">Сообщение пользователю.</param>
        /// <returns>Число, введенное с клавиатуры.</returns>
        static double GetNumber(string message = "")
        {
            Console.Write(message);
            string input = Console.ReadLine();

            return double.Parse(input);
        }

        /// <summary>
        /// Получает среднее арифметическое трех чисел.
        /// </summary>
        /// <param name="a">Первое число.</param>
        /// <param name="b">Второе число.</param>
        /// <param name="c">Третье число.</param>
        /// <returns>Среднее арифметическое.</returns>
        static double GetAverage(double a, double b, double c)
        {
            return (a + b + c) / 3.0;
        }
    }
}
