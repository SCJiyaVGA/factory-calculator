using System.Text.Json;
using Microsoft.Playwright;

namespace FactoryCalculator.PixelTests;

[Collection("Page")]
public class NodeQualityLayoutTests(PageServer server)
{
    [Theory]
    [InlineData(1400, false)]
    [InlineData(390, false)]
    [InlineData(1400, true)]
    [InlineData(390, true)]
    public async Task NodeQuality_MatchesFormControlsAndTheirFocusHighlight(int width, bool lightTheme)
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
        if (lightTheme)
        {
            await page.Locator(".theme-toggle").ClickAsync();
            await page.WaitForSelectorAsync(".app.theme-light");
        }
        await page.EvaluateAsync("() => document.fonts.ready");

        var controls = await page.EvaluateAsync<JsonElement>("""
            () => ['item', 'rate', 'belt-level', 'pipe-level', 'miner-level', 'node-quality'].map(id => {
                const node = document.getElementById(id), style = getComputedStyle(node);
                return { id, height: node.getBoundingClientRect().height,
                    width: node.getBoundingClientRect().width,
                    fieldWidth: node.parentElement.getBoundingClientRect().width,
                    fontSize: style.fontSize, fontFamily: style.fontFamily,
                    borderRadius: style.borderRadius, background: style.backgroundColor, color: style.color,
                    padding: style.padding, borderWidth: style.borderWidth, borderStyle: style.borderStyle };
            })
            """);
        var nodeQuality = controls.EnumerateArray().Single(control => control.GetProperty("id").GetString() == "node-quality");
        foreach (var control in controls.EnumerateArray())
        {
            Assert.Equal(control.GetProperty("height").GetDouble(), nodeQuality.GetProperty("height").GetDouble());
            foreach (var property in new[] { "fontSize", "fontFamily", "borderRadius", "background", "color", "padding", "borderWidth", "borderStyle" })
                Assert.Equal(control.GetProperty(property).GetString(), nodeQuality.GetProperty(property).GetString());
        }
        Assert.InRange(Math.Abs(nodeQuality.GetProperty("width").GetDouble() - nodeQuality.GetProperty("fieldWidth").GetDouble()), 0, 1);

        var referenceFocus = await FocusStyle(page, "belt-level");
        var nodeFocus = await FocusStyle(page, "node-quality");
        Assert.NotEqual("none", referenceFocus.GetProperty("shadow").GetString());
        Assert.Equal(referenceFocus.GetProperty("shadow").GetString(), nodeFocus.GetProperty("shadow").GetString());
        Assert.Equal(referenceFocus.GetProperty("border").GetString(), nodeFocus.GetProperty("border").GetString());
        Assert.Empty(errors);
    }

    private static async Task<JsonElement> FocusStyle(IPage page, string id)
    {
        await page.Locator($"#{id}").FocusAsync();
        // Wait for the CSS transition to finish rather than adding an arbitrary sleep.
        await page.WaitForFunctionAsync("id => !document.getElementById(id).getAnimations().some(animation => animation.playState === 'running')", id);
        return await page.EvaluateAsync<JsonElement>("""
            id => {
                const style = getComputedStyle(document.getElementById(id));
                return { shadow: style.boxShadow, border: style.borderColor };
            }
            """, id);
    }
}
