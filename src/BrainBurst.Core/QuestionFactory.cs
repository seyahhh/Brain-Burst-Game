namespace BrainBurst.Core;

/// <summary>
/// Short helpers for writing questions in the question banks.
/// </summary>
internal static class QuestionFactory
{
    private static readonly string[] Letters = ["a", "b", "c", "d", "e"];

    /// <param name="correctLetter">The letter of the right choice.</param>
    /// <param name="alsoCorrect">A second letter that also counts as right, if any.</param>
    /// <param name="explanation">Worked solution shown after answering.</param>
    public static Question MultipleChoice(
        string prompt,
        string[] choices,
        string correctLetter,
        string? alsoCorrect = null,
        string? explanation = null)
    {
        int correctIndex = IndexOf(correctLetter, choices);
        var accepted = new List<string> { correctLetter, choices[correctIndex] };
        if (alsoCorrect is not null)
        {
            accepted.Add(alsoCorrect);
            accepted.Add(choices[IndexOf(alsoCorrect, choices)]);
        }

        string display = $"{correctLetter}) {choices[correctIndex]}";
        return new Question(QuestionType.MultipleChoice, prompt, choices, display, accepted, explanation);
    }

    public static Question Numeric(string prompt, int answer, string? explanation = null) =>
        new(QuestionType.Numeric, prompt, [], answer.ToString(), [answer.ToString()], explanation);

    public static Question Text(string prompt, string displayAnswer, params string[] alsoAccepted) =>
        new(QuestionType.Text, prompt, [], displayAnswer, [displayAnswer, .. alsoAccepted]);

    private static int IndexOf(string letter, string[] choices)
    {
        int index = Array.IndexOf(Letters, letter);
        if (index < 0 || index >= choices.Length)
        {
            throw new ArgumentException($"Letter '{letter}' does not match any of the {choices.Length} choices.");
        }

        return index;
    }
}
