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
            Console.WriteLine("*   4. Review Mode      *");
            Console.WriteLine("*   5. Exit             *");
            Console.WriteLine("* * * * * * * * * * * * *");

            switch (GetChoice())
            {
                case 1:
                    PlaySet(game, QuestionBank.Classic(Level.Easy));
                    break;
                case 2:
                    PlaySet(game, QuestionBank.Classic(Level.Moderate));
                    break;
                case 3:
                    PlaySet(game, QuestionBank.Classic(Level.Hard));
                    break;
                case 4:
                    ReviewMenu(game);
                    break;
                case 5:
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

    private static void ReviewMenu(GameSession game)
    {
        IReadOnlyList<QuizSet> tracks = ReviewBank.Tracks;
        Console.BackgroundColor = ConsoleColor.Black;
        SafeClear();
        Console.ForegroundColor = ConsoleColor.Magenta;

        Console.WriteLine("* * * * * * REVIEW MODE * * * * * *");
        for (int i = 0; i < tracks.Count; i++)
        {
            Console.WriteLine($"   {i + 1}. {tracks[i].Title}");
        }

        Console.WriteLine($"   {tracks.Count + 1}. Back to menu");
        Console.WriteLine("* * * * * * * * * * * * * * * * * *");

        int choice = GetChoice();
        if (choice >= 1 && choice <= tracks.Count)
        {
            PlaySet(game, tracks[choice - 1]);
        }
        else
        {
            Console.ResetColor();
            Console.BackgroundColor = ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.Black;
            SafeClear();
        }
    }

    private static ConsoleColor ColorFor(QuizSet set) => set.Id switch
    {
        "easy" => ConsoleColor.Green,
        "moderate" => ConsoleColor.Blue,
        "hard" => ConsoleColor.Red,
        "cse" => ConsoleColor.Cyan,
        "let" => ConsoleColor.Magenta,
        "engineering" => ConsoleColor.DarkYellow,
        _ => ConsoleColor.Yellow
    };

    private static void PlaySet(GameSession game, QuizSet set)
    {
        Console.BackgroundColor = ConsoleColor.Black;
        SafeClear();
        Console.ForegroundColor = ColorFor(set);

        game.Start(set);
        do
        {
            Question question = game.CurrentQuestion;
            Console.WriteLine($"\n✮ Question {game.QuestionIndex + 1}: {set.Instructions}");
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
            if (question.Explanation is not null)
            {
                Console.WriteLine($"Solution: {question.Explanation}\n");
            }

            Console.WriteLine("Press Enter to continue...");
            Console.ReadLine();
            SafeClear();
        }
        while (game.NextQuestion());

        Console.WriteLine($"{set.Title} complete! You scored {game.LevelScore} out of {set.Questions.Count}.");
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
