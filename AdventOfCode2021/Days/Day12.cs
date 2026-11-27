namespace AdventOfCode2021.Days;

public class Day12 : Day
{
    public override string Part1(List<string> input)
    {
        return "TODO";
    }

    public override string Part2(List<string> input)
    {
        List<string> paths = [];

        foreach (string line in input)
        {
            if (line.Split("-")[0].Contains("start"))
            {
                paths.Add("start," + line.Split("-")[1]);
            }
            else if (line.Split("-")[1].Contains("start"))
            {
                paths.Add("start," + line.Split("-")[0]);
            }
        }
        while (true)
        {
            bool hasEnd = true;
            for (int i = 0; i < paths.Count; i++)
            {
                string path = paths[i];
                if (path.Substring(path.Length - 3) == "end")
                    continue;
                hasEnd = false;
                bool smallCaveTwice = false;
                string[] chars = path.Split(",");
                string lastChar = chars[chars.Length - 1];
                for (int j = 0; j < chars.Length; j++)
                {
                    if (chars[j] == chars[j].ToLower())
                    {
                        for (int k = 0; k < chars.Length; k++)
                        {
                            if (chars[j] == chars[k] && j != k)
                            {
                                smallCaveTwice = true;
                            }
                        }
                    }
                }
                foreach (string line in input)
                {
                    if (line.Split("-")[0] == lastChar || line.Split("-")[1] == lastChar)
                    {
                        string connectingCave;
                        if (line.Split("-")[1] == lastChar)
                        {
                            connectingCave = line.Split("-")[0];
                        }
                        else
                        {
                            connectingCave = line.Split("-")[1];
                        }

                        if (connectingCave != "start")
                        {
                            if (connectingCave.ToLower() == connectingCave)
                            {
                                if (!smallCaveTwice)
                                {
                                    paths.Add(path + "," + connectingCave);
                                }
                                else
                                {
                                    if (path.Contains(connectingCave))
                                        continue;
                                    else
                                        paths.Add(path + "," + connectingCave);
                                }
                            }
                            else
                            {
                                paths.Add(path + "," + connectingCave);
                            }
                        }
                    }
                }
                paths.RemoveAt(i);
            }
            if (hasEnd)
                break;
        }
        for (int i = paths.Count - 1; i >= 0; i--)
        {
            string path = paths[i];
            if (!(path.Substring(path.Length - 3) == "end"))
            {
                paths.RemoveAt(i);
            }
        }
        return paths.Count.ToString();
    }
}
