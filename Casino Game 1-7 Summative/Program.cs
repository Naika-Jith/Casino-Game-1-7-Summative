using System;
using System.Threading;

namespace Casino_Game_1_7_Summative
{
    internal class Program
    {
        static Random rand = new Random();

        public static void Main()
        {
            Console.Title = "Casino Rock Paper Scissors";

            ShowIntro();

            int bank = 100;
            int wins = 0;
            int losses = 0;

            GameLoop(ref bank, ref wins, ref losses);

            EndGame(bank, wins, losses);
        }

        // ================= INTRO =================
        public static void ShowIntro()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;

            Console.WriteLine("===========================================");
            Console.WriteLine("        CASINO ROCK PAPER SCISSORS");
            Console.WriteLine("===========================================");
            Console.ResetColor();

            Console.WriteLine("\nWelcome.");
            Console.WriteLine("You start with $100.");
            Console.WriteLine("Win rounds to increase your money.");
            Console.WriteLine("Lose rounds... and your wallet suffers.");

            Console.WriteLine("\nRULES:");
            Console.WriteLine("Rock beats Scissors");
            Console.WriteLine("Scissors beats Paper");
            Console.WriteLine("Paper beats Rock");

            Console.WriteLine("\nCONTROLS:");
            Console.WriteLine("r = Rock | p = Paper | s = Scissors | q = Quit");

            Console.WriteLine("\nPress ENTER to continue...");
            Console.ReadLine();
        }

        // ================= GAME LOOP =================
        public static void GameLoop(ref int bank, ref int wins, ref int losses)
        {
            bool playing = true;

            while (playing && bank > 0)
            {
                Console.Clear();

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Bank: ${bank}");
                Console.ResetColor();

                if (bank < 20)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Warning: Your bank account is on life support.");
                    Console.ResetColor();
                }
                else if (bank > 150)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("You're actually winning... suspicious.");
                    Console.ResetColor();
                }

                Console.WriteLine("-----------------------------------");

                int bet = GetBet(bank);
                if (bet == -1) break;

                string userChoice = GetChoice();
                if (userChoice == "quit") break;

                string compChoice = GetComputerChoice();

                ShowDramaticReveal(compChoice);

                DetermineWinner(userChoice, compChoice, bet, ref bank, ref wins, ref losses);

                Console.WriteLine($"\nScore -> Wins: {wins} | Losses: {losses}");

