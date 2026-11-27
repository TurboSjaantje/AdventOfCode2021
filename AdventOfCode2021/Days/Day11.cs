namespace AdventOfCode2021.Days;

public class Day11 : Day
{
    // Keeps the Java bug: counts the flashes of every step up to the first all-flash step, not of the first 100 steps.
    public override string Part1(List<string> input)
    {
        List<int> seperateValues = [];
        foreach (string line in input)
        {
            foreach (string character in line.SplitIntoLetters())
            {
                seperateValues.Add(int.Parse(character));
            }
        }

        long flashes = 0;
        int[,] octos = new int[10, 10];
        for (int i = 0; i < 10; i++)
        {
            for (int j = 0; j < 10; j++)
            {
                int value = seperateValues[(i * 10) + j];
                octos[i, j] = value;
            }
        }
        for (int i = 0; i < 999; i++)
        {

            int count = 0;

            for (int row = 0; row < 10; row++)
            {
                for (int col = 0; col < 10; col++)
                {
                    if (octos[row, col] == -1)
                    {
                        octos[row, col] = 1;
                    }
                    else
                    {
                        octos[row, col]++;
                    }
                }
            }

            while (true)
            {

                bool thereIsA10 = false;
                for (int row = 0; row < 10; row++)
                {
                    for (int col = 0; col < 10; col++)
                    {
                        if (octos[row, col] > 9)
                        {
                            flashes++;
                            count++;
                            octos[row, col] = -1;
                            if (row - 1 >= 0 && octos[row - 1, col] != -1)
                                octos[row - 1, col]++;
                            if (row - 1 >= 0 && col + 1 < 10 && octos[row - 1, col + 1] != -1)
                                octos[row - 1, col + 1]++;
                            if (col + 1 < 10 && octos[row, col + 1] != -1)
                                octos[row, col + 1]++;
                            if (row + 1 < 10 && col + 1 < 10 && octos[row + 1, col + 1] != -1)
                                octos[row + 1, col + 1]++;
                            if (row + 1 < 10 && octos[row + 1, col] != -1)
                                octos[row + 1, col]++;
                            if (row + 1 < 10 && col - 1 >= 0 && octos[row + 1, col - 1] != -1)
                                octos[row + 1, col - 1]++;
                            if (col - 1 >= 0 && octos[row, col - 1] != -1)
                                octos[row, col - 1]++;
                            if (row - 1 >= 0 && col - 1 >= 0 && octos[row - 1, col - 1] != -1)
                                octos[row - 1, col - 1]++;
                            thereIsA10 = true;
                        }
                    }
                }

                if (!thereIsA10)
                {
                    break;
                }

            }

            if (count == 100)
            {
                break;
            }

            for (int row = 0; row < 10; row++)
            {
                for (int col = 0; col < 10; col++)
                {
                    if (octos[row, col] == -1)
                    {
                        octos[row, col] = 0;
                    }
                }
            }

        }

        return flashes.ToString();
    }

    public override string Part2(List<string> input)
    {
        List<int> seperateValues = [];
        foreach (string line in input)
        {
            foreach (string character in line.SplitIntoLetters())
            {
                seperateValues.Add(int.Parse(character));
            }
        }

        int[,] octos = new int[10, 10];
        for (int i = 0; i < 10; i++)
        {
            for (int j = 0; j < 10; j++)
            {
                int value = seperateValues[(i * 10) + j];
                octos[i, j] = value;
            }
        }
        for (int i = 0; i < 999; i++)
        {

            int count = 0;

            for (int row = 0; row < 10; row++)
            {
                for (int col = 0; col < 10; col++)
                {
                    if (octos[row, col] == -1)
                    {
                        octos[row, col] = 1;
                    }
                    else
                    {
                        octos[row, col]++;
                    }
                }
            }

            while (true)
            {

                bool thereIsA10 = false;
                for (int row = 0; row < 10; row++)
                {
                    for (int col = 0; col < 10; col++)
                    {
                        if (octos[row, col] > 9)
                        {
                            count++;
                            octos[row, col] = -1;
                            if (row - 1 >= 0 && octos[row - 1, col] != -1)
                                octos[row - 1, col]++;
                            if (row - 1 >= 0 && col + 1 < 10 && octos[row - 1, col + 1] != -1)
                                octos[row - 1, col + 1]++;
                            if (col + 1 < 10 && octos[row, col + 1] != -1)
                                octos[row, col + 1]++;
                            if (row + 1 < 10 && col + 1 < 10 && octos[row + 1, col + 1] != -1)
                                octos[row + 1, col + 1]++;
                            if (row + 1 < 10 && octos[row + 1, col] != -1)
                                octos[row + 1, col]++;
                            if (row + 1 < 10 && col - 1 >= 0 && octos[row + 1, col - 1] != -1)
                                octos[row + 1, col - 1]++;
                            if (col - 1 >= 0 && octos[row, col - 1] != -1)
                                octos[row, col - 1]++;
                            if (row - 1 >= 0 && col - 1 >= 0 && octos[row - 1, col - 1] != -1)
                                octos[row - 1, col - 1]++;
                            thereIsA10 = true;
                        }
                    }
                }

                if (!thereIsA10)
                {
                    break;
                }

            }

            if (count == 100)
            {
                return (i + 1).ToString();
            }

            for (int row = 0; row < 10; row++)
            {
                for (int col = 0; col < 10; col++)
                {
                    if (octos[row, col] == -1)
                    {
                        octos[row, col] = 0;
                    }
                }
            }

        }

        return "no step where all octopuses flash";
    }
}
