using System;

namespace Task_1_3
{
    internal static class Program
    {
        /// <summary>
        /// Точка входа в программу.
        /// </summary>
        /// <param name="args">Список формальных параметров.</param>
        static void Main(string[] args)
        {
            double teplo= GetNumber("Введите удельная теплоёмкость = ");
            double massa = GetNumber("Введите масса = ");
            double temperatura1 = GetNumber("Введите температура1 = ");
            double temperatura2 = GetNumber("Введите температура2 = ");

            double q = GetHeat(teplo, massa, temperatura1, temperatura2);

            Console.WriteLine($"удельная теплоёмкость = {teplo}; масса = {massa}; температура1 = {temperatura1}; температура2 = {temperatura2}; количество теплоты = {q}");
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
        /// Получает количество теплоты для нагревания вещества.
        /// </summary>
        /// <param name="teplo">Удельная теплоёмкость вещества, Дж/(кг*К).</param>
        /// <param name="massa">Масса вещества, кг.</param>
        /// <param name="temperatura1">Начальная температура, °C.</param>
        /// <param name="temperatura2">Конечная температура, °C.</param>
        /// <returns>Количество теплоты, Дж.</returns>
        static double GetHeat(double teplo, double massa, double temperatura1, double temperatura2)
        {
            return teplo * massa * (temperatura2 - temperatura1);
        }
    }
}
