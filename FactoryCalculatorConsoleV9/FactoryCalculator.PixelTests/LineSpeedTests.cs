using Microsoft.Playwright;

namespace FactoryCalculator.PixelTests;

// Written by Claude (pixel tests, week 9, #44, the slow line drawing): the lines of a big manifold must not keep the
// page busy for seconds.
//
// Run it with the other pixel tests, on request (see LineTests.cs for the command).
//
// Why: Plutonium Fuel Rod 10/min on the highest levels has 3034 machine cards. After Blazor drew the cards,
// manifold-lines.js took about 8.6 seconds before the page answered again (measured on 16 Dec 2026). Two reasons:
// paint ran twice (the ResizeObserver saw the slots get wider and drew everything again), and every paint asked the
// page for places right after adding lines and labels, so the browser laid out the whole page again thousands of times.
// What is measured: the time from the moment the first machine card is on the page (Blazor is done) to the moment the
// page answers again (two animation frames went by), so the Blazor part does not count, only the lines.
[Collection("Page")]
public class LineSpeedTests(PageServer server)
{
//This test is used to test that the lines of a very big manifold are drawn fast enough.
    // The expected result is: Plutonium Fuel Rod 10/min with the highest belt and pipe level has its arrows drawn, and the
    // page answers again within 2 seconds after the first machine card appeared.
    [Fact]
    public async Task Lines_PlutoniumFuelRod10_DrawnWithin2SecondsAfterTheCards()
    {
        // Arrange: Edge without a window, and a watcher that notes when the first card and the first arrow appear
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Channel = "msedge", Headless = true });
        var page = await browser.NewPageAsync(new BrowserNewPageOptions { ViewportSize = new ViewportSize { Width = 1400, Height = 1000 } });
        await page.AddInitScriptAsync("""
            window.firstCardAt = null;
            new MutationObserver(() => {
                if (window.firstCardAt === null && document.querySelector('.tile-name')) window.firstCardAt = performance.now();
            }).observe(document, { subtree: true, childList: true });
            """);
        await page.GotoAsync(server.Url);
        await page.WaitForSelectorAsync("#item option[value]:not([value=''])", new PageWaitForSelectorOptions { Timeout = 60000, State = WaitForSelectorState.Attached });
        await page.EvalOnSelectorAsync("#belt-level", "select => { select.value = select.options[select.options.length - 1].value; select.dispatchEvent(new Event('change', { bubbles: true })); }");
        await page.EvalOnSelectorAsync("#pipe-level", "select => { select.value = select.options[select.options.length - 1].value; select.dispatchEvent(new Event('change', { bubbles: true })); }");
        await page.SelectOptionAsync("#item", new SelectOptionValue { Label = "Plutonium Fuel Rod" });

        // Act: type the amount, wait for the arrows, then wait until the page answers again
        await page.FillAsync("#rate", "10", new PageFillOptions { Timeout = 60000 });
        await page.WaitForSelectorAsync(".manifold-lines .ml-arrow", new PageWaitForSelectorOptions { Timeout = 60000, State = WaitForSelectorState.Attached });
        var answeredAt = await page.EvaluateAsync<double>("() => new Promise(done => requestAnimationFrame(() => requestAnimationFrame(() => done(performance.now()))))");
        var firstCardAt = await page.EvaluateAsync<double>("() => window.firstCardAt");
        var linesTime = answeredAt - firstCardAt;

        // Assert: what must come out
        Assert.True(linesTime <= 2000, $"The lines kept the page busy for {linesTime:0} ms after the first machine card appeared; at most 2000 ms is allowed.");
    }
//End of Lines Speed Test
}
