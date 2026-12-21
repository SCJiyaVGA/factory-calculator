// Spec.md (Web Page, Colours): the palette has 8 colours, and colour 7 is red.
// A colour is a palette number from 1 to 8 (the real colours are in app.css).
// Which colour a new splitter or the output gets: see ColorCounterTests.
using FactoryCalculator.Core.Display;

namespace FactoryCalculator.Tests;

public class PaletteTests
{
//This test is used to test the size of the palette.
    // The expected result is 8 colours (Spec.md: a fixed palette of 8 colours).
    [Fact]
    public void Count_Is8()
    {
        // Assert: what must come out
        Assert.Equal(8, Palette.Count);
    }
//End of Count Test

//This test is used to test which palette number is red.
    // The expected result is 7 (app.css: --palette-7 is the red one, in light and in dark mode).
    [Fact]
    public void Red_Is7()
    {
        // Assert: what must come out
        Assert.Equal(7, Palette.Red);
    }
//End of Red Test
}
