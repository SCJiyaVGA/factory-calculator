namespace FactoryCalculator.Core.Display;

// Week 8 (#39, stub by Claude): the colour palette of the page (Spec.md, Web Page, Colours).
// A colour is only a palette number here, 1 to Count. The real colours are in app.css (--palette-1 ... --palette-8),
// one version for light mode and one for dark mode, so Core does not need to know them.
// Tests: PaletteTests
public static class Palette
{
    // How many colours the palette has. app.css has one colour for every number from 1 to Count.
    public const int Count = 8;

    // Week 8 (#39, stub by Claude): the least used palette colour (Spec.md, Colours): the colour (1 to Count) that
    // the fewest of usedColors have. On a tie the first one (the smallest number).
    // usedColors are the colours that splitters and outputs have right now, one number for each of them.
    // Example: usedColors 1, 3 → 2 (2 is used 0 times). usedColors 1 to 8 → 1 (all used once, 1 is the first).
    // TODO (Jiya): try every colour of Enumerable.Range(1, Count), count how often it is in usedColors
    // (usedColors.Count(used => used == color)), and give back the one with the smallest count with MinBy
    // (MinBy keeps the first one on a tie). Tests: PaletteTests (LeastUsed_...)
    public static int LeastUsed(IEnumerable<int> usedColors)
    {
        return Enumerable.Range(1, Count).MinBy(color => usedColors.Count(used => used == color));
    }
}
