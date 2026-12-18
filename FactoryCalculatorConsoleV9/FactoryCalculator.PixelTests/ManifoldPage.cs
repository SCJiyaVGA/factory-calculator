using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace FactoryCalculator.PixelTests;

// Written by Claude (pixel tests). The page in a real browser, at one screen scale.
// It makes a manifold, takes a screenshot and tells where the lines are drawn, in screen pixels.
// Week 9 (#44, step 7c): this was FlowPage (it measured the lines of the flows). The flows are gone; the lines are now
// drawn by manifold-lines.js in the layer <svg class="manifold-lines">. Every arrow (.ml-arrow) ends one line down
// into a machine card or the output box (.ml-drop, or the lane itself at the End of belt).
//
// Words:
//   scale        how many screen pixels one CSS pixel is. Windows "Scale 125%" with browser zoom 100% is 1.25.
//   screen pixel one dot of the screen. A line can only start and end on a whole screen pixel.
//   place        where the manifold sits between two screen pixels. The browser counts in 64 parts of a screen pixel,
//                so there are 64 places. MoveManifold puts the manifold on one of them.
public sealed class ManifoldPage : IAsyncDisposable
{
    private readonly IPlaywright playwright;
    private readonly IBrowser browser;
    private readonly IPage page;
    private readonly ICDPSession session;
    private readonly double scale;

    private ManifoldPage(IPlaywright playwright, IBrowser browser, IPage page, ICDPSession session, double scale)
    {
        this.playwright = playwright;
        this.browser = browser;
        this.page = page;
        this.session = session;
        this.scale = scale;
    }

