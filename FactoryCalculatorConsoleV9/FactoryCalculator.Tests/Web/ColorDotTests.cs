// These tests were written by Claude (week 8, #39). Claude also writes ColorDot.razor (layout).
// Spec.md (Web Page, Colours): a small colour dot on every splitter and every output opens the palette. The current
// colour is marked. A click on a colour changes the colour, and the palette closes.
// ColorDot is a component in Web (folder Components, namespace FactoryCalculator.Web.Components) with
//   [Parameter] int Color                      the colour it shows now, a palette number from 1 to 8 (0 = none)
//   [Parameter] EventCallback<int> OnColorChanged  called with the new colour after a click in the palette
//   [Parameter] string Label                   what the dot is for, like "Colour of Splitter 1" (for a screen reader)
// CSS classes the tests look for:
//   .color-dot-wrap      the outside of the dot and its palette
//   .color-dot           the dot (a button), with the class palette-N of its colour
//   .color-cover         a see-through cover under the open palette: a click on it closes the palette
//   .color-palette       the open palette, only while it is open
//   .color-swatch        one button per palette colour, in order 1 to 8, with palette-N; the current one has is-current
using Bunit;
using FactoryCalculator.Core.Display;
using FactoryCalculator.Web.Components;
using Microsoft.AspNetCore.Components.Web;

namespace FactoryCalculator.Tests.Web;

public class ColorDotTests : BunitContext
{
    // Draws one dot with this colour, and keeps every colour it sends up in picks.
    private IRenderedComponent<ColorDot> RenderDot(int color, List<int> picks)
    {
        return Render<ColorDot>(parameters => parameters
            .Add(p => p.Color, color)
            .Add(p => p.Label, "Colour of Splitter 1")
            .Add(p => p.OnColorChanged, (int pick) => picks.Add(pick)));
    }

//This test is used to test that the dot shows its colour.
    // The expected result is the dot has the class palette-3, and its label for a screen reader.
    [Fact]
    public void Dot_ShowsItsColor()
    {
        // Arrange and Act: a dot with colour 3
        var component = RenderDot(3, []);

        // Assert: what must come out
        var dot = component.Find(".color-dot");
        Assert.True(dot.ClassList.Contains("palette-3"));
        Assert.Equal("Colour of Splitter 1", dot.GetAttribute("aria-label"));
    }
//End of Dot Color Test

//This test is used to test that the palette is closed at the start.
    // The expected result is no palette and no cover.
    [Fact]
    public void Palette_ClosedAtTheStart()
    {
        // Arrange and Act: a dot with colour 3
        var component = RenderDot(3, []);

        // Assert: what must come out
        Assert.Empty(component.FindAll(".color-palette"));
        Assert.Empty(component.FindAll(".color-cover"));
        Assert.Equal("false", component.Find(".color-dot").GetAttribute("aria-expanded"));
    }
//End of Palette Closed Test

//This test is used to test that a click on the dot opens the palette with all colours in order.
    // The expected result is 8 colour buttons, palette-1 to palette-8.
    [Fact]
    public void Palette_ClickOnTheDot_ShowsAllColorsInOrder()
    {
        // Arrange: a dot with colour 3
        var component = RenderDot(3, []);

        // Act: the user clicks the dot
        component.Find(".color-dot").Click();

        // Assert: what must come out
        var swatches = component.FindAll(".color-palette .color-swatch");
        Assert.Equal(Palette.Count, swatches.Count);
        for (var i = 0; i < swatches.Count; i++)
        {
            Assert.True(swatches[i].ClassList.Contains($"palette-{i + 1}"), $"swatch {i + 1} has the wrong colour");
        }
        Assert.Equal("true", component.Find(".color-dot").GetAttribute("aria-expanded"));
    }
//End of Palette Opens Test

//This test is used to test that the current colour is marked in the palette.
    // The expected result is only the third button (colour 3) has is-current and aria-pressed="true".
    [Fact]
    public void Palette_CurrentColorIsMarked()
    {
        // Arrange: a dot with colour 3, open
        var component = RenderDot(3, []);
        component.Find(".color-dot").Click();

        // Assert: what must come out
        var swatches = component.FindAll(".color-swatch");
        Assert.Equal([false, false, true, false, false, false, false, false], swatches.Select(swatch => swatch.ClassList.Contains("is-current")));
        Assert.Equal("true", swatches[2].GetAttribute("aria-pressed"));
        Assert.Equal("false", swatches[0].GetAttribute("aria-pressed"));
    }
//End of Current Color Test

//This test is used to test a pick: the user clicks colour 6.
    // The expected result is one pick with 6, and the palette is closed again.
    [Fact]
    public void Palette_ClickOnAColor_SendsItAndCloses()
    {
        // Arrange: a dot with colour 3, open
        var picks = new List<int>();
        var component = RenderDot(3, picks);
        component.Find(".color-dot").Click();

        // Act: the user clicks the sixth colour
        component.FindAll(".color-swatch")[5].Click();

        // Assert: what must come out
        Assert.Equal([6], picks);
        Assert.Empty(component.FindAll(".color-palette"));
    }
//End of Pick Test

//This test is used to test that a click next to the palette (on the cover) closes it without a pick.
    // The expected result is no pick and no palette.
    [Fact]
    public void Palette_ClickNextToIt_ClosesWithoutAPick()
    {
        // Arrange: a dot with colour 3, open
        var picks = new List<int>();
        var component = RenderDot(3, picks);
        component.Find(".color-dot").Click();

        // Act: the user clicks next to the palette
        component.Find(".color-cover").Click();

        // Assert: what must come out
        Assert.Empty(picks);
        Assert.Empty(component.FindAll(".color-palette"));
    }
//End of Click Next To It Test

//This test is used to test that the Escape key closes the palette without a pick.
    // The expected result is no pick and no palette.
    [Fact]
    public void Palette_Escape_ClosesWithoutAPick()
    {
        // Arrange: a dot with colour 3, open
        var picks = new List<int>();
        var component = RenderDot(3, picks);
        component.Find(".color-dot").Click();

        // Act: the user presses Escape
        component.Find(".color-dot-wrap").KeyDown(new KeyboardEventArgs { Key = "Escape" });

        // Assert: what must come out
        Assert.Empty(picks);
        Assert.Empty(component.FindAll(".color-palette"));
    }
//End of Escape Test

//This test is used to test that a second click on the dot closes the palette again.
    // The expected result is no palette and no pick.
    [Fact]
    public void Palette_SecondClickOnTheDot_Closes()
    {
        // Arrange: a dot with colour 3, open
        var picks = new List<int>();
        var component = RenderDot(3, picks);
        component.Find(".color-dot").Click();

        // Act: the user clicks the dot again
        component.Find(".color-dot").Click();

        // Assert: what must come out
        Assert.Empty(picks);
        Assert.Empty(component.FindAll(".color-palette"));
    }
//End of Second Click Test

//This test is used to test that the dot and the palette have no text: the splitter line and the output keep their text.
    // The expected result is no text in the whole dot, also when the palette is open.
    [Fact]
    public void Dot_HasNoText()
    {
        // Arrange: a dot with colour 3, open
        var component = RenderDot(3, []);
        component.Find(".color-dot").Click();

        // Assert: what must come out
        Assert.Equal("", component.Find(".color-dot-wrap").TextContent.Trim());
    }
//End of No Text Test
}
