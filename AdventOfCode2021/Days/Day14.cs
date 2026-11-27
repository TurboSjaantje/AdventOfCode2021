namespace AdventOfCode2021.Days;

public class Day14 : Day
{
    public override string Part1(List<string> input)
    {
        return "TODO";
    }

    public override string Part2(List<string> input)
    {
        List<string> steps = [];

        Dictionary<string, long> letterCount = new();
        Dictionary<string, long> pairCount = new();

        char[] alphabet = ['A', 'B', 'C', 'D', 'E', 'F', 'G', 'H', 'I', 'J', 'K', 'L', 'M', 'N', 'O', 'P', 'Q', 'R', 'S', 'T', 'U', 'V', 'W', 'X', 'Y', 'Z'];

        foreach (string line in input)
        {
            if (line.Contains(" -> "))
                steps.Add(line.Split(" -> ")[0] + "-" + line.Split(" -> ")[1]);
        }
        foreach (char c in alphabet)
        {
            letterCount[c.ToString()] = 0L;
        }
        for (int i = 0; i < input[0].Length - 1; i++)
        {
            string first = input[0];
            pairCount[first[i] + "" + first[i + 1]] = 1L;
        }
        foreach (string charr in input[0].SplitIntoLetters())
        {
            letterCount[charr] = letterCount[charr] + 1;
        }
        for (int i = 0; i < 40; i++)
        {
            Dictionary<string, long> tempPairCount = new(pairCount);
            foreach (string pair in tempPairCount.Keys)
            {
                if (tempPairCount[pair] != 0)
                {
                    for (int j = 0; j < tempPairCount[pair]; j++)
                    {
                        foreach (string step in steps)
                        {
                            if (step.Contains(pair))
                            {
                                if (pairCount.ContainsKey(pair[0] + "" + step.Split("-")[1]))
                                {
                                    pairCount[pair[0] + "" + step.Split("-")[1]] = pairCount[pair[0] + "" + step.Split("-")[1]] + 1;
                                }
                                else
                                {
                                    pairCount[pair[0] + "" + step.Split("-")[1]] = 1L;
                                }
                                if (pairCount.ContainsKey(step.Split("-")[1] + "" + pair[1]))
                                {
                                    pairCount[step.Split("-")[1] + "" + pair[1]] = pairCount[step.Split("-")[1] + "" + pair[1]] + 1;
                                }
                                else
                                {
                                    pairCount[step.Split("-")[1] + "" + pair[1]] = 1L;
                                }
                                letterCount[step.Split("-")[1]] = letterCount[step.Split("-")[1]] + 1;
                                pairCount[pair] = pairCount[pair] - 1;
                            }
                        }
                    }
                }
            }
        }

        List<long> list = [];
        foreach (long value in letterCount.Values)
        {
            if (value != 0)
                list.Add(value);
        }
        list.Sort((first, second) => second.CompareTo(first));
        return (list[0] - list[list.Count - 1]).ToString();
    }
}
