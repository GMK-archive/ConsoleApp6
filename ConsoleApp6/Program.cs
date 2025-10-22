Console.Write("Enter your nickname: ");
string nick = Console.ReadLine();
Console.WriteLine($"Welcome, {nick}!");
Console.WriteLine("Select level");
Console.WriteLine("1: Easy (1-100)");
Console.WriteLine("2: Medium (1-1000)");
Console.WriteLine("3: Hard (1-1000)");
Console.WriteLine("4: Very Hard (1-10,000)");
Console.WriteLine("5: Extreme (1-100,000)");
Console.WriteLine("6: Insane (1-1,000,000)");
Console.WriteLine("7: Impossible (1-10,000,000)");
Console.WriteLine("8: Godlike (1-100,000,000)");
Console.WriteLine("9: Legendary (1-1,000,000,000)");
Console.WriteLine("Each higher will go for 100 * 10 ^ x");
string level = Console.ReadLine();
int max = level switch
{
    "1" => 100,
    "2" => 1000,
    "3" => 1000,
    "4" => 10000,
    "5" => 100000,
    "6" => 1000000,
    "7" => 10000000,
    "8" => 100000000,
    "9" => 1000000000,
    _ => 100
};

WriteLog($"{nick} has started the game session.");
Console.WriteLine("1: CPU gues the number game");
Console.WriteLine("2: User gues the number game");
Console.WriteLine("3: Mixed game");
Console.WriteLine("In the CPU guess the number game, you think of a number between 1 and 100, and the computer tries to guess it.");
Console.Write("Select the game you want to play (1 or 2): ");
switch (Console.ReadLine())
{
    case "1":
        CpuGuesTheNumberGame();
        WriteLog($"{nick} finished the CPU guess the number game.");
        break;
    case "2":
        UserGuesTheNumberGame();
        WriteLog($"{nick} finished the User guess the number game.");
        break;
          case "3":
              CpuGuesTheNumberGame();
                UserGuesTheNumberGame();
                WriteLog($"{nick} finished the Mixed game.");
                break;
    default:
        Console.WriteLine("Invalid option. Please select 1 or 2.");
        WriteLog($"{nick} selected an invalid game option.");
        break;
}

void CpuGuesTheNumberGame()
{
    Console.WriteLine("Think of a number between 1 and 100 (inclusive). I will try to guess it.");
    WriteLog($"{nick} started a CPU guess the number game.");
    int lowerBound = 1;
    int upperBound = max;
    int attempts = 0;
    while (true)
    {
        WriteLog($"{nick} is thinking of a number between {lowerBound} and {upperBound}.");
        attempts++;
        int guess = (lowerBound + upperBound) / 2;
        Console.Write($"Is your number {guess}? (h/l/c): ");
        string response = Console.ReadLine().ToLower();
        if (response == "c")
        {
            Console.Beep();
            Console.WriteLine($"Yay! I guessed your number in {attempts} attempts.");
            EndGame("CPU guess the number game", attempts);
            RecordGameResult("CPU guess the number game", attempts);
            break;
        }
        else if (response == "l")
        {
            upperBound = guess - 1;
            WriteLog($"{nick} indicated the guess {guess} was too high.");
        }
        else if (response == "h")
        {
            lowerBound = guess + 1;
            WriteLog($"{nick} indicated the guess {guess} was too low.");
        }
        else
        {
            Console.WriteLine("Invalid input. Please respond with 'h', 'l', or 'c'.");
            attempts--; // Invalid attempt doesn't count
        }
        if (lowerBound > upperBound)
        {
            
            Console.WriteLine("Hmm, it seems there's a contradiction in your responses. Let's start over.");
            WriteLog($"{nick} provided inconsistent responses in CPU guess the number game.");
            break;
        }
    }
    

}
void UserGuesTheNumberGame()
{
    WriteLog($"{nick} started a User guess the number game.");
    Random rand = new Random();
    int numberToGuess = rand.Next(1, max + 1);
    int attempts = 0;
    Console.WriteLine("I have selected a number between 1 and 100 (inclusive). Try to guess it!");
    while (true)
    {
        attempts++;
        Console.Write("Enter your guess: ");
        if (int.TryParse(Console.ReadLine(), out int userGuess))
        {
            if (userGuess < 1 || userGuess > max)
            {
                Console.WriteLine("Please guess a number within the range of 1 to 100.");
                WriteLog($"{nick} guessed an out-of-range number: {userGuess}.");
                attempts--; // Invalid attempt doesn't count
                continue;
            }
            if (userGuess < numberToGuess)
            {
                Console.WriteLine("Too low! Try again.");
                WriteLog($"{nick} guessed {userGuess}, which was too low.");
            }
            else if (userGuess > numberToGuess)
            {
                Console.WriteLine("Too high! Try again.");
                WriteLog($"{nick} guessed {userGuess}, which was too high.");
            }
            else
            {
                Console.Beep();
                Console.WriteLine($"Congratulations! You guessed the number {numberToGuess} in {attempts} attempts.");
                EndGame("User guess the number game", attempts);
                RecordGameResult("User guess the number game", attempts);
                break;
            }
        }
        else
        {
            Console.WriteLine("Invalid input. Please enter a valid number.");
            WriteLog($"{nick} entered an invalid guess.");
            attempts--; // Invalid attempt doesn't count
        }
    }
}
void WriteLog(string message)
{
    string logMessage = $"{DateTime.Now}: {message}{Environment.NewLine}";
    System.IO.File.AppendAllText("game_log.txt", logMessage);
}
void EndGame(string gameType, int attempts)
{
    string message = $"{nick} finished the {gameType} in {attempts} attempts.";
    Console.WriteLine(message);
    WriteLog(message);
}
void RecordGameResult(string gameType, int attempts)
{
    string result = $"{DateTime.Now}: {nick} completed the {gameType} in {attempts} attempts.{Environment.NewLine}";
    System.IO.File.AppendAllText("game_results.txt", result);
}

