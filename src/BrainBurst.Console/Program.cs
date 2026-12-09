using BrainBurst.Core;

namespace BrainBurst.ConsoleApp;

/// <summary>
/// The original console version of Brain Burst.
/// The questions and rules now live in BrainBurst.Core, which the web version uses too.
/// </summary>
internal static class Program
{
    private static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.BackgroundColor = ConsoleColor.White;
        SafeClear();
        Console.ForegroundColor = ConsoleColor.Black;

        Console.WriteLine("Welcome to Brain Burst!");
        Console.Write("Enter your name:");
        string name = Console.ReadLine() ?? string.Empty;
        var game = new GameSession(name);

        Console.WriteLine($"Hi {game.PlayerName}! \nPress Enter to play the game...");
        Console.WriteLine("NOTE: For word problems, you may type the answer with or without its unit or currency symbol.");
        Console.ReadLine();
        SafeClear();

        while (true)
        {
            Console.WriteLine("* * * * * * * * * * * * *");
            Console.WriteLine("*   Choose an option:   *");
            Console.WriteLine("*   1. Easy Level       *");
            Console.WriteLine("*   2. Moderate Level   *");
            Console.WriteLine("*   3. Hard Level       *");
            Console.WriteLine("*   4. Exit             *");
            Console.WriteLine("* * * * * * * * * * * * *");

            switch (GetChoice())
            {
                case 1:
                    PlayLevel(game, Level.Easy, ConsoleColor.Green);
                    break;
                case 2:
                    PlayLevel(game, Level.Moderate, ConsoleColor.Blue);
                    break;
                case 3:
                    PlayLevel(game, Level.Hard, ConsoleColor.Red);
                    break;
                case 4:
                    Exit(game.TotalScore);
                    return;
                default:
                    Console.WriteLine("Invalid choice. Please choose again.");
                    break;
            }
        }
    }

    private static int GetChoice()
    {
        int choice;
        while (!int.TryParse(Console.ReadLine(), out choice))
        {
            Console.WriteLine("Invalid input. Please enter a number.");
        }

        return choice;
    }

    private static void PlayLevel(GameSession game, Level level, ConsoleColor color)
    {
        Console.BackgroundColor = ConsoleColor.Black;
        SafeClear();
        Console.ForegroundColor = color;

        game.StartLevel(level);
        do
        {
            Question question = game.CurrentQuestion;
            Console.WriteLine($"\n✮ Question {game.QuestionIndex + 1}: {level} Level: {QuestionBank.Instructions(level)}");
            Console.WriteLine(question.Prompt);
            for (int i = 0; i < question.Choices.Count; i++)
            {
                Console.WriteLine($" {(char)('a' + i)}) {question.Choices[i]}");
            }

            Console.WriteLine("(Type 'quit' to go back to the menu.)");

            AnswerResult result;
            do
            {
                Console.Write("·:*¨༺ Your Answer ༻¨*:· ");
                string? input = Console.ReadLine();
                if (input is null || input.Trim().Equals("quit", StringComparison.OrdinalIgnoreCase))
                {
                    game.QuitLevel();
                    SafeClear();
                    Console.WriteLine($"You left the level. Points earned: {game.LevelScore}");
                    return;
                }

                result = game.SubmitAnswer(input);
                if (result.Outcome == AnswerOutcome.Invalid)
                {
                    Console.WriteLine(result.Message);
                }
            }
            while (result.Outcome == AnswerOutcome.Invalid);

            Console.WriteLine(result.Message + "\n");
            Console.WriteLine("Press Enter to continue...");
            Console.ReadLine();
            SafeClear();
        }
        while (game.NextQuestion());

        Console.WriteLine($"Level complete! You scored {game.LevelScore} out of {QuestionBank.For(level).Count}.");
    }

    private static void Exit(int finalScore)
    {
        Console.BackgroundColor = ConsoleColor.White;
        SafeClear();
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"Exiting the program. Thank you for playing! Your final score: {finalScore}");

        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("    ***   ***    ");
        Console.WriteLine("  ***** ******  ");
        Console.WriteLine("  *************  ");
        Console.WriteLine("   ***********   ");
        Console.WriteLine("    *********    ");
        Console.WriteLine("      ******     ");
        Console.WriteLine("       ****       ");
        Console.WriteLine("        **        ");
        Console.WriteLine();
        Console.WriteLine(" Thank You For Playing");
        Console.ResetColor();
    }

    // Console.Clear throws when the output is redirected (for example, in automated tests).
    private static void SafeClear()
    {
        if (!Console.IsOutputRedirected)
        {
            Console.Clear();
        }
    }
}
