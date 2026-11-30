// These tests were written by Claude as the "teammate", before the code exists.
// Jiya writes InputValidator to make them pass:
// a public static class in Core (namespace FactoryCalculator.Core.Validation) with
//   int? ParseAmount(string? input)
//   Item? ParseItemChoice(string? input, List<Item> items)
// The numbers in the item list start at 1.
// Moved from Client to Core so the Web page can use the same rules (week 3 UI).
using FactoryCalculator.Core.Enums;
using FactoryCalculator.Core.Models;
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
    // The expected result is null, so the Client can show an error and ask again.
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

//This test is used to test that a number from the item list gives back the right item. The list starts at 1.
    // The expected result is the item at that place in the list.
    [Theory]
    [InlineData("1", nameof(TestItems.IronIngot))]
    [InlineData("3", nameof(TestItems.Cable))]
    public void ParseItemChoice_NumberInList_ReturnsItem(string input, string expectedName)
    {
        // Arrange: the items from their names (an attribute can only hold text)
        var expected = TestItems.Get(expectedName);

        // Arrange: what goes in
        var items = new List<Item> { TestItems.IronIngot, TestItems.IronPlate, TestItems.Cable };

        // Act: run the check
        var result = InputValidator.ParseItemChoice(input, items);

        // Assert: what must come out
        Assert.Equal(expected, result);
    }
//End of Valid Item Choice Test

//This test is used to test that a choice that is not in the list is refused: too small, too big, negative, letters, empty, or nothing at all.
    // The expected result is null, so the Client can show an error and ask again.
    [Theory]
    [InlineData("0")]
    [InlineData("4")]
    [InlineData("-1")]
    [InlineData("abc")]
    [InlineData("")]
    [InlineData(null)]
    public void ParseItemChoice_InvalidChoice_ReturnsNull(string? input)
    {
        // Arrange: what goes in
        var items = new List<Item> { TestItems.IronIngot, TestItems.IronPlate, TestItems.Cable };

        // Act: run the check
        var result = InputValidator.ParseItemChoice(input, items);

        // Assert: what must come out
        Assert.Null(result);
    }
//End of Invalid Item Choice Test

    // Week 6 (#27, tests by Claude): the console question for the node quality (Spec.md).

//This test is used to test that 1, 2 and 3 are accepted as a quality.
    // The expected result is 1 Impure, 2 Normal, 3 Pure.
    [Theory]
    [InlineData("1", NodeQuality.Impure)]
    [InlineData("2", NodeQuality.Normal)]
    [InlineData("3", NodeQuality.Pure)]
    public void ParseQuality_OneTwoOrThree_ReturnsQuality(string input, NodeQuality expected)
    {
        // Act: run the check
        var result = InputValidator.ParseQuality(input);

        // Assert: what must come out
        Assert.Equal(expected, result);
    }
//End of Valid Quality Test

//This test is used to test that Enter alone (an empty line) is the default.
    // The expected result is Impure (Spec.md: Enter alone means Impure).
    [Fact]
    public void ParseQuality_EnterAlone_ReturnsImpure()
    {
        // Act: run the check with an empty line
        var result = InputValidator.ParseQuality("");

        // Assert: what must come out
        Assert.Equal(NodeQuality.Impure, result);
    }
//End of Enter Alone Test

//This test is used to test that a wrong choice is refused: too small, too big, negative, letters, a decimal, or nothing at all.
    // The expected result is null, so the console can show an error and ask again.
    [Theory]
    [InlineData("0")]
    [InlineData("4")]
    [InlineData("-1")]
    [InlineData("abc")]
    [InlineData("2.5")]
    [InlineData(null)]
    public void ParseQuality_InvalidChoice_ReturnsNull(string? input)
    {
        // Act: run the check
        var result = InputValidator.ParseQuality(input);

        // Assert: what must come out
        Assert.Null(result);
    }
//End of Invalid Quality Test
}
