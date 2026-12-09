using System.Text;

namespace BrainBurst.Core;

/// <summary>
/// Compares a player's answer with the accepted answers.
/// The comparison ignores capital letters, spaces and the "$" sign, so
/// "$65", "65" and " 65 " are treated the same, and "6:20 PM" matches "6:20pm".
/// </summary>
public static class AnswerChecker
{
    public static bool Matches(string? playerAnswer, IEnumerable<string> acceptedAnswers)
    {
        string player = Normalize(playerAnswer);
        if (player.Length == 0)
        {
            return false;
        }

        return acceptedAnswers.Any(accepted => Normalize(accepted) == player);
    }

    public static string Normalize(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return string.Empty;
        }

        string lower = text.Trim().ToLowerInvariant()
            .Replace("a.m.", "am")
            .Replace("p.m.", "pm")
            .Replace('’', '\'');

        var builder = new StringBuilder(lower.Length);
        foreach (char c in lower)
        {
            if (char.IsWhiteSpace(c) || c == '$')
            {
                continue;
            }

            builder.Append(c);
        }

        // A trailing full stop ("Biased.") should not make an answer wrong.
        return builder.ToString().TrimEnd('.');
    }
}
