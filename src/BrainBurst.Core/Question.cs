namespace BrainBurst.Core;

public enum Level
{
    Easy,
    Moderate,
    Hard
}

public enum QuestionType
{
    /// <summary>Pick a letter (a, b or c).</summary>
    MultipleChoice,

    /// <summary>Type a whole number.</summary>
    Numeric,

    /// <summary>Type a free-text answer (word problems).</summary>
    Text
}

/// <summary>
/// One quiz question.
/// </summary>
/// <param name="Level">Difficulty level the question belongs to.</param>
/// <param name="Type">How the player answers it.</param>
/// <param name="Prompt">The question text, without the level heading.</param>
/// <param name="Choices">Answer choices for multiple choice questions (empty otherwise).</param>
/// <param name="DisplayAnswer">The answer shown to the player after a wrong attempt.</param>
/// <param name="AcceptedAnswers">Every answer that counts as correct. Compared after normalising.</param>
public sealed record Question(
    Level Level,
    QuestionType Type,
    string Prompt,
    IReadOnlyList<string> Choices,
    string DisplayAnswer,
    IReadOnlyList<string> AcceptedAnswers)
{
    public bool IsCorrect(string? playerAnswer) => AnswerChecker.Matches(playerAnswer, AcceptedAnswers);
}
