namespace AdventOfCode2021.Days;

public class Day03 : Day
{
    public override string Part1(List<string> input)
    {
        return "TODO";
    }

    public override string Part2(List<string> input)
    {
        int decimal1 = Convert.ToInt32(GetOxygenRating(input), 2);
        int decimal2 = Convert.ToInt32(GetCarbonDioxideRating(input), 2);

        return (decimal1 * decimal2).ToString();
    }

    public static string GetOxygenRating(List<string> input)
    {
        List<string> list = new(input);
        int i = 0;
        while (list.Count != 1 && i < list[0].Length)
        {
            int count0 = 0;
            int count1 = 0;
            foreach (string text in list)
            {
                if (text[i] == '0')
                {
                    count0++;
                }
                else
                {
                    count1++;
                }
            }
            if (count0 > count1)
            {
                for (int e = list.Count - 1; e >= 0; e -= 1)
                {
                    string item = list[e];
                    if (item[i] == '1')
                    {
                        list.RemoveAt(e);
                    }
                }
            }
            else if (count1 > count0)
            {
                for (int e = list.Count - 1; e >= 0; e -= 1)
                {
                    string item = list[e];
                    if (item[i] == '0')
                    {
                        list.RemoveAt(e);
                    }
                }
            }
            else
            {
                for (int e = list.Count - 1; e >= 0; e -= 1)
                {
                    string item = list[e];
                    if (item[i] == '0')
                    {
                        list.RemoveAt(e);
                    }
                }
            }
            i++;
        }
        return list[0];
    }

    public static string GetCarbonDioxideRating(List<string> input)
    {
        List<string> list = new(input);
        int i = 0;
        while (list.Count != 1 && i < list[0].Length)
        {
            int count0 = 0;
            int count1 = 0;
            foreach (string text in list)
            {
                if (text[i] == '0')
                {
                    count0++;
                }
                else
                {
                    count1++;
                }
            }
            if (count0 < count1)
            {
                for (int e = list.Count - 1; e >= 0; e -= 1)
                {
                    string item = list[e];
                    if (item[i] == '1')
                    {
                        list.RemoveAt(e);
                    }
                }
            }
            else if (count1 < count0)
            {
                for (int e = list.Count - 1; e >= 0; e -= 1)
                {
                    string item = list[e];
                    if (item[i] == '0')
                    {
                        list.RemoveAt(e);
                    }
                }
            }
            else
            {
                for (int e = list.Count - 1; e >= 0; e -= 1)
                {
                    string item = list[e];
                    if (item[i] == '1')
                    {
                        list.RemoveAt(e);
                    }
                }
            }
            i++;
        }
        return list[0];
    }
}
