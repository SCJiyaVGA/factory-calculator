using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace FactoryCalculator.PixelTests;

// Written by Claude (pixel tests). The page in a real browser, at one screen scale.
// It makes a flow, takes a screenshot and tells where the lines of every item are drawn, in screen pixels.
//
// Words:
//   scale        how many screen pixels one CSS pixel is. Windows "Scale 125%" with browser zoom 100% is 1.25.
//   screen pixel one dot of the screen. A line can only start and end on a whole screen pixel.
//   place        where the flows sit between two screen pixels. The browser counts in 64 parts of a screen pixel,
//                so there are 64 places. MoveFlows puts the flows on one of them.
public sealed class FlowPage : IAsyncDisposable
{
    private readonly IPlaywright playwright;
    private readonly IBrowser browser;
    private readonly IPage page;
    private readonly ICDPSession session;
    private readonly double scale;

    private FlowPage(IPlaywright playwright, IBrowser browser, IPage page, ICDPSession session, double scale)
    {
        this.playwright = playwright;
        this.browser = browser;
        this.page = page;
        this.session = session;
        this.scale = scale;
    }

    // Opens the page in Edge with this scale and window width, picks the item and types the amount.
    public static async Task<FlowPage> Open(string url, double scale, int windowWidth, string item, string amount)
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
            await page.WaitForSelectorAsync(".flow-tree");
            await page.EvaluateAsync("() => document.fonts.ready");

            // Only for the tests: a margin that moves all flows a little to the right (see MoveFlows).
            await page.AddStyleTagAsync(new PageAddStyleTagOptions { Content = ".flow-list { margin-left: calc(var(--place, 0) * 1px); }" });

            var flowPage = new FlowPage(playwright, browser, page, session, scale);
            await flowPage.WaitForTheDrawing();

