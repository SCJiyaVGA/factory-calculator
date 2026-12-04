// These tests were written by Claude as the "teammate", before the code exists (week 7, #33).
// Jiya writes BeltText.Option and BeltText.Load (Core, namespace FactoryCalculator.Core.Display) to make them pass.
// Spec.md (Week 8, belt and pipe split): a belt option shows the level and the belt speed, like "Mk.1 · 60/min",
// a pipe option shows the level and the pipe speed, like "Mk.1 · 300 m³/min".
// Every step shows its belt load: Output per minute / Line speed, like "45 / 60" or "75 / 300 m³".
// Numbers use "0.##" with CultureInfo.InvariantCulture (like RateText).
// Numbers: the speeds from Spec.md and the examples written in Spec.md (no hand calculation).
using System.Globalization;
using FactoryCalculator.Core.Display;
using FactoryCalculator.Core.Enums;
using FactoryCalculator.Core.Models;

namespace FactoryCalculator.Tests;

public class BeltTextTests
{
//This test is used to test the text of an option in the belt level dropdown.
    // The expected result is the level with a dot and the belt speed, no pipe (the pipe has its own dropdown).
    [Theory]
    [InlineData(BeltLevel.Mk1, "Mk.1 · 60/min")]
    [InlineData(BeltLevel.Mk2, "Mk.2 · 120/min")]
    [InlineData(BeltLevel.Mk3, "Mk.3 · 270/min")]
    [InlineData(BeltLevel.Mk6, "Mk.6 · 1200/min")]
    public void Option_EachBeltLevel_ShowsBeltSpeed(BeltLevel level, string expected)
    {
        // Act: write the option as text
        var result = BeltText.Option(level);

        // Assert: what must come out
        Assert.Equal(expected, result);
    }
//End of Belt Option Test

//This test is used to test the text of an option in the pipe level dropdown.
    // The expected result is the level with a dot and the pipe speed with " m³/min".
    // Option has two versions now (an overload): C# picks this one because level is a PipeLevel.
    [Theory]
    [InlineData(PipeLevel.Mk1, "Mk.1 · 300 m³/min")]
    [InlineData(PipeLevel.Mk2, "Mk.2 · 600 m³/min")]
    public void Option_EachPipeLevel_ShowsPipeSpeed(PipeLevel level, string expected)
    {
        // Act: write the option as text
        var result = BeltText.Option(level);

        // Assert: what must come out
        Assert.Equal(expected, result);
    }
//End of Pipe Option Test

//This test is used to test the belt load of a solid item.
    // The expected result is the number, " / " and the belt speed, with no unit.
    // Week 8 (belt and pipe split): Load gets both levels (LineLevels), a solid uses the belt level.
    [Theory]
    [InlineData(nameof(TestItems.IronIngot), 45, BeltLevel.Mk1, PipeLevel.Mk1, "45 / 60")]
    [InlineData(nameof(TestItems.IronIngot), 37.5, BeltLevel.Mk1, PipeLevel.Mk1, "37.5 / 60")]
    [InlineData(nameof(TestItems.Screw), 100, BeltLevel.Mk3, PipeLevel.Mk2, "100 / 270")]
    public void Load_Solid_ShowsBeltSpeed(string itemName, double perMinute, BeltLevel belt, PipeLevel pipe, string expected)
    {
        // Arrange: the item from its name (an attribute can only hold text) and both levels
        var item = TestItems.Get(itemName);
        var levels = new LineLevels(belt, pipe);

        // Act: write the belt load as text
        var result = BeltText.Load(item, perMinute, levels);

        // Assert: what must come out
        Assert.Equal(expected, result);
    }
//End of Solid Load Test

//This test is used to test the belt load of a fluid item.
    // The expected result is the number, " / ", the speed of the pipe level and " m³", whatever the belt level is.
    // Week 8 (belt and pipe split): Crude Oil on belt Mk.6 with pipe Mk.1 shows 300, not 600.
    [Theory]
    [InlineData(nameof(TestItems.CrudeOil), 75, BeltLevel.Mk1, PipeLevel.Mk1, "75 / 300 m³")]
    [InlineData(nameof(TestItems.Water), 120, BeltLevel.Mk4, PipeLevel.Mk2, "120 / 600 m³")]
    [InlineData(nameof(TestItems.CrudeOil), 75, BeltLevel.Mk6, PipeLevel.Mk1, "75 / 300 m³")]
    public void Load_Fluid_ShowsPipeSpeedInCubicMeters(string itemName, double perMinute, BeltLevel belt, PipeLevel pipe, string expected)
    {
        // Arrange: the item from its name (an attribute can only hold text) and both levels
        var item = TestItems.Get(itemName);
        var levels = new LineLevels(belt, pipe);

        // Act: write the belt load as text
        var result = BeltText.Load(item, perMinute, levels);

        // Assert: what must come out
        Assert.Equal(expected, result);
    }
//End of Fluid Load Test

//This test is used to test that the belt load uses a dot on any computer (like RateText).
    // The expected result is "37.5 / 60" also on a German computer (where 37,5 is normal).
    [Fact]
    public void Load_UsesDot_OnAnyComputer()
    {
        // Arrange: pretend the computer is German
        var oldCulture = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = new CultureInfo("de-DE");
        try
        {
            // Act: write the belt load as text
            var result = BeltText.Load(TestItems.IronIngot, 37.5, TestLevels.BeltMk1PipeMk1);

            // Assert: what must come out
            Assert.Equal("37.5 / 60", result);
        }
        finally
        {
            CultureInfo.CurrentCulture = oldCulture;
        }
    }
//End of Dot Test
}
