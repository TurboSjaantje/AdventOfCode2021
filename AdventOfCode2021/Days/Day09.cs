namespace AdventOfCode2021.Days;

public class Day09 : Day
{
    public override string Part1(List<string> input)
    {
        int[,] map = new int[input.Count, input[0].Length];
        for (int row = 0; row < map.GetLength(0); row++)
        {
            string s = input[row].Trim();
            for (int col = 0; col < map.GetLength(1); col++)
                map[row, col] = int.Parse(s.Substring(col, 1));
        }
        int sum = 0;
        for (int row = 0; row < map.GetLength(0); row++)
        {
            for (int col = 0; col < map.GetLength(1); col++)
            {
                int curr = map[row, col];
                if (row - 1 >= 0 && curr >= map[row - 1, col])
                    continue;
                if (row + 1 < map.GetLength(0) && curr >= map[row + 1, col])
                    continue;
                if (col - 1 >= 0 && curr >= map[row, col - 1])
                    continue;
                if (col + 1 < map.GetLength(1) && curr >= map[row, col + 1])
                    continue;
                sum += curr + 1;
            }
        }
        return sum.ToString();
    }

    public override string Part2(List<string> input)
    {
        List<string> lowPoints = [];
        List<int> basins = [];
        int[,] map = new int[input.Count, input[0].Length];
        for (int row = 0; row < map.GetLength(0); row++)
        {
            string s = input[row].Trim();
            for (int col = 0; col < map.GetLength(1); col++)
                map[row, col] = int.Parse(s.Substring(col, 1));
        }
        for (int row = 0; row < map.GetLength(0); row++)
        {
            for (int col = 0; col < map.GetLength(1); col++)
            {
                int curr = map[row, col];
                if (row - 1 >= 0 && curr >= map[row - 1, col])
                    continue;
                if (row + 1 < map.GetLength(0) && curr >= map[row + 1, col])
                    continue;
                if (col - 1 >= 0 && curr >= map[row, col - 1])
                    continue;
                if (col + 1 < map.GetLength(1) && curr >= map[row, col + 1])
                    continue;
                lowPoints.Add(row + ";" + col);
            }
        }
        foreach (string point in lowPoints)
        {
            List<string> pointsToExclude = [];
            pointsToExclude.Add(point);
            while (true)
            {
                bool lastLoop = true;
                for (int i = 0; i < pointsToExclude.Count; i++)
                {
                    string point2 = pointsToExclude[i];
                    int row = int.Parse(point2.Split(";")[0]);
                    int col = int.Parse(point2.Split(";")[1]);
                    int curr = map[row, col];
                    // check if ones around him got one around that is higher too
                    if (row - 1 >= 0 && curr <= map[row - 1, col] && !pointsToExclude.Contains((row - 1) + ";" + col) && map[row - 1, col] != 9)
                    {
                        pointsToExclude.Add((row - 1) + ";" + col);
                        lastLoop = false;
                    }
                    if (row + 1 < map.GetLength(0) && curr <= map[row + 1, col] && !pointsToExclude.Contains((row + 1) + ";" + col) && map[row + 1, col] != 9)
                    {
                        pointsToExclude.Add((row + 1) + ";" + col);
                        lastLoop = false;
                    }
                    if (col - 1 >= 0 && curr <= map[row, col - 1] && !pointsToExclude.Contains(row + ";" + (col - 1)) && map[row, col - 1] != 9)
                    {
                        pointsToExclude.Add(row + ";" + (col - 1));
                        lastLoop = false;
                    }
                    if (col + 1 < map.GetLength(1) && curr <= map[row, col + 1] && !pointsToExclude.Contains(row + ";" + (col + 1)) && map[row, col + 1] != 9)
                    {
                        pointsToExclude.Add(row + ";" + (col + 1));
                        lastLoop = false;
                    }
                }
                if (lastLoop)
                {
                    break;
                }
            }
            basins.Add(pointsToExclude.Count);
        }
        basins.Sort((first, second) => second.CompareTo(first));
        return (basins[0] * basins[1] * basins[2]).ToString();
    }
}
