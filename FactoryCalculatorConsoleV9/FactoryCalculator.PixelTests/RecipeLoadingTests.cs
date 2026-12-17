using Microsoft.Playwright;

namespace FactoryCalculator.PixelTests;

[Collection("Page")]
public class RecipeLoadingTests(PageServer server)
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task RecipeFailure_RetryLoadsAWorkingCalculatorWithoutReload(bool invalidJson)
    {
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Channel = "msedge", Headless = true });
        var page = await browser.NewPageAsync();
        var errors = new List<string>();
        page.PageError += (_, error) => errors.Add(error);
        var requests = 0;
        await page.RouteAsync("**/recipes.json", async route =>
        {
            requests++;
            if (requests == 1)
                await route.FulfillAsync(new() { Status = invalidJson ? 200 : 503, ContentType = "application/json", Body = invalidJson ? "{" : "" });
            else
                await route.ContinueAsync();
        });

        await page.GotoAsync(server.Url);
        await page.WaitForSelectorAsync(".recipe-load-error[role='alert']", new() { Timeout = 10000 });
        Assert.Equal(0, await page.Locator(".loading").CountAsync());
        Assert.Equal(0, await page.Locator("#item").CountAsync());
        await page.GetByRole(AriaRole.Button, new() { Name = "Retry", Exact = true }).ClickAsync();

        await page.WaitForSelectorAsync("#item option[value]:not([value=''])", new() { State = WaitForSelectorState.Attached });
        Assert.Equal(2, requests);
        Assert.Equal(0, await page.Locator(".recipe-load-error").CountAsync());
        Assert.Equal(0, await page.Locator(".recipe-retry").CountAsync());
        await page.SelectOptionAsync("#item", new SelectOptionValue { Label = "Iron Ore" });
        await page.FillAsync("#rate", "60");
        await page.WaitForSelectorAsync(".manifold-lines .ml-arrow");
        Assert.Equal("60", await page.Locator("#rate").InputValueAsync());
        Assert.Empty(errors);
    }
}
