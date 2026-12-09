namespace BrainBurst.Core;

public enum Level
{
    Easy,
    Moderate,
    Hard
}

public enum QuestionType
{
    /// <summary>Pick a letter (a, b, c ...).</summary>
    MultipleChoice,

    /// <summary>Type a whole number.</summary>
    Numeric,

    /// <summary>Type a free-text answer (word problems).</summary>
    Text
}

/// <summary>
/// One quiz question.
/// </summary>
/// <param name="Type">How the player answers it.</param>
/// <param name="Prompt">The question text.</param>
/// <param name="Choices">Answer choices for multiple choice questions (empty otherwise).</param>
/// <param name="DisplayAnswer">The answer shown to the player after a wrong attempt.</param>
/// <param name="AcceptedAnswers">Every answer that counts as correct. Compared after normalising.</param>
/// <param name="Explanation">Optional worked solution, shown after the player answers.</param>
public sealed record Question(
    QuestionType Type,
    string Prompt,
    IReadOnlyList<string> Choices,
    string DisplayAnswer,
    IReadOnlyList<string> AcceptedAnswers,
    string? Explanation = null)
{
    public bool IsCorrect(string? playerAnswer) => AnswerChecker.Matches(playerAnswer, AcceptedAnswers);

    /// <summary>
    /// Returns a copy with the choices in a random order. The correct letters move with their choices.
    /// </summary>
    public Question WithShuffledChoices(Random random)
    {
        if (Type != QuestionType.MultipleChoice || Choices.Count < 2)
        {
            return this;
        }

        int[] order = Enumerable.Range(0, Choices.Count).OrderBy(_ => random.Next()).ToArray();
        string[] newChoices = order.Select(i => Choices[i]).ToArray();

        // A choice is correct if its letter or its text is accepted.
        var correctNewIndexes = Enumerable.Range(0, newChoices.Length)
            .Where(newIndex => AcceptedAnswers.Contains(Letter(order[newIndex])) || AcceptedAnswers.Contains(newChoices[newIndex]))
            .ToArray();

        var accepted = correctNewIndexes.SelectMany(i => new[] { Letter(i), newChoices[i] }).ToArray();
        int first = correctNewIndexes[0];
        return this with
        {
            Choices = newChoices,
            AcceptedAnswers = accepted,
            DisplayAnswer = $"{Letter(first)}) {newChoices[first]}"
        };
    }

    private static string Letter(int index) => ((char)('a' + index)).ToString();
}

/// <summary>
/// A group of questions played as one round, such as "Easy" or "Civil Service Exam".
/// </summary>
/// <param name="Id">Short identifier. The web version also uses it as the colour theme name.</param>
/// <param name="Title">Name shown to the player.</param>
/// <param name="Subtitle">One-line description shown on the menu card.</param>
/// <param name="Instructions">Shown above each question.</param>
/// <param name="Questions">The questions, in their stored order (they are shuffled when played).</param>
/// <param name="ShuffleChoices">When true, multiple choice options appear in a new order each round.</param>
public sealed record QuizSet(
    string Id,
    string Title,
    string Subtitle,
    string Instructions,
    IReadOnlyList<Question> Questions,
    bool ShuffleChoices = false);
