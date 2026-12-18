// Written by Claude (Jiya's wish on 2026-12-18): no empty space above and below the machines of a main belt card.
using Microsoft.Playwright;

namespace FactoryCalculator.PixelTests;

[Collection("Page")]
public class CardGapTests(PageServer server)
{
    // This test is used to test the space inside every main belt card (app.css, .line-card and .line-labels).
    // The expected result is:
    //   - the machine column (.line-makers) is 1 px from the bottom border of its card;
    //   - when the machine column is the taller column, it is also 1 px from the top border;
    //   - the text column keeps its old space: the belt name (.line-head) is 14 px from the top border.
    [Fact]
    public async Task MachineColumn_Is1pxFromTheBorder_TextKeepsItsSpace()
    {
        // Arrange: 120 Iron Rod on Mk.1 has three bands (Iron Ore, Iron Ingot, Iron Rod), like Jiya's screenshot
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(
            new BrowserTypeLaunchOptions { Channel = "msedge", Headless = true });
        var page = await browser.NewPageAsync(new BrowserNewPageOptions
        {
            ViewportSize = new ViewportSize { Width = 1900, Height = 1000 }
        });
        await page.GotoAsync(server.Url);
        await page.WaitForSelectorAsync("#item option[value]:not([value=''])",
            new PageWaitForSelectorOptions { Timeout = 60000, State = WaitForSelectorState.Attached });
        await page.SelectOptionAsync("#item", new SelectOptionValue { Label = "Iron Rod" });
        await page.FillAsync("#rate", "120");
        await page.WaitForSelectorAsync(".manifold-lines .ml-arrow");

        // Act: measure every card in the browser (CSS pixels, from the inside of the border)
        var cards = await page.EvaluateAsync<CardSpace[]>("""
            () => [...document.querySelectorAll('.line-card')].map(card => {
                const style = getComputedStyle(card);
                const box = card.getBoundingClientRect();
                const inTop = box.top + parseFloat(style.borderTopWidth);
                const inBottom = box.bottom - parseFloat(style.borderBottomWidth);
                const makers = card.querySelector('.line-makers').getBoundingClientRect();
                const labels = card.querySelector('.line-labels').getBoundingClientRect();
                const head = card.querySelector('.line-head').getBoundingClientRect();
                return {
                    name: card.querySelector('.line-name').textContent,
                    makersTaller: makers.height >= labels.height,
                    top: makers.top - inTop,
                    bottom: inBottom - makers.bottom,
                    head: head.top - inTop
                };
            })
            """);

        // Assert: what must come out
        Assert.NotEmpty(cards);
        Assert.Contains(cards, card => card.MakersTaller);
        var wrong = new List<string>();
        foreach (var card in cards)
        {
            if (Math.Abs(card.Bottom - 1) > 0.05) wrong.Add($"{card.Name}: {card.Bottom:0.##} px under the machines, 1 expected");
            if (card.MakersTaller && Math.Abs(card.Top - 1) > 0.05) wrong.Add($"{card.Name}: {card.Top:0.##} px above the machines, 1 expected");
            if (Math.Abs(card.Head - 14) > 0.05) wrong.Add($"{card.Name}: belt name {card.Head:0.##} px from the top, 14 expected");
        }
        Assert.True(wrong.Count == 0, string.Join(Environment.NewLine, wrong));
    }

    // One card, measured in the browser. Playwright fills it from the JavaScript object (names without case),
    // so it needs settable properties and no constructor parameters.
    public record CardSpace
    {
        public string Name { get; init; } = "";
        public bool MakersTaller { get; init; }
        public double Top { get; init; }
        public double Bottom { get; init; }
        public double Head { get; init; }
    }
}
