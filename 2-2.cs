using System;

namespace Task_2_2
{
    /// <summary>
    /// Вариант хода в игре «Камень, ножницы, бумага».
    /// </summary>
    internal enum Choice
    {
        /// <summary>
        /// Камень.
        /// </summary>
        Rock = 1,

        /// <summary>
        /// Ножницы.
        /// </summary>
        Scissors = 2,

        /// <summary>
        /// Бумага.
        /// </summary>
        Paper = 3
    }

    internal static class Program
    {
        /// <summary>
        /// Точка входа в программу.
        /// </summary>
        /// <param name="args">Список формальных параметров.</param>
        static void Main(string[] args)
        {
            Console.WriteLine($"{(int)Choice.Rock} - камень");
            Console.WriteLine($"{(int)Choice.Scissors} - ножницы");
            Console.WriteLine($"{(int)Choice.Paper} - бумага");

            int player1 = GetIntNumber("Игрок 1: ");
            if (player1 < (int)Choice.Rock || player1 > (int)Choice.Paper)
            {
                Console.WriteLine("Ошибка ввода");
                return;
            }

            int player2 = GetIntNumber("Игрок 2: ");
            if (player2 < (int)Choice.Rock || player2 > (int)Choice.Paper)
            {
                Console.WriteLine("Ошибка ввода");
                return;
            }

            PrintWinner((Choice)player1, (Choice)player2);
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
        /// Определяет и выводит победителя игры.
        /// </summary>
        /// <param name="player1">Выбор первого игрока.</param>
        /// <param name="player2">Выбор второго игрока.</param>
        static void PrintWinner(Choice player1, Choice player2)
        {
            if (player1 == player2)
            {
                Console.WriteLine("Ничья");
                return;
            }

            if ((player1 == Choice.Rock && player2 == Choice.Scissors) ||
                (player1 == Choice.Scissors && player2 == Choice.Paper) ||
                (player1 == Choice.Paper && player2 == Choice.Rock))
            {
                Console.WriteLine("Игрок 1");
            }
            else
            {
                Console.WriteLine("Игрок 2");
            }
        }
    }
}
