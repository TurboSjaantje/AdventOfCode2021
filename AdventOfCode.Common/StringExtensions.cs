namespace AdventOfCode.Common;

public static class StringExtensions
{
    // Same result as Java's text.split(""): one string per character, and [""] for an empty string.
    public static string[] SplitIntoLetters(this string text)
    {
        return text.Length == 0 ? [""] : text.Select(letter => letter.ToString()).ToArray();
    }
}
