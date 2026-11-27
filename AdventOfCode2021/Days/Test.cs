using System.Text;

namespace AdventOfCode2021.Days;

public static class Test
{
    public static void Run()
    {

        List<string> input = InputReader.GetInput("test.txt");
        int[,] field = new int[input.Count, input[0].Length];
        StringBuilder path = new("0,0");

        for (int i = 0; i < input.Count; i++)
        {
            for (int j = 0; j < input[i].Length; j++)
            {
                int value = int.Parse(input[i][j].ToString());
                field[i, j] = value;
            }
        }

        while (true)
        {
            string pathh = path.ToString();
            string[] coords = pathh.Split(";");
            string coordd = coords[coords.Length - 1];
            int y = int.Parse(coordd.Split(",")[0]);
            int x = int.Parse(coordd.Split(",")[1]);
            if (y >= field.GetLength(0) - 1 && x >= field.GetLength(1) - 1)
                break;
            Dictionary<string, double> coordCosts = new();

            if ((y + 1) < field.GetLength(0))
                coordCosts[(y + 1) + "," + x] = DistanceToEnd(y + 1, x, field) + field[y + 1, x];
            if ((y - 1) >= 0)
                coordCosts[(y - 1) + "," + x] = DistanceToEnd(y - 1, x, field) + field[y - 1, x];
            if ((x + 1) < field.GetLength(1))
                coordCosts[y + "," + (x + 1)] = DistanceToEnd(y, x + 1, field) + field[y, x + 1];
            if ((x - 1) >= 0)
                coordCosts[y + "," + (x - 1)] = DistanceToEnd(y, x - 1, field) + field[y, x - 1];

            List<double> costs = new(coordCosts.Values);
            costs.Sort();
            if (costs.Count > 1)
            {
                Dictionary<string, double> coordCosts3 = new();
                foreach (string coord in coordCosts.Keys)
                {
                    Dictionary<string, double> coordCosts2 = new();
                    int y2 = int.Parse(coord.Split(",")[0]);
                    int x2 = int.Parse(coord.Split(",")[1]);

                    if ((y2 + 1) < field.GetLength(0))
                        coordCosts2[(y2 + 1) + "," + x2] = DistanceToEnd(y2 + 1, x2, field) + field[y2 + 1, x2];
                    if ((y2 - 1) >= 0)
                        coordCosts2[(y2 - 1) + "," + x2] = DistanceToEnd(y2 - 1, x2, field) + field[y2 - 1, x2];
                    if ((x2 + 1) < field.GetLength(1))
                        coordCosts2[y2 + "," + (x2 + 1)] = DistanceToEnd(y2, x2 + 1, field) + field[y2, x2 + 1];
                    if ((x2 - 1) >= 0)
                        coordCosts2[y2 + "," + (x2 - 1)] = DistanceToEnd(y2, x2 - 1, field) + field[y2, x2 - 1];

                    List<double> costs2 = new(coordCosts2.Values);
                    costs2.Sort();
                    coordCosts3[coord] = costs2[0];
                }
                foreach (string key in coordCosts3.Keys)
                {
                    coordCosts[key] = coordCosts[key] + coordCosts3[key];
                }
                string cheapestCoord = "";
                foreach (string key in coordCosts.Keys)
                {
                    cheapestCoord = key;
                    break;
                }
                foreach (string key in coordCosts.Keys)
                {
                    if (coordCosts[key] < coordCosts[cheapestCoord])
                        cheapestCoord = key;
                }
                path.Append(";").Append(cheapestCoord);
            }
            else
            {
                foreach (string key in coordCosts.Keys)
                {
                    if (Equals(coordCosts[key], costs[0]))
                    {
                        path.Append(";").Append(key);
                        break;
                    }
                }
            }

            int cost = 0;
            foreach (string position in path.ToString().Split(";"))
            {
                cost += field[int.Parse(position.Split(",")[0]), int.Parse(position.Split(",")[1])];
            }

            Console.WriteLine("Cost: " + (cost - field[0, 0]));

        }

        foreach (string item in path.ToString().Split(";"))
        {
            Console.WriteLine(item);
        }

        int totalCost = 0;
        foreach (string position in path.ToString().Split(";"))
        {
            totalCost += field[int.Parse(position.Split(",")[0]), int.Parse(position.Split(",")[1])];
        }

        Console.WriteLine("Cost: " + (totalCost - field[0, 0]));

    }

    public static double DistanceToEnd(int y, int x, int[,] field)
    {
        int distance = 0;

        int dY = (field.GetLength(0) - 1) - y;
        int dX = (field.GetLength(1) - 1) - x;

        return Math.Sqrt((double)((dY * dY) + (dX * dX)));
    }
}
