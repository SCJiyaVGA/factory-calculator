// These tests were written by Claude as the "teammate", before the code exists (week 8, #39).
// Jiya writes Palette.LeastUsed (Core, namespace FactoryCalculator.Core.Display) to make them pass.
// Spec.md (Web Page, Colours): the palette has 8 colours. A new splitter or output gets the least used colour:
// the colour that the fewest splitters and outputs have right now, and on a tie the first one.
// So at the start they get colour 1, 2, 3, ... 8, and then 1 again.
// A colour is a palette number from 1 to 8 (the real colours are in app.css).
using FactoryCalculator.Core.Display;

namespace FactoryCalculator.Tests;

public class PaletteTests
{
//This test is used to test the size of the palette.
    // The expected result is 8 colours (Spec.md: a fixed palette of 8 colours).
    [Fact]
    public void Count_Is8()
    {
        // Assert: what must come out
        Assert.Equal(8, Palette.Count);
    }
//End of Count Test

//This test is used to test the very first colour, when no splitter or output has a colour yet.
    // The expected result is colour 1: every colour is used 0 times, so the first one wins.
    [Fact]
    public void LeastUsed_NothingUsed_IsColor1()
    {
        // Arrange: no colours yet
        int[] used = [];

        // Act: find the least used colour
        var result = Palette.LeastUsed(used);

        // Assert: what must come out
        Assert.Equal(1, result);
    }
//End of Nothing Used Test

//This test is used to test the start: every new one gets the next colour of the palette.
    // The expected result is the colour after the ones that are used (the others are used 0 times).
    [Theory]
    [InlineData(new[] { 1 }, 2)]
    [InlineData(new[] { 1, 2 }, 3)]
    [InlineData(new[] { 1, 2, 3, 4, 5, 6, 7 }, 8)]
    public void LeastUsed_FirstColorsUsed_IsTheNextColor(int[] used, int expected)
    {
        // Act: find the least used colour
        var result = Palette.LeastUsed(used);

        // Assert: what must come out
        Assert.Equal(expected, result);
    }
//End of Next Color Test

//This test is used to test the Spec example: 100 Screw, Mk.1, Parallel flows.
    // Splitter 1, End of belt, the output of flow 1 and the output of flow 2 get their colour one after the other.
    // Every new one sees the colours that are given before it.
    // The expected result is colour 1, 2, 3 and 4 (Spec.md, Colours).
    [Fact]
    public void LeastUsed_SpecExample100Screw_Gives1To4()
    {
        // Arrange: no colours yet
        var used = new List<int>();

        // Act: give 4 colours, one after the other
        for (var i = 0; i < 4; i++)
        {
            used.Add(Palette.LeastUsed(used));
        }

        // Assert: what must come out
        Assert.Equal([1, 2, 3, 4], used);
    }
//End of Spec Example Test

//This test is used to test the end of the palette: all 8 colours are used once.
    // The expected result is colour 1 again (Spec.md: after colour 8 it starts again with 1).
    [Fact]
    public void LeastUsed_AllUsedOnce_StartsAgainWith1()
    {
        // Arrange: all 8 colours, each one time
        int[] used = [1, 2, 3, 4, 5, 6, 7, 8];

        // Act: find the least used colour
        var result = Palette.LeastUsed(used);

        // Assert: what must come out
        Assert.Equal(1, result);
    }
//End of All Used Once Test

//This test is used to test the second round: all 8 colours are used once, and colour 1 a second time.
    // The expected result is colour 2: 2 to 8 are used once, 1 is used twice, and 2 is the first of the least used.
    [Fact]
    public void LeastUsed_SecondRound_GoesOnWith2()
    {
        // Arrange: all 8 colours once, and colour 1 again
        int[] used = [1, 2, 3, 4, 5, 6, 7, 8, 1];

        // Act: find the least used colour
        var result = Palette.LeastUsed(used);

        // Assert: what must come out
        Assert.Equal(2, result);
    }
//End of Second Round Test

//This test is used to test a gap: colour 2 is free again (for example its flow is gone after a smaller amount).
    // The expected result is colour 2: it is used 0 times and it comes before 4 to 8.
    [Fact]
    public void LeastUsed_Gap_FillsTheGap()
    {
        // Arrange: colour 1 and colour 3 are used, colour 2 is not
        int[] used = [1, 3];

        // Act: find the least used colour
        var result = Palette.LeastUsed(used);

        // Assert: what must come out
        Assert.Equal(2, result);
    }
//End of Gap Test

//This test is used to test that the order of the used colours does not matter.
    // The expected result is colour 4: 1, 2 and 3 are used once each, in any order.
    [Fact]
    public void LeastUsed_UsedInAnyOrder_IsTheSame()
    {
        // Arrange: the same colours as 1, 2, 3, but mixed up
        int[] used = [3, 1, 2];

        // Act: find the least used colour
        var result = Palette.LeastUsed(used);

        // Assert: what must come out
        Assert.Equal(4, result);
    }
//End of Any Order Test

//This test is used to test a pick: the user picked colour 5 for a splitter that had colour 2.
    // Now 1 and 5 are used once and 2 to 4 are free.
    // The expected result is colour 2: the first one that is used 0 times.
    [Fact]
    public void LeastUsed_AfterAPick_TakesTheFirstFreeColor()
    {
        // Arrange: colour 1 and the picked colour 5
        int[] used = [1, 5];

        // Act: find the least used colour
        var result = Palette.LeastUsed(used);

        // Assert: what must come out
        Assert.Equal(2, result);
    }
//End of After A Pick Test

//This test is used to test a tie between colours that are not the first ones.
    // Every colour is used twice, but 6 and 7 only once (the user picked the same colour for some).
    // The expected result is colour 6: 6 and 7 are the least used, and 6 is the first of them.
    [Fact]
    public void LeastUsed_TieOfTwo_TakesTheFirstOfThem()
    {
        // Arrange: 1 to 5 and 8 twice, 6 and 7 once
        int[] used = [1, 1, 2, 2, 3, 3, 4, 4, 5, 5, 6, 7, 8, 8];

        // Act: find the least used colour
        var result = Palette.LeastUsed(used);

        // Assert: what must come out
        Assert.Equal(6, result);
    }
//End of Tie Test

//This test is used to test that a colour used many times does not win.
    // Colour 1 is used 3 times, all other colours are used once.
    // The expected result is colour 2: 2 to 8 are used once (the least), and 2 is the first.
    [Fact]
    public void LeastUsed_OneColorUsedOften_IsNotTaken()
    {
        // Arrange: colour 1 three times, 2 to 8 once
        int[] used = [1, 1, 1, 2, 3, 4, 5, 6, 7, 8];

        // Act: find the least used colour
        var result = Palette.LeastUsed(used);

        // Assert: what must come out
        Assert.Equal(2, result);
    }
//End of Used Often Test

