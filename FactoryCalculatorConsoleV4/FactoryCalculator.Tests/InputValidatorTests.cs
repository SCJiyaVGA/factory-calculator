// These tests were written by Claude as the "teammate", before the code exists.
// Jiya writes InputValidator to make them pass:
// a public static class in Core (namespace FactoryCalculator.Core.Validation) with
//   int? ParseAmount(string? input)
//   Item? ParseItemChoice(string? input, List<Item> items)
// The numbers in the item list start at 1.
// Moved from Client to Core so the Web page can use the same rules (week 3 UI).
using FactoryCalculator.Core.Enums;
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
    [InlineData("1", Item.IronIngot)]
    [InlineData("3", Item.Cable)]
    public void ParseItemChoice_NumberInList_ReturnsItem(string input, Item expected)
    {
        // Arrange: what goes in
        var items = new List<Item> { Item.IronIngot, Item.IronPlate, Item.Cable };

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
        var items = new List<Item> { Item.IronIngot, Item.IronPlate, Item.Cable };

        // Act: run the check
        var result = InputValidator.ParseItemChoice(input, items);

        // Assert: what must come out
        Assert.Null(result);
    }
//End of Invalid Item Choice Test
}
