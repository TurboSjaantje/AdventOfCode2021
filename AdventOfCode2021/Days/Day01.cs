namespace AdventOfCode2021.Days;

public class Day01 : Day
{
    public override string Part1(List<string> input)
    {
        int counter = 0;
        int lastVal = 0;
        for (int i = 0; i < input.Count; i++)
        {
            if (int.Parse(input[i]) > lastVal)
                counter++;
            lastVal = int.Parse(input[i]);
        }
        return (counter - 1).ToString();
    }

    public override string Part2(List<string> input)
    {
        List<int> sums = [];
        int counter2 = 0;
        int lastSum = 0;
        for (int i = 0; i < input.Count; i++)
        {
            if (i < input.Count - 2)
                sums.Add(int.Parse(input[i]) + int.Parse(input[i + 1]) + int.Parse(input[i + 2]));
        }
        foreach (int sum in sums)
        {
            if (sum > lastSum)
                counter2++;
            lastSum = sum;
        }
        return (counter2 - 1).ToString();
    }
}
