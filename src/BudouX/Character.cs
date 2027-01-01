using System.Globalization;
using System.Text;

namespace BudouX;

/// <summary>A visible character of a sentence.</summary>
/// <param name="Rune">The code point.</param>
/// <param name="Offset">The UTF-16 offset in the sentence.</param>
internal readonly record struct Character(Rune Rune, int Offset)
{
    private int End => Offset + Rune.Utf16SequenceLength;

    private bool IsRegionalIndicator => Rune.Value is >= 0x1F1E6 and <= 0x1F1FF;

    /// <summary>Whether the character at <paramref name="index"/> continues the grapheme cluster before it, as in the parser of BudouX.</summary>
    public static bool ContinuesCluster(ReadOnlySpan<Character> characters, int index)
    {
        var (previous, current) = (characters[index - 1], characters[index]);

        // An invisible character in between ends the cluster.
        if (previous.End != current.Offset) return false;

        const int ZeroWidthJoiner = 0x200D;
        if (current.Rune.Value == ZeroWidthJoiner || previous.Rune.Value == ZeroWidthJoiner) return true;

        if (current.IsRegionalIndicator)
        {
            // Only the second of a pair continues the cluster.
            var first = index;
            while (first > 0 && characters[first - 1].IsRegionalIndicator && characters[first - 1].End == characters[first].Offset) first--;
            return (index - first) % 2 == 1;
        }

        return current.Rune.Value switch
        {
            '\n' => previous.Rune.Value == '\r',
            < 0x300 => false,

            // ZWNJ, Thai and Lao SARA AM, halfwidth voiced sound marks, emoji modifiers and tags.
            0x200C or 0x0E33 or 0x0EB3 or 0xFF9E or 0xFF9F or (>= 0x1F3FB and <= 0x1F3FF) or (>= 0xE0020 and <= 0xE007F) => true,
            _ => Rune.GetUnicodeCategory(current.Rune) is UnicodeCategory.NonSpacingMark or UnicodeCategory.SpacingCombiningMark or UnicodeCategory.EnclosingMark,
        };
    }
}
