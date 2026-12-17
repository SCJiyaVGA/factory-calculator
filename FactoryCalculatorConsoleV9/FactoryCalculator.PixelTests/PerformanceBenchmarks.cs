using System.Text.Json;
using Microsoft.Playwright;

namespace FactoryCalculator.PixelTests;

// Opt-in measurement, separate from pass/fail regressions. Run the same executable against
// both versions with FACTORY_BENCHMARK_WEB_DIR and FACTORY_BENCHMARK_OUTPUT set.
[Collection("Page")]
public class PerformanceBenchmarks(PageServer server)
{
    [Fact(Explicit = true)]
    public async Task MeasureThreeIdenticalLargePlans()
    {
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Channel = "msedge", Headless = true });
        var samples = new List<object>();
        for (var iteration = 0; iteration < 3; iteration++)
        {
            var page = await browser.NewPageAsync(new()
            {
                ViewportSize = new ViewportSize { Width = 1400, Height = 1000 },
                DeviceScaleFactor = 1
            });
            await page.AddInitScriptAsync("""
                window.firstCardAt = null;
                new MutationObserver(() => {
                    if (window.firstCardAt === null && document.querySelector('.tile-name'))
                        window.firstCardAt = performance.now();
                }).observe(document, { subtree: true, childList: true });
                """);
            await page.GotoAsync(server.Url);
            await page.WaitForSelectorAsync("#item option[value]:not([value=''])", new() { State = WaitForSelectorState.Attached });
            await page.SelectOptionAsync("#belt-level", "Mk6");
            await page.SelectOptionAsync("#pipe-level", "Mk2");
            await page.SelectOptionAsync("#item", new SelectOptionValue { Label = "Plutonium Fuel Rod" });
            await page.EvaluateAsync("() => document.fonts.ready");
            await page.FillAsync("#rate", "10", new() { Timeout = 120000 });
            await page.WaitForSelectorAsync(".ml-arrow", new() { State = WaitForSelectorState.Attached, Timeout = 120000 });
            var initialMs = await page.EvaluateAsync<double>("() => new Promise(done => requestAnimationFrame(() => requestAnimationFrame(() => done(performance.now() - window.firstCardAt))))");
            var machines = await page.Locator(".machine-tile").CountAsync();
            var session = await page.Context.NewCDPSessionAsync(page);
            await session.SendAsync("Performance.enable");
            var layoutsBefore = await Layouts(session);
            var redrawMs = await page.EvaluateAsync<double>("""
                async () => {
                    const module = await import('./js/manifold-lines.js');
                    const start = performance.now();
                    module.draw(document.querySelector('.manifold'));
                    return performance.now() - start;
                }
                """);
            var redrawLayouts = await Layouts(session) - layoutsBefore;
            var scroll = await page.EvaluateAsync<JsonElement>("""
                async () => {
                    const svg = document.querySelector('.manifold-lines');
                    const node = svg.firstElementChild;
                    const start = performance.now();
                    const scroller = document.querySelector('.flow-scroll');
                    scroller.scrollLeft = 100;
                    scroller.dispatchEvent(new Event('scroll'));
                    await new Promise(done => requestAnimationFrame(() => requestAnimationFrame(done)));
                    return { milliseconds: performance.now() - start, retained: node === svg.firstElementChild };
                }
                """);
            var themeMs = await page.EvaluateAsync<double>("""
                () => new Promise(done => {
                    const app = document.querySelector('.app');
                    const start = performance.now();
                    const watcher = new MutationObserver(() => {
                        watcher.disconnect();
                        requestAnimationFrame(() => requestAnimationFrame(() => done(performance.now() - start)));
                    });
                    watcher.observe(app, { attributes: true, attributeFilter: ['class'] });
                    document.querySelector('.theme-toggle').click();
                })
                """);
            samples.Add(new { iteration = iteration + 1, machines, initialMs, redrawMs, redrawLayouts,
                scrollMs = scroll.GetProperty("milliseconds").GetDouble(),
                scrollRetained = scroll.GetProperty("retained").GetBoolean(), themeMs });
            await page.CloseAsync();
        }
        var path = Environment.GetEnvironmentVariable("FACTORY_BENCHMARK_OUTPUT")
            ?? throw new InvalidOperationException("Set FACTORY_BENCHMARK_OUTPUT to the result JSON path.");
        await File.WriteAllTextAsync(path, JsonSerializer.Serialize(new
        {
            browser = browser.Version, viewport = "1400x1000", deviceScaleFactor = 1,
            item = "Plutonium Fuel Rod", rate = 10, belt = "Mk6", pipe = "Mk2", samples
        }, new JsonSerializerOptions { WriteIndented = true }), TestContext.Current.CancellationToken);
    }

    private static async Task<double> Layouts(ICDPSession session)
    {
        var result = await session.SendAsync("Performance.getMetrics");
        return result!.Value.GetProperty("metrics").EnumerateArray()
            .First(metric => metric.GetProperty("name").GetString() == "LayoutCount")
            .GetProperty("value").GetDouble();
    }
}
