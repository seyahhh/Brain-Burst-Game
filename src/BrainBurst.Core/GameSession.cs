namespace BrainBurst.Core;

public enum AnswerOutcome
{
    Correct,
    Incorrect,

    /// <summary>The input could not be read (for example, letters in a number question). The question stays open.</summary>
    Invalid
}

public sealed record AnswerResult(AnswerOutcome Outcome, string Message, string CorrectAnswer);

/// <summary>
/// The game rules, with no input or output code.
/// Both the console version and the web version drive the game through this class.
/// </summary>
public sealed class GameSession
{
    private readonly Random _random;
    private IReadOnlyList<Question> _questions = [];

    public GameSession(string playerName, Random? random = null)
    {
        PlayerName = string.IsNullOrWhiteSpace(playerName) ? "Player" : playerName.Trim();
        _random = random ?? new Random();
    }

    public string PlayerName { get; }

    /// <summary>Total points from every level played so far.</summary>
    public int TotalScore { get; private set; }

    /// <summary>The set being played (a classic level or a review track), or null on the menu.</summary>
    public QuizSet? CurrentSet { get; private set; }

    public bool IsLevelActive => CurrentSet is not null;

    /// <summary>Zero-based position in the current set.</summary>
    public int QuestionIndex { get; private set; }

    public int QuestionCount => _questions.Count;

    /// <summary>Points earned in the current set.</summary>
    public int LevelScore { get; private set; }

    /// <summary>True after the current question has been answered and before <see cref="NextQuestion"/> is called.</summary>
    public bool IsAwaitingNext { get; private set; }

    public AnswerResult? LastResult { get; private set; }

    public Question CurrentQuestion =>
        IsLevelActive ? _questions[QuestionIndex] : throw new InvalidOperationException("No level is being played.");

    /// <summary>True when the last question of the level has been answered.</summary>
    public bool IsLastQuestion => QuestionIndex == _questions.Count - 1;

    public void StartLevel(Level level) => Start(QuestionBank.Classic(level));

    public void Start(QuizSet set)
    {
        // Same idea as the original: show every question of the set in a random order.
        _questions = set.Questions
            .OrderBy(_ => _random.Next())
            .Select(q => set.ShuffleChoices ? q.WithShuffledChoices(_random) : q)
            .ToArray();
        CurrentSet = set;
        QuestionIndex = 0;
        LevelScore = 0;
        IsAwaitingNext = false;
        LastResult = null;
    }

    public AnswerResult SubmitAnswer(string? answer)
    {
        if (!IsLevelActive)
        {
            throw new InvalidOperationException("No level is being played.");
        }

        if (IsAwaitingNext)
        {
            return LastResult!;
        }

        Question question = CurrentQuestion;

        if (string.IsNullOrWhiteSpace(answer))
        {
            return new AnswerResult(AnswerOutcome.Invalid, "Please type an answer first.", question.DisplayAnswer);
        }

        if (question.Type == QuestionType.Numeric && !int.TryParse(answer.Trim(), out _))
        {
            return new AnswerResult(AnswerOutcome.Invalid, "Invalid input. Please enter a numeric value.", question.DisplayAnswer);
        }

        if (question.Type == QuestionType.MultipleChoice && !IsChoiceAnswer(question, answer))
        {
            return new AnswerResult(AnswerOutcome.Invalid, $"Invalid input. Please choose {ChoiceLetters(question)}.", question.DisplayAnswer);
        }

        AnswerResult result = question.IsCorrect(answer)
            ? new AnswerResult(AnswerOutcome.Correct, "Correct!", question.DisplayAnswer)
            : new AnswerResult(AnswerOutcome.Incorrect, $"Incorrect. The correct answer is: {question.DisplayAnswer}", question.DisplayAnswer);

        if (result.Outcome == AnswerOutcome.Correct)
        {
            LevelScore++;
        }

        LastResult = result;
        IsAwaitingNext = true;
        return result;
    }

    /// <summary>
    /// Moves to the next question. Returns false when the level is finished;
    /// the level's points are then added to <see cref="TotalScore"/>.
    /// </summary>
    public bool NextQuestion()
    {
        if (!IsLevelActive)
        {
            return false;
        }

        if (IsLastQuestion)
        {
            EndLevel();
            return false;
        }

        QuestionIndex++;
        IsAwaitingNext = false;
        LastResult = null;
        return true;
    }

    /// <summary>Leaves the level early. Points earned so far still count.</summary>
    public void QuitLevel() => EndLevel();

    private void EndLevel()
    {
        TotalScore += LevelScore;
        CurrentSet = null;
        IsAwaitingNext = false;
        LastResult = null;
        _questions = [];
    }

    private static string ChoiceLetters(Question question)
    {
        var letters = Enumerable.Range(0, question.Choices.Count).Select(i => ((char)('a' + i)).ToString()).ToArray();
        return letters.Length < 2 ? string.Join("", letters) : string.Join(", ", letters[..^1]) + " or " + letters[^1];
    }

    private static bool IsChoiceAnswer(Question question, string answer)
    {
        string normalized = AnswerChecker.Normalize(answer);
        for (int i = 0; i < question.Choices.Count; i++)
        {
            if (normalized == ((char)('a' + i)).ToString() || normalized == AnswerChecker.Normalize(question.Choices[i]))
            {
                return true;
            }
        }

        return false;
    }
}
