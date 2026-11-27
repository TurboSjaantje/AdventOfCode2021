namespace AdventOfCode2021.Days;

public class Day06 : Day
{
    public override string Part1(List<string> input)
    {
        return "TODO";
    }

    public override string Part2(List<string> input)
    {
        int counter = 0;
        List<string> numbers = SplitNumbers(input);
        Dictionary<int, double> fish = new();
        fish[0] = 0.0;
        fish[1] = 0.0;
        fish[2] = 0.0;
        fish[3] = 0.0;
        fish[4] = 0.0;
        fish[5] = 0.0;
        fish[6] = 0.0;
        fish[7] = 0.0;
        fish[8] = 0.0;
        foreach (string text in numbers)
        {
            fish[int.Parse(text)] = fish[int.Parse(text)] + 1;
        }
        for (int i = 0; i < 256; i++)
        {
            double amountOf0 = fish[0];
            for (int j = 1; j < 9; j++)
            {
                double amount = fish[j];
                fish[j - 1] = amount;
                fish[j] = 0.0;
            }
            fish[6] = fish[6] + amountOf0;
            fish[8] = amountOf0;
            counter = 0;
            foreach (int item in fish.Keys)
            {
                counter = (int)(counter + fish[item]);
            }
        }
        long answer = 0;
        foreach (int item in fish.Keys)
        {
            answer = (long)(answer + fish[item]);
        }
        return answer.ToString();
    }

    public static List<string> SplitNumbers(List<string> input)
    {
        List<string> tempList = [];
        foreach (string line in input)
        {
            string[] numbers = line.Split(",");
            tempList.AddRange(numbers);
        }
        return tempList;
    }
}
