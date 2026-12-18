// Written by Claude (#45, drafted by Sol). Real browser check for the top node dropdown.
using Microsoft.Playwright;

namespace FactoryCalculator.PixelTests;

[Collection("Page")]
public class NodeQualityTests(PageServer server)
{
    // A browser must show Pure on every node, then disabled Mixed after one changes.
    [Fact]
    public async Task TopNode_PureThenImpure_ShowsDisabledMixed()
    {
        // Arrange
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(
            new BrowserTypeLaunchOptions { Channel = "msedge", Headless = true });
        // Viewport and loading timeout: LineSpeedTests.cs:28-36.
        var page = await browser.NewPageAsync(new BrowserNewPageOptions
        {
            ViewportSize = new ViewportSize { Width = 1400, Height = 1000 }
        });
        await page.GotoAsync(server.Url);
        await page.WaitForSelectorAsync("#item option[value]:not([value=''])",
            new PageWaitForSelectorOptions
            {
                Timeout = 60000,
                State = WaitForSelectorState.Attached
            });
        // Iron Plate 60 has two Miners on Mk.1: ManifoldTests.cs:417-442.
        await page.SelectOptionAsync("#item", new SelectOptionValue { Label = "Iron Plate" });
        await page.FillAsync("#rate", "60");
        var nodes = page.Locator(".line-node-quality");
        await Assertions.Expect(nodes).ToHaveCountAsync(2);

        // Act
        await page.SelectOptionAsync("#node-quality", "Pure");
        // Assert: read browser values, including every node.
        foreach (var node in await nodes.AllAsync())
            await Assertions.Expect(node).ToHaveValueAsync("Pure");

        // Act: the second Miner remains needed, so its different pick stays.
        // Second Miner index: the two-belt case in HomeTests.cs:1081-1096.
        await nodes.Nth(1).SelectOptionAsync("Impure");
        // Assert
        var top = page.Locator("#node-quality");
        await Assertions.Expect(top).ToHaveValueAsync("Mixed");
        var mixed = top.Locator("option[value='Mixed']");
        await Assertions.Expect(mixed).ToHaveTextAsync("Mixed");
        await Assertions.Expect(mixed).ToBeDisabledAsync();
    }
}
