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

//This test is used to test that the splitter line is below the merger line (Jiya's "U on the left", 2026-12-17).
    // The belt runs left along the merger line, goes down at the left end and runs to the right on the splitter line.
    // (First it was "U on the right", but then Splitter 1 was on the right and its line crossed the others on the way
    // down to Constructor 1 on the left.)
    // The expected result is:
    //   a belt with a splitter box: every splitter box is under the merger line (one box height or more lower),
    //                               and Splitter 1 is the box on the left, Splitter 2 right of it, and so on.
    //   a belt with no splitter box (the output belt, or one user only): one line as before, one piece sideways.
    [Fact]
    public async Task SplitterBoxes_AreOnALineBelowTheMergerBoxes()
    {
        // Arrange: 100 Screw on Mk.1 (issue #44) has belts with splitters and the output belt
        await using var page = await ManifoldPage.Open(server.Url, scale: 1.25, windowWidth: 1536, item: "Screw", amount: "100");

        // Act: read every belt with its boxes
        var belts = await page.Belts();

        // Assert: what must come out
        Assert.Contains(belts, belt => belt.Splitters.Count > 0);
        Assert.Contains(belts, belt => belt.Splitters.Count == 0);
        var wrong = new List<string>();
        foreach (var belt in belts)
        {
            if (belt.Splitters.Count == 0)
            {
                if (belt.Horizontals != 1)
                {
                    wrong.Add($"{belt.Name}: no splitter box, but its line has {belt.Horizontals} pieces sideways, not 1");
                }
                continue;
            }
            foreach (var splitter in belt.Splitters.Where(splitter => splitter.Y < belt.Top + BoxHeight))
            {
                wrong.Add($"{belt.Name}, {splitter.Name}: at height {splitter.Y:0.#}, the merger line is at {belt.Top:0.#}");
            }
            var leftToRight = belt.Splitters.OrderBy(splitter => splitter.X).Select(splitter => splitter.Name).ToList();
            var expected = Enumerable.Range(1, belt.Splitters.Count).Select(number => $"Splitter {number}").ToList();
            if (!leftToRight.SequenceEqual(expected))
            {
                wrong.Add($"{belt.Name}: from left to right the boxes are {string.Join(", ", leftToRight)}");
            }
        }
        Assert.True(wrong.Count == 0, Report("splitter boxes are not on their own line below the merger line", wrong));
    }
//End of Splitter Line Test

//This test is used to test that a belt never runs back over its own line (Jiya's screenshot, 2026-12-18, found by Sol:
    // the belt ran right to the last merger and back left on the same line, so the merger looked like a dead end).
    // The expected result is:
    //   every belt: no two sideways pieces of its line lie on top of each other;
    //   a belt with a splitter box: one piece runs back to the left on its own height ("the return line"), lower than
    //   the merger boxes and higher than the splitter boxes, so its whole width (3 px) touches no box.
    // The scales are the same as in the arrow head test: the browser rounds the heights to screen pixels differently.
    [Theory]
    [InlineData(1.25, 1536)]
    [InlineData(1.375, 1396)]
    [InlineData(1.5, 1280)]
    public async Task BeltLine_NeverRunsTwiceOverTheSamePlace(double scale, int windowWidth)
    {
        // Arrange: 100 Screw on Mk.1 (issue #44) has belts with mergers and splitters, and the output belt
        await using var page = await ManifoldPage.Open(server.Url, scale, windowWidth, item: "Screw", amount: "100");

        // Act: read every belt with the pieces of its line
        var belts = await page.Belts();

        // Assert: what must come out
        Assert.Contains(belts, belt => belt.Mergers.Count > 0 && belt.Splitters.Count > 0);
        var wrong = new List<string>();
        foreach (var belt in belts)
        {
            for (var first = 0; first < belt.Pieces.Count; first++)
            {
                for (var second = first + 1; second < belt.Pieces.Count; second++)
                {
                    var (one, two) = (belt.Pieces[first], belt.Pieces[second]);
                    var overlap = Math.Min(one.Right, two.Right) - Math.Max(one.Left, two.Left);
                    if (Math.Abs(one.Y - two.Y) < 1 && overlap > 0.5)
                    {
                        wrong.Add($"{belt.Name}: the piece {two} runs over the piece {one} ({overlap:0.#} px)");
                    }
                }
            }
            if (belt.Splitters.Count == 0) continue;
            // The edges of the boxes, plus half the width of the belt line, so the line itself stays off the boxes.
            var below = belt.Top + BoxHeight / 2 + BeltWidth / 2;
            var above = belt.Splitters.Min(splitter => splitter.Y) - BoxHeight / 2 - BeltWidth / 2;
            if (!belt.Pieces.Any(piece => piece.To < piece.From && piece.Y > below && piece.Y < above))
            {
                wrong.Add($"{belt.Name}: no piece runs back to the left between height {below:0.#} and {above:0.#} "
                    + $"(pieces: {string.Join("; ", belt.Pieces)})");
            }
        }
        Assert.True(wrong.Count == 0, Report("belt lines run over themselves", wrong));
    }
//End of Return Line Test

    // The height of a merger or splitter box (BOX_H in manifold-lines.js).
    private const double BoxHeight = 22;

    // The width of a belt line (LANE in manifold-lines.js).
    private const double BeltWidth = 3;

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
