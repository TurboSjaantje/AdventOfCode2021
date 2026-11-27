using System.Diagnostics;
using System.Globalization;
using System.Reflection;

namespace AdventOfCode.Common;

public static class DayRunner
{
    // dotnet run              -> every part of every day
    // dotnet run -- 16        -> both parts of day 16
    // dotnet run -- 16 2      -> only part 2 of day 16
    public static void Run(string[] args)
    {
        IEnumerable<Type> dayTypes = Assembly.GetEntryAssembly()!.GetTypes()
            .Where(type => type.IsSubclassOf(typeof(Day)) && !type.IsAbstract)
            .OrderBy(type => type.Name);

        if (args.Length >= 1)
            dayTypes = dayTypes.Where(type => type.Name == "Day" + args[0].PadLeft(2, '0'));

        int[] parts = args.Length >= 2 ? [int.Parse(args[1])] : [1, 2];

        foreach (Type dayType in dayTypes)
        {
            Day day = (Day)Activator.CreateInstance(dayType)!;
            foreach (int part in parts)
            {
                try
                {
                    RunPart(day, part);
                }
                catch (Exception exception)
                {
                    Console.WriteLine($"{dayType.Name} part {part} crashed with {exception.GetType().Name}: {exception.Message}");
                }
            }
        }
    }

    // Reads Inputs/Day{N}.txt, runs one part and prints the timed answer. Crashes are thrown, so a test run shows them as failed.
    public static void RunPart(Day day, int part)
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        string dayName = day.GetType().Name;
        int number = int.Parse(dayName.Substring("Day".Length));
        List<string> input = InputReader.GetInput("Day" + number + ".txt");

        long start = Stopwatch.GetTimestamp();
        string answer = part == 1 ? day.Part1(input) : day.Part2(input);
        double milliseconds = Stopwatch.GetElapsedTime(start).TotalMilliseconds;

        string shownAnswer = answer.Contains('\n') ? "\n" + answer : answer;
        Console.WriteLine($"{dayName} part {part} ({milliseconds:0.0} ms): {shownAnswer}");
    }
}
