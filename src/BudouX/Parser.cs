namespace BudouX;

/// <summary>Splits a sentence into phrases, so that lines can be broken between them. Instances are immutable and thread-safe.</summary>
public sealed class Parser
{
    private readonly Feature[] _features;
    private readonly int _total;

    /// <param name="total">The sum of all scores of the model. A boundary needs more than half of it.</param>
    /// <param name="features">The groups of the model.</param>
    internal Parser(int total, params Feature[] features)
    {
        _total = total;
        _features = features;
    }

    /// <summary>The parser with the default Japanese model.</summary>
    public static Parser Japanese => JaModel.Parser;

    /// <summary>The parser with the default Simplified Chinese model.</summary>
    public static Parser SimplifiedChinese => ZhHansModel.Parser;

    /// <summary>The parser with the default Traditional Chinese model.</summary>
    public static Parser TraditionalChinese => ZhHantModel.Parser;

    /// <summary>The parser with the default Thai model.</summary>
    public static Parser Thai => ThModel.Parser;

    /// <summary>Splits <paramref name="sentence"/> into phrases. Joining the phrases gives <paramref name="sentence"/> again.</summary>
    /// <returns>The phrases. Empty if <paramref name="sentence"/> is empty.</returns>
    public IReadOnlyList<string> Parse(string sentence)
    {
        ArgumentNullException.ThrowIfNull(sentence);
        if (sentence.Length == 0) return [];

        var buffer = sentence.Length <= 256 ? stackalloc Character[sentence.Length] : new Character[sentence.Length];
        var count = 0;
        var offset = 0;
        foreach (var rune in sentence.EnumerateRunes())
        {
            // Characters such as U+200B are kept in the phrases, but do not affect the boundaries.
            if (!HtmlSpec.InvisibleFormatCharacters.Contains(rune.Value)) buffer[count++] = new(rune, offset);
            offset += rune.Utf16SequenceLength;
        }

        var characters = buffer[..count];
        List<string> phrases = [];
        var start = 0;
        for (var i = 1; i < count; i++)
        {
            if (!IsBoundary(characters, i)) continue;

            phrases.Add(sentence[start..characters[i].Offset]);
            start = characters[i].Offset;
        }

        phrases.Add(sentence[start..]);
        return phrases;
    }

    private bool IsBoundary(ReadOnlySpan<Character> characters, int index)
    {
        var score = 0;
        foreach (var feature in _features)
        {
            score += feature.Score(characters, index);
        }

        return score * 2 > _total && !Character.ContinuesCluster(characters, index);
    }
}
