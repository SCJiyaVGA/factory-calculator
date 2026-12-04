// These tests were written by Claude as the "teammate", before the code exists (week 7, #33).
// Jiya writes BeltText.Option and BeltText.Load (Core, namespace FactoryCalculator.Core.Display) to make them pass.
// Spec.md: each option shows the level and both speeds, like "Mk.1 · belt 60/min · pipe 300 m³/min".
// Every step shows its belt load: Output per minute / Line speed, like "45 / 60" or "75 / 300 m³".
// Numbers use "0.##" with CultureInfo.InvariantCulture (like RateText).
// Numbers: the speeds from Spec.md and the examples written in Spec.md (no hand calculation).
using System.Globalization;
using FactoryCalculator.Core.Display;
using FactoryCalculator.Core.Enums;

namespace FactoryCalculator.Tests;

public class BeltTextTests
{
//This test is used to test the text of an option in the belt level dropdown.
    // The expected result is the level with a dot, the belt speed and the pipe speed.
    // Mk.3 has no pipe, so its pipe is Mk.2 (600 m³/min).
    [Theory]
    [InlineData(BeltLevel.Mk1, "Mk.1 · belt 60/min · pipe 300 m³/min")]
    [InlineData(BeltLevel.Mk2, "Mk.2 · belt 120/min · pipe 600 m³/min")]
    [InlineData(BeltLevel.Mk3, "Mk.3 · belt 270/min · pipe 600 m³/min")]
    [InlineData(BeltLevel.Mk6, "Mk.6 · belt 1200/min · pipe 600 m³/min")]
    public void Option_EachLevel_ShowsBothSpeeds(BeltLevel level, string expected)
    {
        // Act: write the option as text
        var result = BeltText.Option(level);

        // Assert: what must come out
        Assert.Equal(expected, result);
    }
//End of Option Test

//This test is used to test the belt load of a solid item.
    // The expected result is the number, " / " and the belt speed, with no unit.
    [Theory]
    [InlineData(nameof(TestItems.IronIngot), 45, BeltLevel.Mk1, "45 / 60")]
    [InlineData(nameof(TestItems.IronIngot), 37.5, BeltLevel.Mk1, "37.5 / 60")]
    [InlineData(nameof(TestItems.Screw), 100, BeltLevel.Mk3, "100 / 270")]
    public void Load_Solid_ShowsBeltSpeed(string itemName, double perMinute, BeltLevel level, string expected)
    {
        // Arrange: the item from its name (an attribute can only hold text)
        var item = TestItems.Get(itemName);

        // Act: write the belt load as text
        var result = BeltText.Load(item, perMinute, level);

        // Assert: what must come out
        Assert.Equal(expected, result);
    }
//End of Solid Load Test

//This test is used to test the belt load of a fluid item.
    // The expected result is the number, " / ", the pipe speed and " m³". Mk.4 has no pipe, so it is Mk.2.
    [Theory]
    [InlineData(nameof(TestItems.CrudeOil), 75, BeltLevel.Mk1, "75 / 300 m³")]
    [InlineData(nameof(TestItems.Water), 120, BeltLevel.Mk4, "120 / 600 m³")]
    public void Load_Fluid_ShowsPipeSpeedInCubicMeters(string itemName, double perMinute, BeltLevel level, string expected)
    {
        // Arrange: the item from its name (an attribute can only hold text)
        var item = TestItems.Get(itemName);

        // Act: write the belt load as text
        var result = BeltText.Load(item, perMinute, level);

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
            var result = BeltText.Load(TestItems.IronIngot, 37.5, BeltLevel.Mk1);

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
