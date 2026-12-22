namespace FactoryCalculator.Core.Display;

// The colour palette of the page (Spec.md, Web Page, Colours).
// A colour is only a palette number here, 1 to Count. The real colours are in app.css (--palette-1 ... --palette-8),
// one version for light mode and one for dark mode, so Core does not need to know them.
// Tests: PaletteTests
public static class Palette
{
    // How many colours the palette has. app.css has one colour for every number from 1 to Count.
    public const int Count = 8;

    // The palette number of red (app.css --palette-7). The output never gets it
    // by itself, because its warning is red too (Spec.md, Colours). Tests: PaletteTests (Red_...)
    public const int Red = 7;
}
