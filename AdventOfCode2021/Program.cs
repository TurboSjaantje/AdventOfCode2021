using AdventOfCode2021.Days;

// dotnet run --project AdventOfCode2021            -> every day
// dotnet run --project AdventOfCode2021 -- 16      -> only day 16
// dotnet run --project AdventOfCode2021 -- test    -> the old test program
if (args is ["test"])
{
    Test.Run();
    return;
}

DayRunner.Run(args);
