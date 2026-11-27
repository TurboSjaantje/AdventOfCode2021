using System.Text;

namespace AdventOfCode2021.Days;

public class Day10 : Day
{
    public override string Part1(List<string> input)
    {
        List<char> openingChars = ['(', '[', '{', '<'];
        List<char> closingChars = [')', ']', '}', '>'];
        long score = 0;
        foreach (string line in input)
        {
            StringBuilder builder = new(line);
            int i = 0;
            bool broke = false;
            while (!broke)
            {
                if (i >= builder.Length)
                    break;
                if (openingChars.Contains(builder[i]))
                    i++;
                else if (closingChars.Contains(builder[i]))
                {
                    if (openingChars.IndexOf(builder[i - 1]) != closingChars.IndexOf(builder[i]))
                    {
                        broke = true;
                        if (builder[i] == ')')
                            score += 3;
                        else if (builder[i] == ']')
                            score += 57;
                        else if (builder[i] == '}')
                            score += 1197;
                        else if (builder[i] == '>')
                            score += 25137;
                    }
                    else
                    {
                        builder.Remove(i, 1);
                        builder.Remove(i - 1, 1);
                        i--;
                    }
                }
            }
        }
        return score.ToString();
    }

    public override string Part2(List<string> input)
    {
        List<string> incompleteLines = [];
        List<char> openingChars = ['(', '[', '{', '<'];
        List<char> closingChars = [')', ']', '}', '>'];
        foreach (string line in input)
        {
            StringBuilder builder = new(line);
            int i = 0;
            bool broke = false;
            while (!broke)
            {
                if (i >= builder.Length)
                {
                    incompleteLines.Add(builder.ToString());
                    break;
                }
                if (openingChars.Contains(builder[i]))
                    i++;
                else if (closingChars.Contains(builder[i]))
                {
                    if (openingChars.IndexOf(builder[i - 1]) != closingChars.IndexOf(builder[i]))
                    {
                        broke = true;
                    }
                    else
                    {
                        builder.Remove(i, 1);
                        builder.Remove(i - 1, 1);
                        i--;
                    }
                }
            }
        }
        List<long> scores = [];
        foreach (string incompleteLine in incompleteLines)
        {
            long score2 = 0;
            string[] characters = incompleteLine.SplitIntoLetters();
            for (int i = incompleteLine.Length - 1; i >= 0; i--)
            {
                score2 = score2 * 5;
                if (characters[i] == "(")
                    score2 += 1;
                if (characters[i] == "[")
                    score2 += 2;
                if (characters[i] == "{")
                    score2 += 3;
                if (characters[i] == "<")
                    score2 += 4;
            }
            scores.Add(score2);
        }
        scores.Sort((first, second) => second.CompareTo(first));
        return scores[scores.Count / 2].ToString();
    }
}
