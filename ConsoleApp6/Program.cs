using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.Write("Enter your nickname: ");
        string nick = Console.ReadLine();
        Console.WriteLine($"Welcome, {nick}!");

        Console.WriteLine("Select level");
        Console.WriteLine("1: Easy (1-100)");
        Console.WriteLine("2: Medium (1-1,000)");
        Console.WriteLine("3: Hard (1-10,000)");
        Console.WriteLine("4: Very Hard (1-100,000)");
        Console.WriteLine("5: Extreme (1-1,000,000)");
        Console.WriteLine("6: Insane (1-10,000,000)");
        Console.WriteLine("7: Impossible (1-100,000,000)");
        Console.WriteLine("8: Godlike (1-1,000,000,000)");

        string level = Console.ReadLine();
        int max = level switch
        {
            "1" => 100,
            "2" => 1000,
            "3" => 10000,
            "4" => 100000,
            "5" => 1000000,
            "6" => 10000000,
            "7" => 100000000,
            "8" => 1000000000,
            _ => 100
        };

        WriteLog($"{nick} has started the game session.");
        Console.WriteLine("1: CPU guess the number game");
        Console.WriteLine("2: User guess the number game");
        Console.WriteLine("3: Mixed game");
        Console.WriteLine("4: Multiplayer (choose number of players)");
        Console.Write("Select the game you want to play (1-4): ");

        switch (Console.ReadLine())
        {
            case "1":
                CpuGuessTheNumberGame(nick, max);
                break;
            case "2":
                UserGuessTheNumberGame(nick, max);
                break;
            case "3":
                CpuGuessTheNumberGame(nick, max);
                UserGuessTheNumberGame(nick, max);
                break;
            case "4":
                MultiplayerUserGuessGame(max);
                break;
            default:
                Console.WriteLine("Invalid option. Please select 1-4.");
                break;
        }
    }

    static void CpuGuessTheNumberGame(string nick, int max)
    {
        Console.WriteLine($"Think of a number between 1 and {max}. I will try to guess it.");
        int lowerBound = 1;
        int upperBound = max;
        int attempts = 0;

        while (true)
        {
            attempts++;
            int guess = (lowerBound + upperBound) / 2;
            Console.Write($"Is your number {guess}? (h = higher, l = lower, c = correct): ");
            string response = Console.ReadLine().ToLower();

            if (response == "c")
            {
                Console.Beep();
                Console.WriteLine($"Yay! I guessed your number in {attempts} attempts.");
                EndGame(nick, "CPU guess the number game", attempts);
                RecordGameResult(nick, "CPU guess the number game", attempts);
                break;
            }
            else if (response == "l")
            {
                upperBound = guess - 1;
            }
            else if (response == "h")
            {
                lowerBound = guess + 1;
            }
            else
            {
                Console.WriteLine("Invalid input. Please respond with 'h', 'l', or 'c'.");
                attempts--;
            }

            if (lowerBound > upperBound)
            {
                Console.WriteLine("Contradiction detected in responses. Restarting game.");
                break;
            }
        }
    }

    static void UserGuessTheNumberGame(string nick, int max)
    {
        Random rand = new Random();
        int numberToGuess = rand.Next(1, max + 1);
        int attempts = 0;

        Console.WriteLine($"I have selected a number between 1 and {max}. Try to guess it!");

        while (true)
        {
            attempts++;
            Console.Write("Enter your guess: ");
            if (int.TryParse(Console.ReadLine(), out int userGuess))
            {
                if (userGuess < 1 || userGuess > max)
                {
                    Console.WriteLine($"Please guess a number within 1 to {max}.");
                    attempts--;
                    continue;
                }

                if (userGuess < numberToGuess)
                {
                    Console.WriteLine("Too low!");
                }
                else if (userGuess > numberToGuess)
                {
                    Console.WriteLine("Too high!");
                }
                else
                {
                    Console.Beep();
                    Console.WriteLine($"Congratulations! You guessed {numberToGuess} in {attempts} attempts.");
                    EndGame(nick, "User guess the number game", attempts);
                    RecordGameResult(nick, "User guess the number game", attempts);
                    break;
                }
            }
            else
            {
                Console.WriteLine("Invalid input. Enter a number.");
                attempts--;
            }
        }
    }

    static void MultiplayerUserGuessGame(int max)
    {
        Console.Write("Enter number of players: ");
        int playerCount = int.Parse(Console.ReadLine());

        List<string> players = new List<string>();
        for (int i = 1; i <= playerCount; i++)
        {
            Console.Write($"Enter Player {i} nickname: ");
            players.Add(Console.ReadLine());
        }

        Random rand = new Random();
        int numberToGuess = rand.Next(1, max + 1);
        int attempts = 0;
        int currentIndex = 0;

        Console.WriteLine($"I have selected a number between 1 and {max}. Players take turns guessing!");

        while (true)
        {
            string currentPlayer = players[currentIndex];
            attempts++;
            Console.Write($"{currentPlayer}, enter your guess: ");
            if (int.TryParse(Console.ReadLine(), out int guess))
            {
                if (guess < numberToGuess)
                {
                    Console.WriteLine("Too low!");
                }
                else if (guess > numberToGuess)
                {
                    Console.WriteLine("Too high!");
                }
                else
                {
                    Console.Beep();
                    Console.WriteLine($"🎉 {currentPlayer} wins! The number was {numberToGuess}. Attempts: {attempts}");
                    EndGame(currentPlayer, "Multiplayer game", attempts);
                    RecordGameResult(currentPlayer, "Multiplayer game", attempts);
                    break;
                }
            }
            else
            {
                Console.WriteLine("Invalid input. Try again.");
                attempts--;
            }

            // Move to next player
            currentIndex = (currentIndex + 1) % players.Count;
        }
    }

    static void WriteLog(string message)
    {
        string logMessage = $"{DateTime.Now}: {message}{Environment.NewLine}";
        System.IO.File.AppendAllText("game_log.txt", logMessage);
    }

    static void EndGame(string nick, string gameType, int attempts)
    {
        string message = $"{nick} finished the {gameType} in {attempts} attempts.";
        Console.WriteLine(message);
        WriteLog(message);
    }

    static void RecordGameResult(string nick, string gameType, int attempts)
    {
        string result = $"{DateTime.Now}: {nick} completed the {gameType} in {attempts} attempts.{Environment.NewLine}";
        System.IO.File.AppendAllText("game_results.txt", result);
    }
}