    // Opens the page in Edge with this scale and window width, picks the item and types the amount.
    public static async Task<ManifoldPage> Open(string url, double scale, int windowWidth, string item, string amount)
    {
        var playwright = await Playwright.CreateAsync();
        // --force-device-scale-factor is a real screen scale, like the Windows setting.
        // (The Playwright option DeviceScaleFactor only plays one: the page then still counts in CSS pixels.)
        IBrowser browser;
        try
        {
            browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Channel = "msedge",
                Headless = true,
                Args =
                [
                    "--force-device-scale-factor=" + scale.ToString(CultureInfo.InvariantCulture),
                    $"--window-size={windowWidth},1300",
                    "--hide-scrollbars"
                ]
            });
        }
        catch
        {
            // Edge did not start: stop Playwright before the error goes on.
            playwright.Dispose();
            throw;
        }
        try
        {
            var context = await browser.NewContextAsync(new BrowserNewContextOptions { ViewportSize = ViewportSize.NoViewport });
            var page = await context.NewPageAsync();
            var session = await context.NewCDPSessionAsync(page);

            await page.GotoAsync(url);
            await page.WaitForSelectorAsync("#item", new PageWaitForSelectorOptions { Timeout = 60000 });
            await page.SelectOptionAsync("#item", new SelectOptionValue { Label = item });
            await page.FillAsync("#rate", amount);
            await page.WaitForSelectorAsync(".manifold-lines .ml-arrow");
            await page.EvaluateAsync("() => document.fonts.ready");

            // Only for the tests: a margin that moves the whole manifold a little to the right (see MoveManifold).
            await page.AddStyleTagAsync(new PageAddStyleTagOptions { Content = ".manifold { margin-left: calc(var(--place, 0) * 1px); }" });

            var manifoldPage = new ManifoldPage(playwright, browser, page, session, scale);
            await manifoldPage.Redraw();

            // Stop right away when the browser did not take the scale: the numbers would mean nothing.
            var pageScale = await page.EvaluateAsync<double>("() => devicePixelRatio");
            if (Math.Abs(pageScale - scale) > 0.001)
            {
                throw new InvalidOperationException($"The browser runs with scale {pageScale}, not {scale}.");
            }
            return manifoldPage;
        }
        catch
        {
            // The page did not open (or has the wrong scale): close the browser before the error goes on,
            // the test has no ManifoldPage yet that it could close.
            await browser.DisposeAsync();
            playwright.Dispose();
            throw;
        }
    }

    // Moves the whole manifold to place number "place" (0 to 63): that many 64th parts of a screen pixel to the right.
    public async Task MoveManifold(int place)
    {
        var cssPixels = place / (64 * scale);
        await page.EvaluateAsync("value => document.documentElement.style.setProperty('--place', value)", cssPixels);
        await Redraw();
    }

    // Makes the browser window this wide (in CSS pixels).
    public async Task SetWindowWidth(int width)
    {
        var window = await session.SendAsync("Browser.getWindowForTarget");
        var windowId = window!.Value.GetProperty("windowId").GetInt32();
        await session.SendAsync("Browser.setWindowBounds", new Dictionary<string, object>
        {
            ["windowId"] = windowId,
            ["bounds"] = new Dictionary<string, object> { ["width"] = width, ["height"] = 1300 }
        });
        await page.WaitForTimeoutAsync(150);
        await Redraw();
    }

    // Takes a screenshot and reads, for every arrow and every maker line on the screen, where it is drawn.
    public async Task<Lines> Measure()
    {
        // 1. Ask the page where every arrow and every maker line is (in CSS pixels of the whole page), and their colours.
        //    The places come from the drawing itself (the d of each path), plus where the layer is on the page.
        var json = await page.EvaluateAsync<string>(@"() => {
            const svg = document.querySelector('.manifold-lines');
            const layer = svg.getBoundingClientRect();
            const left = layer.left + scrollX, top = layer.top + scrollY;
            const numbers = path => path.getAttribute('d').match(/-?\d+(\.\d+)?(e-?\d+)?/g).map(Number);
            const arrows = [...svg.querySelectorAll('.ml-arrow')].map((arrow, index) => {
                const n = numbers(arrow);           // M x-5 base L x+5 base L x tip Z
                return {
                    name: `arrow ${index + 1}`,
                    x: n[4] + left, base: n[1] + top, tip: n[5] + top,
                    colour: getComputedStyle(arrow).fill
                };
            });
            const makers = [...svg.querySelectorAll('.ml-trunk, .ml-merge')].map((line, index) => {
                const n = numbers(line);            // M x cardBottom V lane (H end)
                return {
                    name: `maker line ${index + 1}`,
                    x: n[0] + left, from: n[1] + top, to: n[2] + top,
                    colour: getComputedStyle(line).stroke
                };
            });
            // what you can see of the manifold: the box that scrolls sideways cuts off the rest (app.css, .flow-scroll)
            const view = document.querySelector('.flow-scroll').getBoundingClientRect();
            return JSON.stringify({ viewLeft: view.left + scrollX, viewRight: Math.min(view.right, innerWidth) + scrollX, arrows, makers });
        }");
        var answer = JsonSerializer.Deserialize<PageAnswer>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;

        // 2. Look at the screenshot: one screen pixel of the page is one pixel of the picture.
        var picture = Picture.FromPng(await page.ScreenshotAsync(new PageScreenshotOptions { FullPage = true }));
        bool OnScreen(double x) => x - 12 >= answer.ViewLeft && x + 12 <= answer.ViewRight;

        var arrows = new List<ArrowLine>();
        foreach (var arrow in answer.Arrows.Where(arrow => OnScreen(arrow.X)))
        {
            var colour = ParseColour(arrow.Colour);
            arrows.Add(new ArrowLine(
                Name: arrow.Name,
                // 1px above the arrow head there is only its line (its last part goes straight down)
                Line: RunAt(picture, colour, arrow.X, arrow.Base - 1, reach: 6),
                // 2px under the top of the arrow head (it is 8px high and 10px wide at the top)
                ArrowHead: ShapeAt(picture, colour, arrow.X, arrow.Base + 2, reach: 10)));
        }

        var makers = new List<MakerLine>();
        foreach (var maker in answer.Makers.Where(maker => OnScreen(maker.X)))
        {
            var colour = ParseColour(maker.Colour);
            makers.Add(new MakerLine(
                Name: maker.Name,
                // 2px under the card, and 2px above the middle of the merger box or the lane (the box covers more)
                Top: RunAt(picture, colour, maker.X, maker.From + 2, reach: 6),
                Bottom: RunAt(picture, colour, maker.X, Math.Max(maker.From + 3, maker.To - 13), reach: 6)));
        }
        return new Lines(arrows, makers);
    }

    // Reads, for every belt, where its merger line is and where its merger boxes and splitter boxes are drawn
    // (in CSS pixels of the window). No screenshot: the places come from the drawing itself.
    // A box belongs to the belt whose lane (.line-lane, the room under its card) it sits in.
    public async Task<List<BeltBoxes>> Belts()
    {
        var json = await page.EvaluateAsync<string>(@"() => {
            const svg = document.querySelector('.manifold-lines');
            const layer = svg.getBoundingClientRect();
            const numbers = d => d.match(/-?\d+(\.\d+)?(e-?\d+)?/g).map(Number);
            const boxes = [...svg.querySelectorAll('.ml-box')].map(box => {
                const rect = box.querySelector('rect');
                return {
                    merger: box.parentElement.classList.contains('ml-merger'),
                    name: box.textContent.trim(),
                    x: Number(rect.getAttribute('x')) + Number(rect.getAttribute('width')) / 2 + layer.left,
                    y: Number(rect.getAttribute('y')) + Number(rect.getAttribute('height')) / 2 + layer.top
                };
            });
            const trunks = [...svg.querySelectorAll('.ml-trunk')].map(trunk => {
                const d = trunk.getAttribute('d');
                const n = numbers(d);               // M x cardBottom V lane H end ...
                // Walk the path (only M, V and H) and keep every piece that goes sideways: its height and both ends.
                const pieces = [];
                let x = 0, y = 0;
                for (const [, command, value, second] of d.matchAll(/([MVH])\s*(-?[\d.e-]+)(?:\s+(-?[\d.e-]+))?/g)) {
                    if (command === 'M') { x = Number(value); y = Number(second); }
                    else if (command === 'V') y = Number(value);
                    else {
                        pieces.push({ y: y + layer.top, from: x + layer.left, to: Number(value) + layer.left });
                        x = Number(value);
                    }
                }
                return { x: n[0] + layer.left, top: n[2] + layer.top, horizontals: (d.match(/H/g) || []).length, pieces };
            });
            const belts = [...document.querySelectorAll('.line-slot')].map(slot => {
                const lane = slot.querySelector('.line-lane').getBoundingClientRect();
                const inside = (x, y) => x >= lane.left && x <= lane.right && y >= lane.top && y <= lane.bottom;
                const trunk = trunks.find(trunk => inside(trunk.x, trunk.top));
                const here = boxes.filter(box => inside(box.x, box.y));
                return trunk === undefined ? null : {
                    name: slot.dataset.line, top: trunk.top, horizontals: trunk.horizontals, pieces: trunk.pieces,
                    mergers: here.filter(box => box.merger).map(({ name, x, y }) => ({ name, x, y })),
                    splitters: here.filter(box => !box.merger).map(({ name, x, y }) => ({ name, x, y }))
                };
            });
            return JSON.stringify(belts.filter(belt => belt !== null));
        }");
        return JsonSerializer.Deserialize<List<BeltBoxes>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
    }

    public async ValueTask DisposeAsync()
    {
        await browser.DisposeAsync();
        playwright.Dispose();
    }

    // The pixels with this colour on one row of the screen, next to cssX.
    // cssX and cssY are CSS pixels, reach is how far left and right of cssX it looks. null = no line found there.
    private Run? RunAt(Picture picture, Rgb colour, double cssX, double cssY, double reach)
    {
        var y = (int)Math.Floor(cssY * scale);
        var from = (int)Math.Floor((cssX - reach) * scale);
        var to = (int)Math.Ceiling((cssX + reach) * scale);
        var middle = cssX * scale;

        Run? best = null;
        int? start = null;
        for (var x = from; x <= to + 1; x++)
        {
            var isLine = x <= to && picture.Is(x, y, colour);
            if (isLine && start is null)
            {
                start = x;
            }
            else if (!isLine && start is not null)
            {
                var run = new Run(start.Value, x - 1);
                // more than one line on this row: keep the one closest to cssX
                if (best is null || Math.Abs(run.Middle - middle) < Math.Abs(best.Middle - middle))
                {
                    best = run;
                }
                start = null;
            }
        }
        return best;
    }

    // The arrow head on one row of the screen: where its middle is and how wide it is, in screen pixels.
    // An arrow head has slanted edges, and the browser draws a slanted edge with half-coloured pixels.
    // So here every pixel counts by HOW MUCH of the arrow colour it has (0 = the background, 1 = the full colour),
    // and the middle is the weighted middle of all of them. null = nothing with the arrow colour there.
    private Shape? ShapeAt(Picture picture, Rgb colour, double cssX, double cssY, double reach)
    {
        var y = (int)Math.Floor(cssY * scale);
        var from = (int)Math.Floor((cssX - reach) * scale);
        var to = (int)Math.Ceiling((cssX + reach) * scale);

        // the pixel at the far left of the row is the background (the arrow head is 5px to each side, reach is more)
        var background = picture.At(from, y);
        double full = Distance(colour, background);
        if (full == 0)
        {
            return null;
        }

        double sum = 0, weight = 0;
        for (var x = from; x <= to; x++)
        {
            var part = Math.Min(1, Distance(picture.At(x, y), background) / full);
            sum += (x + 0.5) * part;
            weight += part;
        }
        return weight < 0.5 ? null : new Shape(sum / weight, weight);
    }

    // How far two colours are apart: the differences of red, green and blue added up.
    private static int Distance(Rgb one, Rgb other) =>
        Math.Abs(one.Red - other.Red) + Math.Abs(one.Green - other.Green) + Math.Abs(one.Blue - other.Blue);

    // Tells manifold-lines.js to draw again (a window "resize" draws again, see draw), then waits until the browser
    // has drawn the page (two frames).
    private Task Redraw() =>
        page.EvaluateAsync(@"() => {
            window.dispatchEvent(new Event('resize'));
            return new Promise(done => requestAnimationFrame(() => requestAnimationFrame(done)));
        }");

    // "rgb(110, 110, 110)" -> Rgb
    private static Rgb ParseColour(string text)
    {
        var numbers = Regex.Matches(text, @"\d+");
        if (!text.StartsWith("rgb") || numbers.Count < 3)
        {
            throw new NotSupportedException($"The colour \"{text}\" is not an rgb colour.");
        }
        return new Rgb(int.Parse(numbers[0].Value), int.Parse(numbers[1].Value), int.Parse(numbers[2].Value));
    }

    // What the page answers in Measure (step 1).
    private record PageAnswer(double ViewLeft, double ViewRight, List<PageArrow> Arrows, List<PageMaker> Makers);
    private record PageArrow(string Name, double X, double Base, double Tip, string Colour);
    private record PageMaker(string Name, double X, double From, double To, string Colour);
}

