using System.Text;

namespace AdventOfCode2021.Days;

public class Day13 : Day
{
    public override string Part1(List<string> input)
    {
        return "TODO";
    }

    public override string Part2(List<string> input)
    {
        List<string> instructions = [];
        int maxX = 0;
        int maxY = 0;

        foreach (string line in input)
        {
            if (string.IsNullOrWhiteSpace(line))
                continue;
            if (!line.Contains("fold"))
            {
                if (int.Parse(line.Split(",")[0]) > maxX)
                    maxX = int.Parse(line.Split(",")[0]);
                if (int.Parse(line.Split(",")[1]) > maxY)
                    maxY = int.Parse(line.Split(",")[1]);
            }
            else
            {
                instructions.Add(line);
            }
        }
        int[,] paper = new int[maxY + 1, maxX + 1];
        foreach (string line in input)
        {
            if (string.IsNullOrWhiteSpace(line))
                continue;
            if (!line.Contains("fold"))
            {
                paper[int.Parse(line.Split(",")[1]), int.Parse(line.Split(",")[0])] = 1;
            }
        }
        foreach (string instruction1 in instructions)
        {

            StringBuilder builder = new(instruction1);
            builder.Remove(0, 11);
            string instruction = builder.ToString();

            if (instruction.Split("=")[0] == "y")
            {
                int index = int.Parse(instruction.Split("=")[1]);
                int[,] newGrid = new int[index, paper.GetLength(1)];
                for (int i = 0; i < paper.GetLength(0); i++)
                {
                    for (int j = 0; j < paper.GetLength(1); j++)
                    {
                        if (i < index)
                        {
                            if (paper[i, j] == 1)
                                newGrid[i, j] = paper[i, j];
                        }
                        else
                        {
                            if (paper[i, j] == 1)
                                newGrid[(paper.GetLength(0) - 1) - i, j] = paper[i, j];
                        }
                    }
                }
                paper = newGrid;
            }
            else
            {
                int index = int.Parse(instruction.Split("=")[1]);
                int[,] newGrid = new int[paper.GetLength(0), index];
                for (int i = 0; i < paper.GetLength(0); i++)
                {
                    for (int j = 0; j < paper.GetLength(1); j++)
                    {
                        if (j < index)
                        {
                            if (paper[i, j] == 1)
                                newGrid[i, j] = paper[i, j];
                        }
                        else
                        {
                            if (paper[i, j] == 1)
                                newGrid[i, (paper.GetLength(1) - 1) - j] = paper[i, j];
                        }
                    }
                }
                paper = newGrid;
            }
        }
        return Print2dArray(paper);
    }

    public static string Print2dArray(int[,] paper)
    {
        StringBuilder printed = new();
        for (int i = 0; i < paper.GetLength(0); i++)
        {
            for (int j = 0; j < paper.GetLength(1); j++)
            {
                if (paper[i, j] == 1)
                {
                    printed.Append("[#]");
                }
                else
                {
                    printed.Append("   ");
                }
            }
            printed.Append('\n');
        }
        return printed.ToString();
    }

    public static int GetScore(int[,] paper)
    {
        int count = 0;

        for (int i = 0; i < paper.GetLength(0); i++)
        {
            for (int j = 0; j < paper.GetLength(1); j++)
            {
                if (paper[i, j] == 1)
                {
                    count++;
                }
            }
        }

        return count;
    }
}
