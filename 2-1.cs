using System;

namespace Task_2_1
{
    /// <summary>
    /// Способ вычисления площади треугольника.
    /// </summary>
    internal enum Formula
    {
        /// <summary>
        /// Способ не выбран (значение по умолчанию).
        /// </summary>
        None = 0,

        /// <summary>
        /// По трём сторонам (формула Герона).
        /// </summary>
        Heron = 1,

        /// <summary>
        /// По двум сторонам и углу между ними.
        /// </summary>
        TwoSidesAndAngle = 2
    }

    internal static class Program
    {
        /// <summary>
        /// Точка входа в программу.
        /// </summary>
        /// <param name="args">Список формальных параметров.</param>
        static void Main(string[] args)
        {
            Console.WriteLine($"{(int)Formula.Heron} - по трём сторонам (формула Герона)");
            Console.WriteLine($"{(int)Formula.TwoSidesAndAngle} - по двум сторонам и углу между ними");

            Formula formula = GetFormula("Введите номер способа: ");

            if (formula == Formula.Heron)
            {
                double a = GetNumber("Введите сторону a = ");
                double b = GetNumber("Введите сторону b = ");
                double c = GetNumber("Введите сторону c = ");

                if (a + b <= c || a + c <= b || b + c <= a)
                {
                    Console.WriteLine("Ошибка: треугольник с такими сторонами не существует.");
                    return;
                }

                double area = GetHeronArea(a, b, c);
                Console.WriteLine($"a = {a}; b = {b}; c = {c}; S = {area}");
            }
            else
            {
                double a = GetNumber("Введите сторону a = ");
                double b = GetNumber("Введите сторону b = ");
                double angle = GetAngle("Введите угол между сторонами (в градусах) = ");

                double area = GetSideAngleArea(a, b, angle);
                Console.WriteLine($"a = {a}; b = {b}; angle = {angle}; S = {area}");
            }
        }

        /// <summary>
        /// Получает выбранный способ расчёта.
        /// </summary>
        /// <param name="message">Сообщение пользователю.</param>
        /// <returns>Выбранный способ расчёта.</returns>
        static Formula GetFormula(string message)
        {
            while (true)
            {
                int number = GetIntNumber(message);

                if (number == (int)Formula.Heron)
                {
                    return Formula.Heron;
                }

                if (number == (int)Formula.TwoSidesAndAngle)
                {
                    return Formula.TwoSidesAndAngle;
                }

                Console.WriteLine($"Ошибка: введите {(int)Formula.Heron} или {(int)Formula.TwoSidesAndAngle}.");
            }
        }

        /// <summary>
        /// Получает положительное вещественное число.
        /// </summary>
        /// <param name="message">Сообщение пользователю.</param>
        /// <returns>Положительное число, введенное с клавиатуры.</returns>
        static double GetNumber(string message = "")
        {
            while (true)
            {
                Console.Write(message);
                string input = Console.ReadLine();

                double number;
                if (double.TryParse(input, out number) && number > 0)
                {
                    return number;
                }

                Console.WriteLine("Ошибка: введите положительное число.");
            }
        }

        /// <summary>
        /// Получает угол треугольника в градусах (от 0 до 180 не включительно).
        /// </summary>
        /// <param name="message">Сообщение пользователю.</param>
        /// <returns>Угол в градусах.</returns>
        static double GetAngle(string message = "")
        {
            while (true)
            {
                Console.Write(message);
                string input = Console.ReadLine();

                double angle;
                if (double.TryParse(input, out angle) && angle > 0 && angle < 180)
                {
                    return angle;
                }

                Console.WriteLine("Ошибка: введите угол больше 0 и меньше 180 градусов.");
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
        /// Вычисляет площадь треугольника по формуле Герона.
        /// </summary>
        /// <param name="a">Первая сторона.</param>
        /// <param name="b">Вторая сторона.</param>
        /// <param name="c">Третья сторона.</param>
        /// <returns>Площадь треугольника.</returns>
        static double GetHeronArea(double a, double b, double c)
        {
            double p = (a + b + c) / 2.0;
            return Math.Sqrt(p * (p - a) * (p - b) * (p - c));
        }

        /// <summary>
        /// Вычисляет площадь треугольника по двум сторонам и углу между ними.
        /// </summary>
        /// <param name="a">Первая сторона.</param>
        /// <param name="b">Вторая сторона.</param>
        /// <param name="angle">Угол между сторонами в градусах.</param>
        /// <returns>Площадь треугольника.</returns>
        static double GetSideAngleArea(double a, double b, double angle)
        {
            return 0.5 * a * b * Math.Sin(angle * Math.PI / 180.0);
        }
    }
}
