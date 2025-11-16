using System;

namespace GuessNumberGame
{
    internal class Program
    {
        static void returnGame(ref int attempts, int maxAttempts, ref int magicNumber, Random random) {

            Console.WriteLine("If you want to continue the game, press 1, otherwise press any key.");
            string? input = Console.ReadLine();
            if (input == "1") {
                Console.Clear();
                attempts = maxAttempts;
                magicNumber = random.Next(1, 101);
            }
        }
        static void Main(string[] args)
        {
            Random random = new Random();
            int magicNumber = random.Next(1, 101);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Welcome to guess number game");
            Console.ResetColor();

            int attempts = 6;
            int maxAttempts = attempts;
            while (attempts >= 1) {
                Console.Write("Enter x: ");
                int x;
                try {
                    x = int.Parse(Console.ReadLine());
                }
                catch (FormatException) {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("Please enter a valid number.");
                    Console.ResetColor();
                    continue;

                }
                if (x == magicNumber) {
                    Console.ForegroundColor = ConsoleColor.Magenta;
                    if (attempts == maxAttempts)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("Incredible! You guessed the number on your first try!");
                        Console.ResetColor();

                        Console.WriteLine("If you want to continue the game, press 1, otherwise press any key.");
                        returnGame(ref attempts, maxAttempts, ref magicNumber, random);
                        if (attempts == 0) break;
                        continue;
                    }
                    Console.WriteLine("Congrats, you guessed the number");
                    Console.WriteLine($"You guessed the number in {maxAttempts - attempts + 1} tries.");
                    Console.ResetColor();

                    returnGame(ref attempts, maxAttempts, ref magicNumber, random);
                    if (attempts == 0) break;
                    continue;

                }
                if (x < magicNumber) {
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("The magic number is higher");
                    Console.ResetColor();
                }
                else {
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("The magic number is lower");
                    Console.ResetColor();
                }
                if (x < 1 || x > 100) {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("Please enter a number between 1 and 100.");
                    Console.ResetColor();
                }

                attempts--;

                if (attempts == 0) {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Game over");
                    Console.ResetColor();
                    Console.WriteLine($"The magic number was: {magicNumber}");
                    Console.ResetColor();

                    returnGame(ref attempts, maxAttempts, ref magicNumber, random);
                    if (attempts == 0) break;
                    continue;
                }
                Console.ForegroundColor = ConsoleColor.DarkBlue;
                Console.WriteLine($"Try again... (attempts: {attempts})");
                Console.ResetColor();
            }

        }
    }
}