            // Stop right away when the browser did not take the scale: the numbers would mean nothing.
            var pageScale = await page.EvaluateAsync<double>("() => devicePixelRatio");
            if (Math.Abs(pageScale - scale) > 0.001)
            {
                throw new InvalidOperationException($"The browser runs with scale {pageScale}, not {scale}.");
            }
            return flowPage;
        }
        catch
        {
            // The page did not open (or has the wrong scale): close the browser before the error goes on,
            // the test has no FlowPage yet that it could close.
            await browser.DisposeAsync();
            playwright.Dispose();
            throw;
        }
    }

    // Moves all flows to place number "place" (0 to 63): that many 64th parts of a screen pixel to the right.
    public async Task MoveFlows(int place)
    {
        var cssPixels = place / (64 * scale);
        await page.EvaluateAsync("value => document.documentElement.style.setProperty('--place', value)", cssPixels);
        await WaitForTheDrawing();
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
        await WaitForTheDrawing();
    }

    // Takes a screenshot and reads, for every item on the screen, where its lines are drawn.
    public async Task<List<ItemLines>> Measure()
    {
        // 1. Ask the page where every item pill is (in CSS pixels of the whole page) and which colour the lines have.
        var json = await page.EvaluateAsync<string>(@"() => {
            const swatch = document.createElement('i');
            swatch.style.background = 'var(--line)';
            document.querySelector('.app').appendChild(swatch);
            const line = getComputedStyle(swatch).backgroundColor;
            swatch.remove();

            const items = [];
            document.querySelectorAll('.flow-tree').forEach((tree, index) => {
                for (const pill of tree.querySelectorAll('.flow-step > .step-output')) {
                    const box = pill.getBoundingClientRect();
                    const step = pill.parentElement;
                    const branch = step.parentElement;
                    items.push({
                        flow: index + 1,
                        name: pill.querySelector('.step-item').textContent.trim(),
                        left: box.left + scrollX, right: box.right + scrollX, top: box.top + scrollY, bottom: box.bottom + scrollY,
                        // the long line under a shorter flow in an input box: app.css, .flow-box > .flow-branch::after
                        lineUnder: branch.parentElement.classList.contains('flow-box') && pill === step.lastElementChild
                    });
                }
            });
            // what you can see of the flows: the box that scrolls sideways cuts off the rest (app.css, .flow-scroll)
            const view = document.querySelector('.flow-scroll').getBoundingClientRect();
            return JSON.stringify({ line, viewLeft: view.left + scrollX, viewRight: Math.min(view.right, innerWidth) + scrollX, items });
        }");
        var answer = JsonSerializer.Deserialize<PageAnswer>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
        var lineColour = ParseColour(answer.Line);

        // 2. Look at the screenshot: one screen pixel of the page is one pixel of the picture.
        var picture = Picture.FromPng(await page.ScreenshotAsync(new PageScreenshotOptions { FullPage = true }));

        var result = new List<ItemLines>();
        foreach (var item in answer.Items)
        {
            // only the items with their lines on the screen (the flow box scrolls sideways): the lines are in the
            // middle of the pill, and the widest thing that is read there is 10px to each side
            var middle = (item.Left + item.Right) / 2;
            if (middle - 12 < answer.ViewLeft || middle + 12 > answer.ViewRight)
            {
                continue;
            }
            result.Add(new ItemLines(
                Flow: item.Flow,
                Name: item.Name,
                // 12px above the pill there is only the line down into the item
                LineAbove: RunAt(picture, lineColour, middle, item.Top - 12, reach: 6),
                // 4px above the pill the arrow head is drawn (it is 7px high)
                ArrowHead: ShapeAt(picture, lineColour, middle, item.Top - 4, reach: 10),
                // 6px under the pill the long line of a shorter flow goes on
                LineUnder: item.LineUnder ? RunAt(picture, lineColour, middle, item.Bottom + 6, reach: 6) : null,
                HasLineUnder: item.LineUnder));
        }
        return result;
    }

    public async ValueTask DisposeAsync()
    {
        await browser.DisposeAsync();
        playwright.Dispose();
    }

    // The pixels with the line colour on one row of the screen, next to the middle of an item.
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
                // more than one line on this row: keep the one closest to the middle of the item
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
    // So here every pixel counts by HOW MUCH of the line colour it has (0 = the background, 1 = the full line colour),
    // and the middle is the weighted middle of all of them. null = nothing with the line colour there.
    private Shape? ShapeAt(Picture picture, Rgb colour, double cssX, double cssY, double reach)
    {
        var y = (int)Math.Floor(cssY * scale);
        var from = (int)Math.Floor((cssX - reach) * scale);
        var to = (int)Math.Ceiling((cssX + reach) * scale);

        // the pixel at the far left of the row is the background (the arrow head is 6px to each side, reach is more)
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

    // Waits until the browser has drawn the page again (two frames).
    private Task WaitForTheDrawing() =>
        page.EvaluateAsync("() => new Promise(done => requestAnimationFrame(() => requestAnimationFrame(done)))");

    // "rgb(110, 110, 110)" -> Rgb
    private static Rgb ParseColour(string text)
    {
        var numbers = Regex.Matches(text, @"\d+");
        if (!text.StartsWith("rgb") || numbers.Count < 3)
        {
            throw new NotSupportedException($"The line colour \"{text}\" is not an rgb colour.");
        }
        return new Rgb(int.Parse(numbers[0].Value), int.Parse(numbers[1].Value), int.Parse(numbers[2].Value));
    }

    // What the page answers in Measure (step 1).
    private record PageAnswer(string Line, double ViewLeft, double ViewRight, List<PageItem> Items);
    private record PageItem(int Flow, string Name, double Left, double Right, double Top, double Bottom, bool LineUnder);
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

// The lines of one item (one pill) as they are drawn on the screen.
//   LineAbove  the line that comes down into the item
//   ArrowHead  the small arrow head on top of the item
//   LineUnder  the long line under the item, only in an input box (HasLineUnder)
public record ItemLines(int Flow, string Name, Run? LineAbove, Shape? ArrowHead, Run? LineUnder, bool HasLineUnder);
