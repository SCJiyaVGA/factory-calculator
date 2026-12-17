using Microsoft.Playwright;

namespace FactoryCalculator.PixelTests;

[Collection("Page")]
public class ThemeStorageTests(PageServer server)
{
    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public async Task BlockedStorage_ThemesAndCalculatorStillWork(bool failRead, bool failWrite)
    {
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Channel = "msedge", Headless = true });
        var page = await browser.NewPageAsync();
        var errors = new List<string>();
        page.PageError += (_, error) => errors.Add(error);
        page.Console += (_, message) =>
        {
            if (message.Type == "error" && message.Text.Contains("Unhandled exception rendering component", StringComparison.OrdinalIgnoreCase))
                errors.Add(message.Text);
        };
        await page.AddInitScriptAsync($$"""
            (() => {
                const get = Storage.prototype.getItem, set = Storage.prototype.setItem;
                window.themeStorageReads = 0;
                window.themeStorageWrites = 0;
                Storage.prototype.getItem = function(key) {
                    if (key === 'theme') {
                        window.themeStorageReads++;
                        if ({{failRead.ToString().ToLowerInvariant()}}) throw new DOMException('Storage access blocked', 'SecurityError');
                    }
                    return get.call(this, key);
                };
                Storage.prototype.setItem = function(key, value) {
                    if (key === 'theme') {
                        window.themeStorageWrites++;
                        if ({{failWrite.ToString().ToLowerInvariant()}}) throw new DOMException('Storage quota exceeded', 'QuotaExceededError');
                    }
                    return set.call(this, key, value);
                };
            })();
            """);

        await page.GotoAsync(server.Url);
        await page.WaitForSelectorAsync("#item option[value]:not([value=''])", new() { State = WaitForSelectorState.Attached, Timeout = 10000 });
        await page.WaitForSelectorAsync(".app.theme-dark");
        await page.Locator(".theme-toggle").ClickAsync();
        await page.WaitForSelectorAsync(".app.theme-light", new() { Timeout = 5000 });
        await Assertions.Expect(page.Locator(".theme-toggle")).ToHaveAttributeAsync("aria-label", "Switch to dark theme");
        await page.Locator(".theme-toggle").ClickAsync();
        await page.WaitForSelectorAsync(".app.theme-dark", new() { Timeout = 5000 });
        await Assertions.Expect(page.Locator(".theme-toggle")).ToHaveAttributeAsync("aria-label", "Switch to light theme");
        await page.WaitForFunctionAsync("() => window.themeStorageReads >= 1 && window.themeStorageWrites >= 2");

        await page.SelectOptionAsync("#item", new SelectOptionValue { Label = "Iron Ore" });
        await page.FillAsync("#rate", "60");
        await page.WaitForSelectorAsync(".manifold-lines .ml-arrow");
        await Assertions.Expect(page.Locator("#blazor-error-ui")).Not.ToBeVisibleAsync();
        Assert.Empty(errors);
    }
}
