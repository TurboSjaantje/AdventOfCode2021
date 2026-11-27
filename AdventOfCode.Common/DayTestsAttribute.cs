using System.Reflection;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using NUnit.Framework.Internal;
using NUnit.Framework.Internal.Builders;
using NUnit.Framework.Internal.Commands;

namespace AdventOfCode.Common;

// On the Day base class, so NUnit applies it to every day. It turns the day's own Part1 and Part2 overrides into two tests,
// which puts a run button next to each part in the day file. Running one reads the day's input and prints the answer.
// NUnit's normal [Test] can't do this: it refuses test methods that take a parameter and return a value.
[AttributeUsage(AttributeTargets.Class)]
public class DayTestsAttribute : NUnitAttribute, IFixtureBuilder2, IWrapTestMethod
{
    public IEnumerable<TestSuite> BuildFrom(ITypeInfo typeInfo)
    {
        return BuildFrom(typeInfo, new MatchEverything());
    }

    public IEnumerable<TestSuite> BuildFrom(ITypeInfo typeInfo, IPreFilter filter)
    {
        TestSuite fixture = new NUnitTestFixtureBuilder().BuildFrom(typeInfo, filter);
        foreach (string partName in new[] { nameof(Day.Part1), nameof(Day.Part2) })
        {
            MethodInfo part = typeInfo.Type.GetMethod(partName)!;
            fixture.Add(new TestMethod(new MethodWrapper(typeInfo.Type, part), fixture));
        }
        yield return fixture;
    }

    public TestCommand Wrap(TestCommand command)
    {
        return new RunPartCommand(command.Test);
    }

    private class MatchEverything : IPreFilter
    {
        public bool IsMatch(Type type)
        {
            return true;
        }

        public bool IsMatch(Type type, MethodInfo method)
        {
            return true;
        }
    }

    private class RunPartCommand(Test test) : TestCommand(test)
    {
        public override TestResult Execute(TestExecutionContext context)
        {
            Day day = (Day)context.TestObject!;
            int part = Test.Method!.Name == nameof(Day.Part1) ? 1 : 2;
            try
            {
                DayRunner.RunPart(day, part);
                context.CurrentResult.SetResult(ResultState.Success);
            }
            catch (Exception exception)
            {
                context.CurrentResult.RecordException(exception);
            }
            return context.CurrentResult;
        }
    }
}
