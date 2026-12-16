using System.Drawing;

namespace FactoryCalculator.Core.Display;

// Week 8 (#39): the colour palette of the page (Spec.md, Web Page, Colours).
// A colour is only a palette number here, 1 to Count. The real colours are in app.css (--palette-1 ... --palette-8),
// one version for light mode and one for dark mode, so Core does not need to know them.
// Tests: PaletteTests
public static class Palette
{
    // How many colours the palette has. app.css has one colour for every number from 1 to Count.
    public const int Count = 8;

    // Week 8 (#39): the least used palette colour (Spec.md, Colours): the colour (1 to Count) that the fewest of
    // usedColors have. On a tie the first one (MinBy keeps the first).
    // usedColors are the colours that splitters and outputs have right now, one number for each of them.
    // Example: usedColors 1, 3 → 2 (2 is used 0 times). usedColors 1 to 8 → 1 (all used once, 1 is the first).
    // Tests: PaletteTests (LeastUsed_...)
    public static int LeastUsed(IEnumerable<int> usedColors)
    {
        return Enumerable.Range(1, Count).MinBy(color => usedColors.Count(used => used == color));
    }

    // Week 9 (#44, constant added by Claude): the palette number of red (app.css --palette-7). The output never gets it
    // by itself, because its warning is red too (Spec.md, Colours). Tests: PaletteTests (Red_...)
    public const int Red = 7;

    // Week 9 (#44, stub by Claude): the same as LeastUsed, but the colour skipped is never given back
    // (Spec.md, Colours: the output never gets red by itself; it gets the least used colour of the other 7).
    // Example: usedColors 1 to 6, skipped 7 → 8 (7 and 8 are both used 0 times, but 7 is skipped).
    // Hint: the same as your LeastUsed, but leave skipped out of the colours 1 to Count before you pick
    //   (LINQ has a method that keeps only the elements that pass a test).
    // TODO (Jiya): write LeastUsedExcept. Tests: PaletteTests (LeastUsedExcept_...)
    public static int LeastUsedExcept(IEnumerable<int> usedColors, int skipped)
    {
        return Enumerable.Range(1, Count).Where(color => color != skipped).MinBy(color => usedColors.Count(used => used == color));
    }
}