// A piece of a line on one row of the screen: from screen pixel First to screen pixel Last.
public record Run(int First, int Last)
{
    // The middle of the piece. Pixel 10 goes from 10 to 11, so the piece 10 to 11 has its middle at 11.
    public double Middle => (First + Last + 1) / 2.0;

    // How many screen pixels wide the piece is.
    public int Width => Last - First + 1;

    public override string ToString() => $"{First} to {Last}";
}

// A drawing with slanted edges on one row of the screen (the arrow head): its middle and its width, in screen pixels.
// Both can have a part of a pixel, because the edge pixels count by how much colour they have.
public record Shape(double Middle, double Width)
{
    public override string ToString() => $"middle {Middle:0.##}, {Width:0.#} wide";
}

// One arrow as it is drawn on the screen: the line just above the arrow head, and the arrow head.
public record ArrowLine(string Name, Run? Line, Shape? ArrowHead);

// One maker line (from under a maker's card down to its lane or merger box): just under the card, and lower down.
public record MakerLine(string Name, Run? Top, Run? Bottom);

// Everything Measure found on the screen.
public record Lines(List<ArrowLine> Arrows, List<MakerLine> Makers);

// One belt as Belts reads it: Name is its data-line ("item id/number"), Top is the height of its merger line,
// Horizontals is how many pieces of its main line go sideways (1 = one line, 2 = a second line under it),
// Pieces are those pieces themselves, in the order the line is drawn.
public record BeltBoxes(string Name, double Top, int Horizontals, List<Box> Mergers, List<Box> Splitters, List<Piece> Pieces);

// One piece of a main line that goes sideways: at height Y, drawn from From to To (CSS pixels of the window).
// From is bigger than To when the piece goes to the left.
public record Piece(double Y, double From, double To)
{
    public double Left => Math.Min(From, To);
    public double Right => Math.Max(From, To);

    public override string ToString() => $"at height {Y:0.#} from {From:0.#} to {To:0.#}";
}

// One box on a lane, like "Merger 1" or "Splitter 2": X and Y are its middle, in CSS pixels of the window.
public record Box(string Name, double X, double Y);
