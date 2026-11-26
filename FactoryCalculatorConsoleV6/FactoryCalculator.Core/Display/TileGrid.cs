namespace FactoryCalculator.Core.Display;

// Week 6 (belt fix): how many columns the machine cards of one step get on the page.
// The page puts the number in a CSS variable (--columns), so the belt lines always sit
// in the middle of each card column. Stub by Claude, Jiya writes the logic.
// Tests: TileGridTests

public static class TileGrid
{
    // The most cards in one row.
    public const int MaxColumns = 4;

    public static int Columns(int cardCount) => Math.Min(cardCount, MaxColumns);
}
