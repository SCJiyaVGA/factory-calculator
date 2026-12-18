// These tests were written by Claude as the "teammate", before the code exists (week 9, #44, the slow colour round).
// Jiya writes ColorCounter (Core, namespace FactoryCalculator.Core.Display) to make them pass.
// Why: GetPlan in Home.razor gave every new splitter Palette.LeastUsed(all colours so far). That counts the whole list
// again for every splitter, so 3312 splitters (Plutonium Fuel Rod 10/min) took many seconds on the page.
// ColorCounter keeps a count for every colour instead, like a scoreboard: Add puts one more on a colour,
// LeastUsed only looks at the 8 counts. The rules stay the same as Palette (Spec.md, Colours): the least used colour,
// and on a tie the first one. So the colours on the page do not change, only the speed.
using System.Diagnostics;
using FactoryCalculator.Core.Display;

namespace FactoryCalculator.Tests;

public class ColorCounterTests
{
//This test is used to test the very first colour, when nothing is added yet.
    // The expected result is colour 1: every colour is used 0 times, so the first one wins.
    [Fact]
    public void LeastUsed_NothingAdded_IsColor1()
    {
        // Arrange: a new counter, nothing added
        var counter = new ColorCounter();

        // Act: find the least used colour
        var result = counter.LeastUsed();

        // Assert: what must come out
        Assert.Equal(1, result);
    }
//End of Nothing Added Test

//This test is used to test the start: after some colours, the next one is the colour after them.
    // The expected result is the colour after the ones that are added (the others are used 0 times).
    [Theory]
    [InlineData(new[] { 1 }, 2)]
    [InlineData(new[] { 1, 2 }, 3)]
    [InlineData(new[] { 1, 2, 3, 4, 5, 6, 7 }, 8)]
    public void LeastUsed_FirstColorsAdded_IsTheNextColor(int[] added, int expected)
    {
        // Arrange: a counter with these colours
        var counter = CounterWith(added);

        // Act: find the least used colour
        var result = counter.LeastUsed();

        // Assert: what must come out
        Assert.Equal(expected, result);
    }
//End of Next Color Test

//This test is used to test the end of the palette: all 8 colours are added once.
    // The expected result is colour 1 again (Spec.md: after colour 8 it starts again with 1).
    [Fact]
    public void LeastUsed_AllAddedOnce_StartsAgainWith1()
    {
        // Arrange: all 8 colours, each one time
        var counter = CounterWith([1, 2, 3, 4, 5, 6, 7, 8]);

        // Act: find the least used colour
        var result = counter.LeastUsed();

        // Assert: what must come out
        Assert.Equal(1, result);
    }
//End of All Added Once Test

//This test is used to test the second round: all 8 colours once, and colour 1 a second time.
    // The expected result is colour 2: 2 to 8 are used once, 1 is used twice, and 2 is the first of the least used.
    [Fact]
    public void LeastUsed_SecondRound_GoesOnWith2()
    {
        // Arrange: all 8 colours once, and colour 1 again
        var counter = CounterWith([1, 2, 3, 4, 5, 6, 7, 8, 1]);

        // Act: find the least used colour
        var result = counter.LeastUsed();

        // Assert: what must come out
        Assert.Equal(2, result);
    }
//End of Second Round Test

//This test is used to test a gap: colour 2 is free (for example a splitter that kept colour 1 and one that kept 3).
    // The expected result is colour 2: it is used 0 times and it comes before 4 to 8.
    [Fact]
    public void LeastUsed_Gap_FillsTheGap()
    {
        // Arrange: colour 1 and colour 3 are added, colour 2 is not
        var counter = CounterWith([1, 3]);

        // Act: find the least used colour
        var result = counter.LeastUsed();

        // Assert: what must come out
        Assert.Equal(2, result);
    }
//End of Gap Test

//This test is used to test a tie between colours that are not the first ones.
    // Every colour is added twice, but 6 and 7 only once.
    // The expected result is colour 6: 6 and 7 are the least used, and 6 is the first of them.
    [Fact]
    public void LeastUsed_TieOfTwo_TakesTheFirstOfThem()
    {
        // Arrange: 1 to 5 and 8 twice, 6 and 7 once
        var counter = CounterWith([1, 1, 2, 2, 3, 3, 4, 4, 5, 5, 6, 7, 8, 8]);

        // Act: find the least used colour
        var result = counter.LeastUsed();

        // Assert: what must come out
        Assert.Equal(6, result);
    }
//End of Tie Test

//This test is used to test that 0 is not a colour: 0 means "no colour yet" (like outputColor 0 in Home.razor).
    // Add(0) must change nothing. The expected result is colour 2: only colour 1 is really used.
    [Fact]
    public void Add_Zero_IsNotCounted()
    {
        // Arrange: 0, colour 1, and 0 again
        var counter = CounterWith([0, 1, 0]);

        // Act: find the least used colour
        var result = counter.LeastUsed();

        // Assert: what must come out
        Assert.Equal(2, result);
    }
//End of Zero Test

//This test is used to test the way GetPlan uses the counter: ask for the least used colour, then add it.
    // Done 4 times from the start, like Splitter 1, Splitter 2, Splitter 3 and the End of belt.
    // The expected result is colour 1, 2, 3 and 4.
    [Fact]
    public void LeastUsedThenAdd_FourTimes_Gives1To4()
    {
        // Arrange: a new counter and a list for the colours that come out
        var counter = new ColorCounter();
        var given = new List<int>();

        // Act: give 4 colours, one after the other
        for (var i = 0; i < 4; i++)
        {
            var color = counter.LeastUsed();
            counter.Add(color);
            given.Add(color);
        }

        // Assert: what must come out
        Assert.Equal([1, 2, 3, 4], given);
    }
//End of Four Times Test

//This test is used to test that the counter gives the SAME colour as Palette.LeastUsed, so the page does not change.
    // The colours are a mix of kept colours, picks and new ones. After every one, both must give the same answer.
    [Fact]
    public void LeastUsed_AfterEveryColor_SameAsPalette()
    {
        // Arrange: a mixed list of colours, an empty counter, and the same colours as a list for Palette
        int[] colors = [5, 5, 1, 8, 2, 2, 7, 3, 1, 6, 4, 4, 8, 7, 7, 2, 1, 3];
        var counter = new ColorCounter();
        var used = new List<int>();

        foreach (var color in colors)
        {
            // Act: add the colour to both
            counter.Add(color);
            used.Add(color);

            // Assert: both give the same least used colour, and the same least used colour without red
            Assert.Equal(Palette.LeastUsed(used), counter.LeastUsed());
            Assert.Equal(Palette.LeastUsedExcept(used, Palette.Red), counter.LeastUsedExcept(Palette.Red));
        }
    }
//End of Same As Palette Test

//This test is used to test the Spec example for the output: 100 Screw on Mk.1, the 6 splitters have colours 1 to 6.
    // LeastUsed would give 7 (7 and 8 are both used 0 times, 7 is the first). Red is skipped, so the result is 8.
    [Fact]
    public void LeastUsedExcept_Splitters1To6_SkipsRedAndGives8()
    {
        // Arrange: the 6 splitters of 100 Screw
        var counter = CounterWith([1, 2, 3, 4, 5, 6]);

        // Act: find the least used colour, but never red
        var result = counter.LeastUsedExcept(Palette.Red);

        // Assert: what must come out
        Assert.Equal(8, result);
    }
//End of Skip Red Test

//This test is used to test that red is skipped also when it is the only least used colour.
    // Colours 1 to 6 and 8 added once, 7 used 0 times: LeastUsed would give 7. Without 7, all others are used once,
    // so the first one, 1, wins.
    [Fact]
    public void LeastUsedExcept_RedTheOnlyFreeColor_GivesTheFirstOfTheOthers()
    {
        // Arrange: every colour but red added once
        var counter = CounterWith([1, 2, 3, 4, 5, 6, 8]);

        // Act: find the least used colour, but never red
        var result = counter.LeastUsedExcept(Palette.Red);

        // Assert: what must come out
        Assert.Equal(1, result);
    }
//End of Only Red Free Test

//This test is used to test the speed: 100,000 splitters, every one asks for the least used colour and adds it.
    // With Palette.LeastUsed this would count a list of up to 100,000 colours 100,000 times (much too slow).
    // The counter only looks at 8 counts each time. The expected result: under 1 second, and the colours go
    // round 1 to 8 (100,000 = 12,500 rounds), so the next one is colour 1 again.
    [Fact]
    public void LeastUsedThenAdd_100000Times_IsFastAndGoesRound()
    {
        // Arrange: a new counter and a stopwatch
        var counter = new ColorCounter();
        var stopwatch = Stopwatch.StartNew();

        // Act: give 100,000 colours, one after the other
        for (var i = 0; i < 100_000; i++)
        {
            counter.Add(counter.LeastUsed());
        }
        stopwatch.Stop();

        // Assert: fast, and the next colour is 1
        Assert.True(stopwatch.ElapsedMilliseconds < 1000, $"It took {stopwatch.ElapsedMilliseconds} ms.");
        Assert.Equal(1, counter.LeastUsed());
    }
//End of Speed Test

    // Helper: a new counter with these colours added, in this order.
    private static ColorCounter CounterWith(int[] colors)
    {
        var counter = new ColorCounter();
        foreach (var color in colors)
        {
            counter.Add(color);
        }
        return counter;
    }
}
