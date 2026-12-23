// Written by Claude (Miner level). Real browser checks for the "Miner level" dropdown at the top.
using Microsoft.Playwright;

namespace FactoryCalculator.PixelTests;

[Collection("Page")]
public class MinerLevelTests(PageServer server)
{
    // 120 Iron Ingot on belt Mk.2 needs 120 Iron Ore. A Normal Miner makes 60 on Mk.1 (2 Miners) and 120 on Mk.2 (1 Miner).
    [Fact]
    public async Task MinerLevel_Mk2_ChangesTheTotalAndTheMiners()
    {
        // Arrange
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Channel = "msedge", Headless = true });
        var page = await OpenPage(browser, 1400);
        await page.SelectOptionAsync("#belt-level", "Mk2");
        await page.SelectOptionAsync("#item", new SelectOptionValue { Label = "Iron Ingot" });
        await page.FillAsync("#rate", "120");
        var minerTotal = page.Locator(".machine-total", new() { HasTextString = "Miner" });
        await Assertions.Expect(minerTotal).ToHaveTextAsync("2 Miner Mk.1");
        await Assertions.Expect(page.Locator(".line-node-quality")).ToHaveCountAsync(2);

        // Act
        await page.SelectOptionAsync("#miner-level", "Mk2");

        // Assert: the total and the number of Miner cards both follow
        await Assertions.Expect(minerTotal).ToHaveTextAsync("1 Miner Mk.2");
        await Assertions.Expect(page.Locator(".line-node-quality")).ToHaveCountAsync(1);
    }

    // The top bar has one more field now. At every width: no field sticks out of the bar, no label wraps,
    // and no two fields cover each other. The widths are on both sides of every layout change in app.css.
    // The 7 fields are on 1 row, on 2 rows (4 + 3), on 4 rows (2 by 2) or on 7 rows (a phone).
    [Theory]
    [InlineData(1920, 1)]
    [InlineData(1440, 1)]
    [InlineData(1240, 1)]
    [InlineData(1239, 2)]
    [InlineData(900, 2)]
    [InlineData(899, 4)]
    [InlineData(520, 4)]
    [InlineData(519, 7)]
    [InlineData(390, 7)]
    public async Task FormBar_EveryFieldFits(int width, int expectedRows)
    {
        // Arrange and Act
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Channel = "msedge", Headless = true });
        var page = await OpenPage(browser, width);

        // Assert: the page gives back a list of problems
        var problems = await page.EvaluateAsync<string[]>("""
            () => {
                const bar = document.querySelector('.form-bar').getBoundingClientRect();
                const parts = [...document.querySelectorAll('.form-bar .panel-title, .form-bar .form-field')];
                const name = part => part.textContent.trim().slice(0, 12);
                const found = [];
                for (const part of parts) {
                    const box = part.getBoundingClientRect();
                    if (box.left < bar.left || box.right > bar.right) found.push(`${name(part)} sticks out of the bar`);
                    if (part.scrollWidth > part.clientWidth + 1) found.push(`${name(part)} is cut`);
                }
                for (let a = 0; a < parts.length; a++)
                    for (let b = a + 1; b < parts.length; b++) {
                        const one = parts[a].getBoundingClientRect(), two = parts[b].getBoundingClientRect();
                        if (one.left < two.right - 1 && two.left < one.right - 1 && one.top < two.bottom - 1 && two.top < one.bottom - 1)
                            found.push(`${name(parts[a])} covers ${name(parts[b])}`);
                    }
                return found;
            }
            """);
        Assert.Empty(problems);
        var rows = await page.EvaluateAsync<int>(
            "() => new Set([...document.querySelectorAll('.form-bar .form-field')].map(field => Math.round(field.getBoundingClientRect().top))).size");
        Assert.Equal(expectedRows, rows);
    }

    private async Task<IPage> OpenPage(IBrowser browser, int width)
    {
        var page = await browser.NewPageAsync(new() { ViewportSize = new ViewportSize { Width = width, Height = 1000 } });
        await page.GotoAsync(server.Url);
        await page.WaitForSelectorAsync("#item option[value]:not([value=''])",
            new() { Timeout = 60000, State = WaitForSelectorState.Attached });
        await page.EvaluateAsync("() => document.fonts.ready");
        return page;
    }
}
