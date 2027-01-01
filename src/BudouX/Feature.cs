using System.Collections.Frozen;
using System.Text;

namespace BudouX;

/// <summary>A group of the model: the scores of the characters at one position around a boundary.</summary>
internal sealed class Feature
{
    private readonly int _start;
    private readonly int _length;
    private readonly FrozenDictionary<long, int> _scores;

    /// <param name="name">
    /// The name in the model. UW1-6 are single characters from 3 before the boundary, BW1-3 are pairs from 2 before,
    /// and TW1-4 are triples from 3 before.
    /// </param>
    /// <param name="keys">The keys of the group, joined. Each key has the same number of characters.</param>
    /// <param name="scores">The scores, in the order of <paramref name="keys"/>.</param>
    public Feature(string name, string keys, ReadOnlySpan<int> scores)
    {
        _length = "UBT".IndexOf(name[0]) + 1;
        _start = name[2] - '1' - (_length == 2 ? 2 : 3);

        Dictionary<long, int> table = new(scores.Length);
        var runes = keys.EnumerateRunes();
        foreach (var score in scores)
        {
            var key = 0L;
            for (var i = 0; i < _length; i++)
            {
                runes.MoveNext();
                key = Append(key, runes.Current);
            }

            table.Add(key, score);
        }

        _scores = table.ToFrozenDictionary();
    }

    /// <summary>The score of a boundary before <paramref name="characters"/>[<paramref name="boundary"/>].</summary>
    public int Score(ReadOnlySpan<Character> characters, int boundary)
    {
        var start = boundary + _start;
        if (start < 0 || start + _length > characters.Length) return 0;

        var key = 0L;
        foreach (var character in characters.Slice(start, _length))
        {
            key = Append(key, character.Rune);
        }

        return _scores.GetValueOrDefault(key);
    }

    // A code point fits in 21 bits, so 3 of them fit in a key.
    private static long Append(long key, Rune rune) => key << 21 | (uint)rune.Value;
}
