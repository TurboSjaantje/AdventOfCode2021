namespace AdventOfCode.Common;

// [DayTests] makes every day's Part1 and Part2 a separate test, so the IDE shows a run button next to each part.
[DayTests]
public abstract class Day
{
    public abstract string Part1(List<string> input);

    public abstract string Part2(List<string> input);
}
