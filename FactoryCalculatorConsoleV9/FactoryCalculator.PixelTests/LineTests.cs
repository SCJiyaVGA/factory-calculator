namespace FactoryCalculator.PixelTests;

// Written by Claude (pixel tests): the lines and arrows of the manifold must meet on the same screen pixels (#43).
//
// Run these tests in the V9 folder, on request (they are not part of "dotnet test"):
//     dotnet test --project FactoryCalculator.PixelTests
// They start the page themselves and open it in Edge, without a window. They take about two minutes.
//
// Why they look at many "places": a screen draws whole pixels only, so the browser rounds every line.
// Which way it rounds depends on where the manifold sits between two screen pixels, and that changes with the texts,
// the window width and the zoom. So one screenshot proves nothing. Every test moves the manifold through all
// 64 places (or many window widths) and all of them must be right.
// Week 9 (#44, step 7c): the flows are gone. The same two checks now look at the lines of the manifold
// (manifold-lines.js): every arrow head on a machine card or the output box, and every maker line into its lane.
[Collection("Page")]
public class LineTests(PageServer server)
{
//This test is used to test that every arrow head is in the middle of its line, at every place.
    // The expected result is: at all 64 places, for every arrow on the screen, the middle of the arrow head is the
    // middle of the line above it. Not half a pixel and not a whole pixel beside it.
    // The scales: 1.25 is Windows "Scale 125%" with browser zoom 100%, 1.375 is the same screen with zoom 110%,
    // 1.5 is "Scale 150%".
    [Theory]
    [InlineData(1.25, 1536)]
    [InlineData(1.375, 1396)]
    [InlineData(1.5, 1280)]
    public async Task ArrowHead_AtEveryPlace_IsInTheMiddleOfItsLine(double scale, int windowWidth)
    {
        // Arrange: 100 Screw on Mk.1 (issue #44) has 6 splitters and the output: 7 arrows
        await using var page = await ManifoldPage.Open(server.Url, scale, windowWidth, item: "Screw", amount: "100");

        // Act: move the manifold through all 64 places and look at every arrow
        var wrong = new List<string>();
        for (var place = 0; place < 64; place++)
        {
            await page.MoveManifold(place);
            var arrows = (await page.Measure()).Arrows;
            Assert.True(arrows.Count >= 6, $"Place {place}: only {arrows.Count} arrows were found on the screen, at least 6 were expected.");
            wrong.AddRange(ArrowFaults(arrows, $"place {place}"));
        }

        // Assert: what must come out
        Assert.True(wrong.Count == 0, Report("arrow heads are not in the middle of their line", wrong));
    }
//End of Arrow Head Test

//This test is used to test the lines on a screen with scale 1 (Windows "Scale 100%") at many window widths.
    // There a middle is often exactly on half a pixel, and two parts of one line could be rounded to different sides.
    // The expected result is: at every window width from 1700 to 1764, every maker line is one straight line (on the
    // same screen pixels just under its card and lower down), and every arrow head is in the middle of its line.
    [Fact]
    public async Task Lines_AtEveryWindowWidth_AreStraightAndArrowsInTheMiddle()
    {
        // Arrange: Jiya's example 14, 60 Iron Plate on Mk.1: two cards side by side in two bands, 7 arrows
        await using var page = await ManifoldPage.Open(server.Url, scale: 1, windowWidth: 1700, item: "Iron Plate", amount: "60");

        // Act: make the window 1 pixel wider each time and look at every maker line and every arrow
        var wrong = new List<string>();
        for (var width = 1700; width <= 1764; width++)
        {
            await page.SetWindowWidth(width);
            var lines = await page.Measure();
            Assert.True(lines.Makers.Count >= 6, $"Window {width}: only {lines.Makers.Count} maker lines were found, at least 6 were expected.");
            Assert.True(lines.Arrows.Count >= 6, $"Window {width}: only {lines.Arrows.Count} arrows were found, at least 6 were expected.");

            foreach (var maker in lines.Makers)
            {
                if (maker.Top is null || maker.Bottom is null)
                {
                    wrong.Add($"window {width}, {maker.Name}: the line was not found under the card or lower down");
                }
                else if (maker.Top != maker.Bottom)
                {
                    wrong.Add($"window {width}, {maker.Name}: under the card on pixels {maker.Top}, lower down on {maker.Bottom}");
                }
            }
            wrong.AddRange(ArrowFaults(lines.Arrows, $"window {width}"));
        }

        // Assert: what must come out
        Assert.True(wrong.Count == 0, Report("lines are not straight or arrow heads are not in the middle", wrong));
    }
//End of Window Width Test

    // What is wrong with these arrows: no line or no arrow head found, or the arrow head is beside its line.
    private static IEnumerable<string> ArrowFaults(List<ArrowLine> arrows, string where)
    {
        foreach (var arrow in arrows)
        {
            if (arrow.Line is null || arrow.ArrowHead is null)
            {
                yield return $"{where}, {arrow.Name}: the line or the arrow head was not found";
            }
            // The arrow head is 10px wide at the top. A piece that is not 2 pixels wider than the line is only
            // the line: the arrow head itself is somewhere else.
            else if (arrow.ArrowHead.Width < arrow.Line.Width + 2)
            {
                yield return $"{where}, {arrow.Name}: no arrow head under the line (line on pixels {arrow.Line}, "
                    + $"2px into the arrow head only: {arrow.ArrowHead})";
            }
            // "In the middle" is closer than a quarter of a screen pixel. The fault is half a pixel or a whole one;
            // the soft edge pixels of the arrow head can move its middle by a few hundredths.
            else if (Math.Abs(arrow.ArrowHead.Middle - arrow.Line.Middle) >= 0.25)
            {
                yield return $"{where}, {arrow.Name}: line on pixels {arrow.Line}, arrow head: {arrow.ArrowHead}, "
                    + $"{arrow.ArrowHead.Middle - arrow.Line.Middle:0.##} pixel beside the line";
            }
        }
    }

    // The text of a failed test: how many are wrong, and the first 12 of them.
    private static string Report(string what, List<string> wrong) =>
        $"{wrong.Count} {what}:{Environment.NewLine}"
        + string.Join(Environment.NewLine, wrong.Take(12))
        + (wrong.Count > 12 ? $"{Environment.NewLine}... and {wrong.Count - 12} more" : "");
}