    // ===== Week 9 (#44, tests by Claude, Jiya writes Palette.LeastUsedExcept) =====
    // Spec.md (Colours): the output never gets colour 7 (red) by itself, because its warning is red too.
    // It gets the least used colour of the other 7, and on a tie the first one. The numbers here are from the Spec example.

//This test is used to test which palette number is red.
    // The expected result is 7 (app.css: --palette-7 is the red one, in light and in dark mode).
    [Fact]
    public void Red_Is7()
    {
        // Assert: what must come out
        Assert.Equal(7, Palette.Red);
    }
//End of Red Test

//This test is used to test the Spec example: 100 Screw on Mk.1, the 6 splitters have colours 1 to 6.
    // LeastUsed would give 7 (7 and 8 are both used 0 times, 7 is the first). Red is skipped, so the result is 8.
    [Fact]
    public void LeastUsedExcept_Splitters1To6_SkipsRedAndGives8()
    {
        // Arrange: the 6 splitters of 100 Screw
        int[] used = [1, 2, 3, 4, 5, 6];

        // Act: find the least used colour, but never red
        var result = Palette.LeastUsedExcept(used, Palette.Red);

        // Assert: what must come out
        Assert.Equal(8, result);
    }
//End of Skip Red Test

//This test is used to test that only the skipped colour is left out: the rest works like LeastUsed.
    // Nothing used yet: every colour is used 0 times, so the first one, 1, wins (7 is skipped but not the first anyway).
    // Colour 1 to 8 used once, but 1 twice: 2 is the first of the least used, and it is not red, so 2.
    [Fact]
    public void LeastUsedExcept_RedNotTheLeastUsed_SameAsLeastUsed()
    {
        // Act and Assert: what must come out
        Assert.Equal(1, Palette.LeastUsedExcept([], Palette.Red));
        Assert.Equal(2, Palette.LeastUsedExcept([1, 1, 2, 3, 4, 5, 6, 7, 8], Palette.Red));
    }
//End of Same As LeastUsed Test

//This test is used to test that red is skipped also when it is the only least used colour.
    // Colours 1 to 6 and 8 used once, 7 used 0 times: LeastUsed would give 7. Without 7, all others are used once,
    // so the first one, 1, wins.
    [Fact]
    public void LeastUsedExcept_RedTheOnlyFreeColor_GivesTheFirstOfTheOthers()
    {
        // Arrange: every colour but red used once
        int[] used = [1, 2, 3, 4, 5, 6, 8];

        // Act: find the least used colour, but never red
        var result = Palette.LeastUsedExcept(used, Palette.Red);

        // Assert: what must come out
        Assert.Equal(1, result);
    }
//End of Only Red Free Test
}
