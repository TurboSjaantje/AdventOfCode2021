namespace AdventOfCode2021.Days;

public class Day02 : Day
{
    public override string Part1(List<string> input)
    {
        return "TODO";
    }

    public override string Part2(List<string> input)
    {
        int x = 0;
        int depth = 0;
        int aim = 0;

        foreach (string line in input)
        {
            if (line.Contains("forward"))
            {
                x += int.Parse(line.Substring(line.Length - 1));
                depth += aim * int.Parse(line.Substring(line.Length - 1));
            }
            else if (line.Contains("down"))
            {
                aim += int.Parse(line.Substring(line.Length - 1));
            }
            else
            {
                aim -= int.Parse(line.Substring(line.Length - 1));
            }
        }

        return (depth * x).ToString();
    }
}
