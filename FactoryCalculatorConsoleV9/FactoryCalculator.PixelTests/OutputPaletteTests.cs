using Microsoft.Playwright;

namespace FactoryCalculator.PixelTests;

[Collection("Page")]
public class OutputPaletteTests(PageServer server)
{
    [Theory]
    [InlineData(1400, "60", false)]
    [InlineData(390, "60", false)]
    [InlineData(1400, "120", true)]
    [InlineData(390, "120", true)]
    public async Task OutputPalette_AllEightColorsAreVisibleAndSelectable(
        int width, string amount, bool hasWarning)
    {
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Channel = "msedge", Headless = true });
        var page = await browser.NewPageAsync(new()
        {
            ViewportSize = new ViewportSize { Width = width, Height = 1000 }
        });
        var errors = new List<string>();
        page.PageError += (_, error) => errors.Add(error);
        await page.GotoAsync(server.Url);
        await page.WaitForSelectorAsync("#item option[value]:not([value=''])", new() { State = WaitForSelectorState.Attached });
        await page.SelectOptionAsync("#item", new SelectOptionValue { Label = "Iron Ore" });
        await page.FillAsync("#rate", amount);
        await page.WaitForSelectorAsync(".manifold-lines .ml-arrow");
        await page.EvaluateAsync("() => document.fonts.ready");
        Assert.Equal(hasWarning, await page.Locator(".output-warning").CountAsync() > 0);

        for (var color = 1; color <= 8; color++)
        {
            await page.Locator(".output-box .color-dot").ClickAsync();
            Assert.Equal(8, await page.Locator(".output-box .color-swatch").CountAsync());
            var reachable = await page.EvaluateAsync<bool>("""
                () => {
                    const clip = document.querySelector('.flow-scroll').getBoundingClientRect();
                    return [...document.querySelectorAll('.output-box .color-swatch')].every(button => {
                        const rect = button.getBoundingClientRect();
                        const left = Math.max(0, clip.left), right = Math.min(innerWidth, clip.right);
                        const top = Math.max(0, clip.top), bottom = Math.min(innerHeight, clip.bottom);
                        const x = rect.left + rect.width / 2, y = rect.top + rect.height / 2;
                        return rect.left >= left && rect.right <= right && rect.top >= top && rect.bottom <= bottom &&
                            document.elementFromPoint(x, y) === button;
                    });
                }
                """);
            Assert.True(reachable, $"All eight output colors must be visible and clickable at width {width}, amount {amount}.");

            await page.Locator(".output-box .color-swatch").Nth(color - 1).ClickAsync();
            await Assertions.Expect(page.Locator(".output-box")).ToHaveAttributeAsync("data-color", color.ToString());
            await Assertions.Expect(page.Locator(".output-box .color-palette")).ToHaveCountAsync(0);
        }

        Assert.Empty(errors);
    }
}
