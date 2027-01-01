namespace BudouX.Tests;

/// <summary>The cases of <c>tests/test_parser.py</c> and <c>tests/test_quality.py</c> of BudouX, and sentences split by BudouX itself.</summary>
public sealed class ParserTests
{
    public static TheoryData<string> Sentences(string file) =>
        [.. File.ReadLines(Path.Combine(AppContext.BaseDirectory, file)).Where(line => line.Contains('\t') && !line.StartsWith('#')).Select(line => line.Split('\t')[^1])];

    [Theory]
    [MemberData(nameof(Sentences), "upstream-ja.tsv")]
    [MemberData(nameof(Sentences), "game-ja.tsv")]
    public void Japanese_MatchesBudouX(string expected) =>
        Assert.Equal(expected, string.Join('▁', Parser.Japanese.Parse(expected.Replace("▁", ""))));

    [Fact]
    public void DefaultParsers_SplitLikeBudouX()
    {
        Assert.Equal("Google の|使命は、|世界中の|情報を|整理し、|世界中の|人が|アクセスできて|使えるように|する|ことです。",
            Split(Parser.Japanese, "Google の使命は、世界中の情報を整理し、世界中の人がアクセスできて使えるようにすることです。"));
        Assert.Equal("我们|的|使命|是|整合|全球|信息，|供|大众|使用，|让|人人|受益。", Split(Parser.SimplifiedChinese, "我们的使命是整合全球信息，供大众使用，让人人受益。"));
        Assert.Equal("我們|的|使命|是|匯整|全球|資訊，|供|大眾|使用，|使|人人|受惠。", Split(Parser.TraditionalChinese, "我們的使命是匯整全球資訊，供大眾使用，使人人受惠。"));
        Assert.Equal("วัน|นี้|อากาศ|ดี", Split(Parser.Thai, "วันนี้อากาศดี"));
    }

    [Theory]
    [InlineData("a", "abcde|abcd")]
    [InlineData("b", "a|bcdea|bcd")]
    public void StrongFeature_Separates(string key, string expected) =>
        Assert.Equal(expected, Split(new(10000, new Feature("UW4", key, [10000])), "abcdeabcd"));

    [Fact]
    public void EmptySentence_HasNoPhrases() => Assert.Empty(Parser.Japanese.Parse(""));

    [Fact]
    public void InvisibleCharacter_DoesNotAffectBoundaries()
    {
        Parser parser = new(0, new Feature("UW4", "de", [1000, 1000]), new Feature("UW2", "c", [-2000]));
        Assert.Equal("abc|def", Split(parser, "abcdef"));
        Assert.Equal("abc\u200B|def", Split(parser, "abc\u200Bdef"));
        Assert.Equal("\u200B", Split(parser, "\u200B"));
    }

    // A negative total separates before every character.
    [Theory]
    [InlineData("a|b|c")]
    [InlineData("か\u3099|ら")]
    [InlineData("ก\u0E35|a")]
    [InlineData("a|❤\uFE0F|b")]
    [InlineData("葛\U000E0100|飾")]
    [InlineData("1\uFE0F\u20E3|a")]
    [InlineData("\U0001F44D\U0001F3FD|a")]
    [InlineData("\U0001F468\u200D\U0001F469\u200D\U0001F467|a")]
    [InlineData("\U0001F1EF\U0001F1F5|\U0001F1F9\U0001F1FC|\U0001F1EF")]
    [InlineData("\uFF76\uFF9E|\uFF8A\uFF9F")]
    [InlineData("\u0E01\u0E33|a")]
    [InlineData("\u0E81\u0EB3|a")]
    [InlineData("a\u200C|b")]
    [InlineData("\U0001F3F4\U000E0067\U000E0062\U000E0065\U000E006E\U000E0067\U000E007F|a")]
    [InlineData("a|\r\n|b")]
    [InlineData("a|\n|b")]
    [InlineData("\u304B\u200B|\u3099")]
    [InlineData("\U0001F1EF\u200B|\U0001F1F5\U0001F1F7")]
    public void GraphemeCluster_IsNotSeparated(string expected) =>
        Assert.Equal(expected, Split(new(-1, new Feature("UW1", "x", [-1])), expected.Replace("|", "")));

    private static string Split(Parser parser, string sentence) => string.Join('|', parser.Parse(sentence));
}
