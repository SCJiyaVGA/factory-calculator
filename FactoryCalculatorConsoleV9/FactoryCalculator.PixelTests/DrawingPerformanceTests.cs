using Microsoft.Playwright;

namespace FactoryCalculator.PixelTests;

[Collection("Page")]
public class DrawingPerformanceTests(PageServer server)
{
    private async Task<IPage> Open(IBrowser browser, double scale = 1)
    {
        var page = await browser.NewPageAsync(new BrowserNewPageOptions
        {
            ViewportSize = new ViewportSize { Width = 1400, Height = 1000 },
            DeviceScaleFactor = (float)scale
        });
        await page.GotoAsync(server.Url);
        await page.WaitForSelectorAsync("#item option[value]:not([value=''])", new() { State = WaitForSelectorState.Attached });
        await page.SelectOptionAsync("#item", new SelectOptionValue { Label = "Screw" });
        await page.FillAsync("#rate", "600");
        await page.WaitForSelectorAsync(".manifold-lines .ml-arrow");
        await page.EvaluateAsync("() => document.fonts.ready");
        await page.EvaluateAsync("() => new Promise(done => requestAnimationFrame(() => requestAnimationFrame(done)))");
        return page;
    }

    [Fact]
    public async Task Drawing_BatchesLayoutWorkInsteadOfOneLayoutPerLabel()
    {
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Channel = "msedge", Headless = true });
        var page = await Open(browser);
        var session = await page.Context.NewCDPSessionAsync(page);
        await session.SendAsync("Performance.enable");
        var before = await Layouts(session);

        await page.EvaluateAsync("async () => (await import('./js/manifold-lines.js')).draw(document.querySelector('.manifold'))");

        var layouts = await Layouts(session) - before;
        Assert.True(layouts <= 8, $"Drawing forced {layouts} layouts; at most 8 batched layout passes are allowed.");
        Assert.True(await page.Locator(".ml-arrow").CountAsync() > 10);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(1.25)]
    [InlineData(1.375)]
    [InlineData(1.5)]
    public async Task Scrolling_RetainsTheDrawingAndKeepsItOnScreenPixels(double scale)
    {
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Channel = "msedge", Headless = true });
        var page = await Open(browser, scale);
        var retained = await page.EvaluateAsync<bool>("""
            async () => {
                const svg = document.querySelector('.manifold-lines');
                const first = svg.firstElementChild;
                const scroller = document.querySelector('.flow-scroll');
                for (let step = 1; step <= 4; step++) {
                    scroller.scrollLeft = step * 31.25;
                    scroller.dispatchEvent(new Event('scroll'));
                    await new Promise(done => requestAnimationFrame(() => requestAnimationFrame(done)));
                }
                const origin = svg.getBoundingClientRect();
                const onGrid = value => Math.abs(value * devicePixelRatio - Math.round(value * devicePixelRatio)) < .02;
                return first === svg.firstElementChild && onGrid(origin.left) && onGrid(origin.top);
            }
            """);

        Assert.True(retained, "Scrolling must keep SVG nodes and align the layer with screen pixels.");
    }

    [Fact]
    public async Task ColorChanges_RetainPathsAndUpdateTheirColors()
    {
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Channel = "msedge", Headless = true });
        var page = await Open(browser);
        await page.EvaluateAsync("() => window.retainedLine = document.querySelector('.ml-line')");

        await page.Locator(".output-box .color-dot").ClickAsync();
        await page.Locator(".output-box .color-swatch").Nth(1).ClickAsync();

        Assert.True(await page.EvaluateAsync<bool>("() => window.retainedLine === document.querySelector('.ml-line')"));
        Assert.Equal("2", await page.Locator(".output-box").GetAttributeAsync("data-color"));
        Assert.True(await page.Locator(".ml-line").Last.Locator(".ml-trunk.palette-2").CountAsync() > 0);
    }

    [Fact]
    public async Task OversizedInput_ShowsAnErrorAndRecoversWithoutJavaScriptErrors()
    {
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Channel = "msedge", Headless = true });
        var page = await Open(browser);
        var errors = new List<string>();
        page.PageError += (_, error) => errors.Add(error);

        await page.FillAsync("#rate", "2147483647");
        await page.WaitForSelectorAsync(".plan-error");
        Assert.Equal(0, await page.Locator(".machine-tile").CountAsync());
        await page.FillAsync("#rate", "60");
        await page.WaitForSelectorAsync(".ml-arrow", new() { State = WaitForSelectorState.Attached });

        Assert.Empty(errors);
    }

    [Fact]
    public async Task FontLoading_InvalidatesMeasuredLabelWidths()
    {
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Channel = "msedge", Headless = true });
        var page = await Open(browser);
        await page.AddStyleTagAsync(new() { Content = ".manifold-lines .ml-box text { font-size: 24px; }" });

        var labelsFit = await page.EvaluateAsync<bool>("""
            async () => {
                document.fonts.dispatchEvent(new Event('loadingdone'));
                await new Promise(done => requestAnimationFrame(() => requestAnimationFrame(done)));
                return [...document.querySelectorAll('.ml-box')].every(box =>
                    Number(box.querySelector('rect').getAttribute('width')) >= box.querySelector('text').getBBox().width + 15.9);
            }
            """);

        Assert.True(labelsFit, "A font change must resize cached splitter and merger labels.");
    }

    [Fact]
    public async Task Stop_CancelsPendingScrollWork()
    {
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Channel = "msedge", Headless = true });
        var page = await Open(browser);
        var retained = await page.EvaluateAsync<bool>("""
            async () => {
                const module = await import('./js/manifold-lines.js');
                const svg = document.querySelector('.manifold-lines');
                const node = svg.firstElementChild;
                document.querySelector('.flow-scroll').dispatchEvent(new Event('scroll'));
                module.stop();
                await new Promise(done => requestAnimationFrame(() => requestAnimationFrame(done)));
                return svg.firstElementChild === node;
            }
            """);

        Assert.True(retained, "A stopped drawing must not be repainted by an old animation frame.");
    }

    private static async Task<double> Layouts(ICDPSession session)
    {
        var result = await session.SendAsync("Performance.getMetrics");
        return result!.Value.GetProperty("metrics").EnumerateArray()
            .First(metric => metric.GetProperty("name").GetString() == "LayoutCount")
            .GetProperty("value").GetDouble();
    }
}
