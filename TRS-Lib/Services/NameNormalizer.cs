using System.Text;

namespace TRS_Lib.Services;

// Turns a name into a form for matching: lowercase, without accents, and only letters and digits, so spaces, hyphens and
// apostrophes don't matter. "Tigér" -> "tiger", "Jörgen" -> "jorgen", "Anna-Karin" and "Anna Karin" -> "annakarin",
// "O'Brien" -> "obrien", "Søren" -> "soren".
public static class NameNormalizer
{
    // Letters that aren't a base letter plus an accent, so decomposing them doesn't help
    private static readonly Dictionary<char, string> Replacements = new()
    {
        ['ø'] = "o", ['æ'] = "ae", ['œ'] = "oe", ['ß'] = "ss", ['ð'] = "d", ['đ'] = "d", ['þ'] = "th",
        ['ł'] = "l", ['ı'] = "i", ['ħ'] = "h", ['ŧ'] = "t", ['ŋ'] = "n", ['ĸ'] = "k"
    };

    public static string Normalize(string name)
    {
        var builder = new StringBuilder(name.Length);
        // FormD splits "é" into "e" and a combining accent; accents and everything else but letters and digits are skipped
        foreach (var c in name.Normalize(NormalizationForm.FormD).ToLowerInvariant())
        {
            if (!char.IsLetterOrDigit(c))
            {
                continue;
            }
            if (Replacements.TryGetValue(c, out var replacement))
            {
                builder.Append(replacement);
            }
            else
            {
                builder.Append(c);
            }
        }
        return builder.ToString().Normalize(NormalizationForm.FormC);
    }
}
