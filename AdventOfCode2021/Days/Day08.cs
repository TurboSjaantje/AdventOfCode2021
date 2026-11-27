namespace AdventOfCode2021.Days;

public class Day08 : Day
{
    public override string Part1(List<string> input)
    {
        return "TODO";
    }

    public override string Part2(List<string> input)
    {
        List<string> part1 = [];
        List<string> part2 = [];
        int output = 0;
        foreach (string line in input)
        {
            part1.Add(line.Substring(0, 58));
            part2.Add(line.Substring(61));
        }
        for (int i = 0; i < part1.Count; i++)
        {
            List<string> chars1 = [];
            List<string> chars2 = [];
            List<string> chars3 = [];
            List<string> chars4 = [];
            List<string> chars5 = [];
            List<string> chars6 = [];
            List<string> chars7 = [];
            List<string> chars8 = [];
            List<string> chars9 = [];
            List<string> chars0 = [];
            foreach (string part in part1[i].Split(" "))
            {
                if (part.Length == 2)
                {
                    foreach (string item in part.SplitIntoLetters())
                    {
                        chars1.Add(item);
                    }
                }
                if (part.Length == 3)
                {
                    foreach (string item in part.SplitIntoLetters())
                    {
                        chars7.Add(item);
                    }
                }
                if (part.Length == 4)
                {
                    foreach (string item in part.SplitIntoLetters())
                    {
                        chars4.Add(item);
                    }
                }
                if (part.Length == 7)
                {
                    foreach (string item in part.SplitIntoLetters())
                    {
                        chars8.Add(item);
                    }
                }
            }
            foreach (string part in part1[i].Split(" "))
            {
                if (part.Length == 5)
                {
                    if (part.Contains(chars1[0]) && part.Contains(chars1[1]))
                    {
                        foreach (string item in part.SplitIntoLetters())
                        {
                            chars3.Add(item);
                        }
                    }
                    if (HowManyOfOther(part.SplitIntoLetters(), chars4) == 2)
                    {
                        foreach (string item in part.SplitIntoLetters())
                        {
                            chars2.Add(item);
                        }
                    }
                    if (HowManyOfOther(part.SplitIntoLetters(), chars4) == 3 && HowManyOfOther(part.SplitIntoLetters(), chars1) == 1)
                    {
                        foreach (string item in part.SplitIntoLetters())
                        {
                            chars5.Add(item);
                        }
                    }
                }
            }
            foreach (string part in part1[i].Split(" "))
            {
                if (part.Length == 6)
                {
                    if (HowManyOfOther(part.SplitIntoLetters(), chars1) == 1)
                    {
                        foreach (string item in part.SplitIntoLetters())
                        {
                            chars6.Add(item);
                        }
                    }
                    if (HowManyOfOther(part.SplitIntoLetters(), chars4) == 4)
                    {
                        foreach (string item in part.SplitIntoLetters())
                        {
                            chars9.Add(item);
                        }
                    }
                    if (HowManyOfOther(part.SplitIntoLetters(), chars4) == 3 && HowManyOfOther(part.SplitIntoLetters(), chars1) != 1)
                    {
                        foreach (string item in part.SplitIntoLetters())
                        {
                            chars0.Add(item);
                        }
                    }
                }
            }
            string valueInLetters = "";
            foreach (string numberInLetters in part2[i].Split(" "))
            {
                if (HowManyOfOther(numberInLetters.SplitIntoLetters(), chars1) == chars1.Count && HowManyOfOther(chars1, numberInLetters.SplitIntoLetters()) == chars1.Count)
                {
                    valueInLetters += "1";
                }
                else if (HowManyOfOther(numberInLetters.SplitIntoLetters(), chars2) == chars2.Count
                         && HowManyOfOther(chars2, numberInLetters.SplitIntoLetters()) == chars2.Count)
                {
                    valueInLetters += "2";
                }
                else if (HowManyOfOther(numberInLetters.SplitIntoLetters(), chars3) == chars3.Count
                         && HowManyOfOther(chars3, numberInLetters.SplitIntoLetters()) == chars3.Count)
                {
                    valueInLetters += "3";
                }
                else if (HowManyOfOther(numberInLetters.SplitIntoLetters(), chars4) == chars4.Count
                         && HowManyOfOther(chars4, numberInLetters.SplitIntoLetters()) == chars4.Count)
                {
                    valueInLetters += "4";
                }
                else if (HowManyOfOther(numberInLetters.SplitIntoLetters(), chars5) == chars5.Count
                         && HowManyOfOther(chars5, numberInLetters.SplitIntoLetters()) == chars5.Count)
                {
                    valueInLetters += "5";
                }
                else if (HowManyOfOther(numberInLetters.SplitIntoLetters(), chars6) == chars6.Count
                         && HowManyOfOther(chars6, numberInLetters.SplitIntoLetters()) == chars6.Count)
                {
                    valueInLetters += "6";
                }
                else if (HowManyOfOther(numberInLetters.SplitIntoLetters(), chars7) == chars7.Count
                         && HowManyOfOther(chars7, numberInLetters.SplitIntoLetters()) == chars7.Count)
                {
                    valueInLetters += "7";
                }
                else if (HowManyOfOther(numberInLetters.SplitIntoLetters(), chars8) == chars8.Count
                         && HowManyOfOther(chars8, numberInLetters.SplitIntoLetters()) == chars8.Count)
                {
                    valueInLetters += "8";
                }
                else if (HowManyOfOther(numberInLetters.SplitIntoLetters(), chars9) == chars9.Count
                         && HowManyOfOther(chars9, numberInLetters.SplitIntoLetters()) == chars9.Count)
                {
                    valueInLetters += "9";
                }
                else if (HowManyOfOther(numberInLetters.SplitIntoLetters(), chars0) == chars0.Count
                         && HowManyOfOther(chars0, numberInLetters.SplitIntoLetters()) == chars0.Count)
                {
                    valueInLetters += "0";
                }
            }
            output += int.Parse(valueInLetters);
        }
        return output.ToString();
    }

    public static int HowManyOfOther(string[] oneToCheck, List<string> oneToCheckOff)
    {
        List<string> tempList = [];
        foreach (string text in oneToCheck)
        {
            tempList.Add(text);
        }
        // Java's retainAll: keep only the items that are also in the other list
        tempList.RemoveAll(item => !oneToCheckOff.Contains(item));
        return tempList.Count;
    }

    public static int HowManyOfOther(List<string> oneToCheck, string[] oneToCheckOf)
    {
        List<string> tempList = [];
        foreach (string text in oneToCheckOf)
        {
            tempList.Add(text);
        }
        oneToCheck.RemoveAll(item => !tempList.Contains(item));
        return tempList.Count;
    }
}
