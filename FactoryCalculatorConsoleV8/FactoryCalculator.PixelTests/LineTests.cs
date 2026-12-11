namespace FactoryCalculator.PixelTests;

// Written by Claude (pixel tests): the lines and arrows of a flow must meet on the same screen pixels.
//
// Run these tests in the V8 folder, on request (they are not part of "dotnet test"):
//     dotnet test --project FactoryCalculator.PixelTests
// They start the page themselves and open it in Edge, without a window. They take about a minute.
//
// Why they look at many "places": a screen draws whole pixels only, so the browser rounds every line.
// Which way it rounds depends on where the flow sits between two screen pixels, and that changes with the texts
// in the flows, the window width and the zoom. Flow 1 always starts on a whole pixel, flow 2 does not.
// So one screenshot proves nothing. Every test moves the flows through all 64 places (or many window widths)
// and all of them must be right.
[Collection("Page")]
public class LineTests(PageServer server)
{
//This test is used to test that the small arrow head on top of an item is in the middle of the line into the item.
    // The expected result is: at all 64 places, for every item on the screen, the middle of the arrow head is the
    // middle of the line above it. Not half a pixel and not a whole pixel beside it.
    // The scales: 1.25 is Windows "Scale 125%" with browser zoom 100%, 1.375 is the same screen with zoom 110%,
    // 1.5 is "Scale 150%".
    [Theory]
    [InlineData(1.25, 1536)]
    [InlineData(1.375, 1396)]
    [InlineData(1.5, 1280)]
    public async Task ArrowHead_AtEveryPlace_IsInTheMiddleOfItsLine(double scale, int windowWidth)
    {
        // Arrange: Steel Ingot 140 per minute makes 3 flows, each with an Iron Ore and a Coal input
        await using var page = await FlowPage.Open(server.Url, scale, windowWidth, item: "Steel Ingot", amount: "140");

        // Act: move the flows through all 64 places and look at every item
        var wrong = new List<string>();
        for (var place = 0; place < 64; place++)
        {
            await page.MoveFlows(place);
            var items = await page.Measure();
            Assert.True(items.Count >= 4, $"Place {place}: only {items.Count} items were found on the screen, at least 4 were expected.");

            foreach (var item in items)
            {
                if (item.LineAbove is null || item.ArrowHead is null)
                {
                    wrong.Add($"place {place}, flow {item.Flow}, {item.Name}: the line or the arrow head was not found");
                }
                // The line goes on behind the arrow head. So a piece that is not 2 pixels wider than the line is only
                // the line: the arrow head itself is somewhere else.
                else if (item.ArrowHead.Width < item.LineAbove.Width + 2)
                {
                    wrong.Add($"place {place}, flow {item.Flow}, {item.Name}: no arrow head on the line (line on pixels {item.LineAbove}, "
                        + $"4px above the item only: {item.ArrowHead})");
                }
                // "In the middle" is closer than a quarter of a screen pixel. The fault is half a pixel or a whole one;
                // the soft edge pixels of the arrow head can move its middle by a few hundredths.
                else if (Math.Abs(item.ArrowHead.Middle - item.LineAbove.Middle) >= 0.25)
                {
                    wrong.Add($"place {place}, flow {item.Flow}, {item.Name}: line on pixels {item.LineAbove}, arrow head: {item.ArrowHead}, "
                        + $"{item.ArrowHead.Middle - item.LineAbove.Middle:0.##} pixel beside the line");
                }
            }
        }

        // Assert: what must come out
        Assert.True(wrong.Count == 0, Report("arrow heads are not in the middle of their line", wrong));
    }
//End of Arrow Head Test

//This test is used to test that the long line under an item goes on exactly under the line above the item.
    // (The long line is the belt of the shorter flow in an input box: it goes from the item down to the bottom of the box.)
    // The expected result is: on a screen with scale 1 (Windows "Scale 100%"), at every window width from 1700 to 1764,
    // the line under the item is on the same screen pixels as the line above it.
    [Fact]
    public async Task LineUnderAnItem_AtEveryWindowWidth_IsUnderTheLineAboveIt()
    {
        // Arrange: Steel Ingot 100 per minute makes 2 flows that fit in the window, so they get wider with the window
        await using var page = await FlowPage.Open(server.Url, scale: 1, windowWidth: 1700, item: "Steel Ingot", amount: "100");

        // Act: make the window 1 pixel wider each time and look at every item with a line under it
        var wrong = new List<string>();
        for (var width = 1700; width <= 1764; width++)
        {
            await page.SetWindowWidth(width);
            var items = (await page.Measure()).Where(item => item.HasLineUnder).ToList();
            Assert.True(items.Count >= 4, $"Window {width}: only {items.Count} items with a line under them were found, at least 4 were expected.");

            foreach (var item in items)
            {
                if (item.LineAbove is null || item.LineUnder is null)
                {
                    wrong.Add($"window {width}, flow {item.Flow}, {item.Name}: the line above or under the item was not found");
                }
                else if (item.LineUnder != item.LineAbove)
                {
                    wrong.Add($"window {width}, flow {item.Flow}, {item.Name}: line above on pixels {item.LineAbove}, line under on {item.LineUnder}");
                }
            }
        }

        // Assert: what must come out
        Assert.True(wrong.Count == 0, Report("lines under an item are not under the line above it", wrong));
    }
//End of Line Under An Item Test

    // The text of a failed test: how many are wrong, and the first 12 of them.
    private static string Report(string what, List<string> wrong) =>
        $"{wrong.Count} {what}:{Environment.NewLine}"
        + string.Join(Environment.NewLine, wrong.Take(12))
        + (wrong.Count > 12 ? $"{Environment.NewLine}... and {wrong.Count - 12} more" : "");
}
