// These tests were written by Claude as the "teammate", before the code exists (week 6, belt fix).
// Jiya writes TileGrid.Columns (Core, namespace FactoryCalculator.Core.Display) to make them pass.
// Rule (Jiya's choice): one column per card, but never more than 4 cards in one row.
// Numbers: 7 is the Copper Ore step of 10 Automated Wiring per minute (7 Miners on the page).
using FactoryCalculator.Core.Display;

namespace FactoryCalculator.Tests;

public class TileGridTests
{
//This test is used to test a step with 4 cards or less.
    // The expected result is one column per card, so all cards are in one row.
    [Theory]
    [InlineData(1, 1)]
    [InlineData(2, 2)]
    [InlineData(3, 3)]
    [InlineData(4, 4)]
    public void Columns_FourCardsOrLess_OneRow(int cardCount, int expected)
    {
        // Act: get the number of columns
        var result = TileGrid.Columns(cardCount);

        // Assert: what must come out
        Assert.Equal(expected, result);
    }
//End of One Row Test

//This test is used to test a step with more than 4 cards.
    // The expected result is 4 columns, the other cards go to the next rows.
    [Theory]
    [InlineData(5, 4)]
    [InlineData(7, 4)]
    [InlineData(12, 4)]
    public void Columns_MoreThanFourCards_FourColumns(int cardCount, int expected)
    {
        // Act: get the number of columns
        var result = TileGrid.Columns(cardCount);

        // Assert: what must come out
        Assert.Equal(expected, result);
    }
//End of Four Columns Test

//This test is used to test that the most columns is 4 (one place decides it).
    // The expected result is MaxColumns is 4.
    [Fact]
    public void MaxColumns_IsFour()
    {
        // Assert: what must come out
        Assert.Equal(4, TileGrid.MaxColumns);
    }
//End of Max Columns Test
}