                Console.WriteLine("\nPress ENTER for next round...");
                Console.ReadLine();
            }
        }

        // ================= BET =================
        public static int GetBet(int bank)
        {
            while (true)
            {
                Console.Write("Enter bet amount: $");
                string input = Console.ReadLine().ToLower();

                if (input == "q") return -1;

                if (int.TryParse(input, out int bet) && bet > 0 && bet <= bank)
                {
                    return bet;
                }

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Nice try. The casino does not accept imaginary money.");
                Console.ResetColor();
            }
        }

        // ================= PLAYER CHOICE =================
        public static string GetChoice()
        {
            while (true)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("\nChoose your weapon:");
                Console.ResetColor();

                Console.WriteLine("r = Rock");
                Console.WriteLine("p = Paper");
                Console.WriteLine("s = Scissors");

                Console.Write("Your choice: ");
                string input = Console.ReadLine().ToLower();

                if (input == "q") return "quit";
                if (input == "r") return "rock";
                if (input == "p") return "paper";
                if (input == "s") return "scissors";

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("That was not even close to a valid option.");
                Console.ResetColor();
            }
        }

        // ================= COMPUTER =================
        public static string GetComputerChoice()
        {
            int num = rand.Next(3);

            if (num == 0) return "rock";
            if (num == 1) return "paper";
            return "scissors";
        }

        // ================= DRAMA =================
        public static void ShowDramaticReveal(string compChoice)
        {
            Console.Write("\nComputer is thinking");
            for (int i = 0; i < 3; i++)
            {
                Thread.Sleep(400);
                Console.Write(".");
            }
            Console.WriteLine();

            Console.WriteLine($"Computer chose: {compChoice.ToUpper()}");
            Thread.Sleep(500);
        }

        // ================= WIN LOGIC =================
        public static void DetermineWinner(string user, string comp, int bet, ref int bank, ref int wins, ref int losses)
        {
            if (user == comp)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\nTie. Your money survives... for now.");
                Console.ResetColor();
                return;
            }

            bool win =
                (user == "rock" && comp == "scissors") ||
                (user == "scissors" && comp == "paper") ||
                (user == "paper" && comp == "rock");

            if (win)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\nYou win. The casino is disappointed.");
                Console.ResetColor();

                ShowWinArt();

                string[] winLines =
                {
                  "The computer is reconsidering its existence.",
                  "You actually pulled that off.",
                  "That win looked personal.",
                  "Skill? Luck? We may never know.",
                  "The casino is starting to get nervous.",
                  "You’re on a suspicious streak right now.",
                  "That was clean. Too clean.",
                  "The computer did not see that coming. Neither did you."
                };

                Console.WriteLine(winLines[rand.Next(winLines.Length)]);

                int bonus = rand.Next(0, 2);
                if (bonus == 1)
                {
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("Bonus payout activated. Extra money.");
                    Console.ResetColor();
                    bank += bet * 2;
                }
                else
                {
                    bank += bet;
                }

                wins++;
                Console.Beep();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nYou lose. The casino thanks you for your donation.");
                Console.WriteLine("Your money has been safely transferred to someone richer.");
                Console.ResetColor();

                ShowLoseArt();

                string[] loseLines =
                {
                "That was a bold strategy. Unfortunately, it was also terrible.",
                "The computer would like to thank you for your donation.",
                "I’m not saying that was bad… but it was definitely bad.",
                "You just lost to a random number generator.",
                "Even the computer felt bad for that one.",
                "That move will be studied for all the wrong reasons.",
                "You had a 33% chance... and still missed.",
                "That was not your moment.",
                "Confidence was high. Results were low.",
                "If losing was the goal, you nailed it."
                };
                Console.WriteLine(loseLines[rand.Next(loseLines.Length)]);

                bank -= bet;
                losses++;

                Console.Beep(200, 500);
            }
        }

        // ================= ASCII WIN =================
        public static void ShowWinArt()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(@"
████████████████████████████████████████
██████████████▀▀▀▀▀▀███████████████████
██████████▀▀            ▀▀█████████████
████████▀    ▄▄▄    ▄▄▄    ▀███████████
███████     ████    ████     ██████████
███████      ▀▀      ▀▀      ██████████
████████   ▄────────────▄   ███████████
████████   ▀────────────▀   ███████████
█████████      ▀▄▄▄▄▀      ████████████
██████████                █████████████
████████████▄▄▄▄▄▄▄▄▄▄▄▄██████████████

        YOU TOOK THEIR MONEY
         
");
            Console.ResetColor();
        }

        // ================= ASCII LOSE =================
        public static void ShowLoseArt()
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine(@"
██████████████████████████████████████
████████████▀▀▀▀▀▀▀▀▀▀▀██████████████
█████████▀                ▀██████████
███████▀   ▄▄        ▄▄     ▀████████
███████   ████      ████     ████████
███████    ▀▀   ▄▄   ▀▀      ████████
████████       ████         █████████
████████    ▄────────▄      █████████
████████    ▀────────▀      █████████
█████████                  ██████████
██████████▄▄▄▄▄▄▄▄▄▄▄▄▄▄████████████
    

   YOUR BANK ACCOUNT HAS DIED
        PRESS F TO RESPECT
");
            Console.ResetColor();
        }

        // ================= END =================
        public static void EndGame(int bank, int wins, int losses)
        {
            Console.Clear();
            Console.WriteLine("===================================");

            if (bank <= 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("You ran out of money.");
                Console.WriteLine("The casino wins.");
                Console.WriteLine("Maybe gambling was not the best career choice.");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("You left the table.");
                Console.WriteLine("You escaped. The casino will remember you.");
            }

            Console.ResetColor();

            Console.WriteLine($"\nFinal Bank: ${bank}");
            Console.WriteLine($"Wins: {wins} | Losses: {losses}");

            Console.WriteLine("\nThank you for playing.");
            Console.WriteLine("===================================");
        }
    }
}