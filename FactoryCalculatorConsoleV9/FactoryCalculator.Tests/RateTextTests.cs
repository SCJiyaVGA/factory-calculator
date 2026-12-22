// These tests were written by Claude as the "teammate", before the code exists (week 6, #24).
// Jiya writes RateText.For (Core, namespace FactoryCalculator.Core.Display) to make them pass.
// Spec.md: fluids are shown with m³. Numbers use "0.##" with CultureInfo.InvariantCulture.
// Numbers: from the Spec examples (7: Crude Oil and Heavy Oil Residue, 1 and 5: ores).
using System.Globalization;
using FactoryCalculator.Core.Display;
using FactoryCalculator.Core.Enums;
using FactoryCalculator.Core.Models;

namespace FactoryCalculator.Tests;

public class RateTextTests
{
//This test is used to test a rate of a fluid (Spec example 7).
    // The expected result is the number, a space, then "m³/min".
    [Theory]
    [InlineData(nameof(TestItems.CrudeOil), 75, "75 m³/min")]
    [InlineData(nameof(TestItems.HeavyOilResidue), 25, "25 m³/min")]
    public void For_Fluid_ShowsCubicMeters(string itemName, double perMinute, string expected)
    {
        // Arrange: the items from their names (an attribute can only hold text)
        var item = TestItems.Get(itemName);

        // Act: write the rate as text
        var result = RateText.For(item, perMinute);

        // Assert: what must come out
        Assert.Equal(expected, result);
    }
//End of Fluid Rate Test

//This test is used to test a rate of a normal item, the same text as the page shows today (Spec examples 1 and 5).
    // The expected result is the number right before "/min", with no m³.
    [Theory]
    [InlineData(nameof(TestItems.IronOre), 120, "120/min")]
    [InlineData(nameof(TestItems.IronOre), 37.5, "37.5/min")]
    [InlineData(nameof(TestItems.Plastic), 50, "50/min")]
    public void For_Item_ShowsPerMinute(string itemName, double perMinute, string expected)
    {
        // Arrange: the items from their names (an attribute can only hold text)
        var item = TestItems.Get(itemName);

        // Act: write the rate as text
        var result = RateText.For(item, perMinute);

        // Assert: what must come out
        Assert.Equal(expected, result);
    }
//End of Item Rate Test

//This test is used to test that the number always uses a dot, also on a computer set to Indonesian (it uses a comma).
    // The expected result is "37.5/min", not "37,5/min".
    [Fact]
    public void For_UsesDot_OnAnyComputer()
    {
        // Arrange: pretend the computer uses Indonesian number style
        var before = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = new CultureInfo("id-ID");
        try
        {
            // Act: write the rate as text
            var result = RateText.For(TestItems.IronOre, 37.5);

            // Assert: what must come out
            Assert.Equal("37.5/min", result);
        }
        finally
        {
            CultureInfo.CurrentCulture = before;
        }
    }
//End of Dot Test

    //This test is used to test numbers with up to two decimal places and no thousands separator.
    [Theory]
    [InlineData(37, "37")]
    [InlineData(37.5, "37.5")]
    [InlineData(37.56, "37.56")]
    [InlineData(37.568, "37.57")]
    [InlineData(37.562, "37.56")]
    [InlineData(0, "0")]
    [InlineData(1234.56, "1234.56")]
    public void Number_ShowsUpToTwoDecimalPlaces(double value, string expected)
    {
        // Arrange: the number from the test data
        var number = value;

        // Act: write the number as text
        var result = RateText.Number(number);

        // Assert: what must come out
        Assert.Equal(expected, result);
    }
    //End of Number Format Test

    //This test is used to test that the number uses a dot on a computer set to Indonesian.
    [Fact]
    public void Number_UsesDot_OnAnyComputer()
    {
        // Arrange: pretend the computer uses Indonesian number style
        var before = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = new CultureInfo("id-ID");
        try
        {
            // Act: write the number as text
            var result = RateText.Number(37.5);

            // Assert: what must come out
            Assert.Equal("37.5", result);
        }
        finally
        {
            CultureInfo.CurrentCulture = before;
        }
    }
    //End of Number Dot Test
}
