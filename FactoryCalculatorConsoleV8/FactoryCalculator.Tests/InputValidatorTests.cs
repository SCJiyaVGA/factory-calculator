// These tests were written by Claude as the "teammate", before the code exists.
// Jiya writes InputValidator to make them pass:
// a public static class in Core (namespace FactoryCalculator.Core.Validation) with
//   int? ParseAmount(string? input)
// Moved from Client to Core so the Web page can use the same rules (week 3 UI).
// Week 8 (#35): the console is gone, so the ParseItemChoice and ParseQuality tests are gone too.
// Only ParseAmount is left, because the page uses it for the amount box.
using FactoryCalculator.Core.Validation;

namespace FactoryCalculator.Tests;

public class InputValidatorTests
{
//This test is used to test that a whole number above 0 is accepted as the amount per minute.
    // The expected result is the same number as an int.
    [Theory]
    [InlineData("120", 120)]
    [InlineData("1", 1)]
    public void ParseAmount_WholeNumberAboveZero_ReturnsNumber(string input, int expected)
    {
        // Arrange: what goes in (input and expected come from InlineData)

        // Act: run the check
        var result = InputValidator.ParseAmount(input);

        // Assert: what must come out
        Assert.Equal(expected, result);
    }
//End of Valid Amount Test

//This test is used to test that a wrong amount is refused: 0, negative, letters, a decimal, empty, or nothing at all.
    // The expected result is null, so the page can show an error under the amount box.
    [Theory]
    [InlineData("0")]
    [InlineData("-5")]
    [InlineData("abc")]
    [InlineData("2.5")]
    [InlineData("")]
    [InlineData(null)]
    public void ParseAmount_InvalidInput_ReturnsNull(string? input)
    {
        // Arrange: what goes in (input comes from InlineData)

        // Act: run the check
        var result = InputValidator.ParseAmount(input);

        // Assert: what must come out
        Assert.Null(result);
    }
//End of Invalid Amount Test
}
