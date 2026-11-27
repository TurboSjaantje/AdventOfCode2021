namespace AdventOfCode.Common;

public static class InputReader
{
    public static List<string> GetInput(string file)
    {
        List<string> tempList = [];

        try
        {
            foreach (string line in File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Inputs", file)))
            {
                tempList.Add(line);
            }
        }
        catch (Exception e)
        {
            Console.WriteLine("Error: " + e.Message);
        }

        return tempList;
    }
}
