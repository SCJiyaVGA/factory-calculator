using Bunit;
using FactoryCalculator.Core.Calculation;
using FactoryCalculator.Core.Enums;
using FactoryCalculator.Core.Models;
using FactoryCalculator.Web.Components;
using FactoryCalculator.Web.Pages;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;

namespace FactoryCalculator.Tests.Web;

// These describe the next behavior. Home still needs the rate-delay implementation.
public class HomeDebounceTests : BunitContext
{
    private readonly ManualTimeProvider clock = new();
    private readonly List<Task> inputEvents = [];
    private readonly BunitJSModuleInterop scroll;
    private readonly BunitJSModuleInterop lines;

    public HomeDebounceTests()
    {
        Services.AddSingleton<TimeProvider>(clock);
        JSInterop.Mode = JSRuntimeMode.Loose;
        scroll = JSInterop.SetupModule("./js/flow-scroll.js");
        lines = JSInterop.SetupModule("./js/manifold-lines.js");
        scroll.Mode = JSRuntimeMode.Loose;
        lines.Mode = JSRuntimeMode.Loose;
    }

    private IRenderedComponent<Home> OpenPage()
    {
        var server = new FakeRecipeServer(TestRecipes.Json(), doorOpen: true);
        Services.AddSingleton(server.Client());
        var page = Render<Home>();
        page.WaitForElement("#item").Change(TestItems.IronPlate.Id.ToString());
        return page;
    }

    private async Task TypeAsync(IRenderedComponent<Home> page, string amount)
    {
        // Do not wait for the complete event handler: it may be awaiting the typing delay.
        inputEvents.Add(page.Find("#rate").InputAsync(new ChangeEventArgs { Value = amount }));
        await page.InvokeAsync(() => { });
    }

    private Task AdvanceAsync(IRenderedComponent<Home> page, int milliseconds) =>
        page.InvokeAsync(() => clock.Advance(TimeSpan.FromMilliseconds(milliseconds)));

    private async Task FinishInputEventsAsync()
    {
        await Task.WhenAll(inputEvents).WaitAsync(TimeSpan.FromSeconds(2), Xunit.TestContext.Current.CancellationToken);
        inputEvents.Clear();
    }

    private static ManifoldPlan Plan(IRenderedComponent<Home> page) =>
        Assert.Single(page.FindComponents<ManifoldView>()).Instance.Plan;

    private async Task ShowInitialPlanAsync(IRenderedComponent<Home> page)
    {
        await TypeAsync(page, "120");
        await AdvanceAsync(page, 200);
        page.WaitForAssertion(() => Assert.Equal(120, Plan(page).Wanted));
        await FinishInputEventsAsync();
    }

    [Fact]
    public async Task ValidAmount_WaitsUntil200MillisecondsBeforeShowingThePlan()
    {
        var page = OpenPage();

        await TypeAsync(page, "120");

        Assert.Equal("120", page.Find("#rate").GetAttribute("value"));
        Assert.Empty(page.FindComponents<ManifoldView>());
        await AdvanceAsync(page, 199);
        Assert.Empty(page.FindComponents<ManifoldView>());

        await AdvanceAsync(page, 1);

        page.WaitForAssertion(() => Assert.Equal(120, Plan(page).Wanted));
        await FinishInputEventsAsync();
    }

    [Fact]
    public async Task RapidTyping_RestartsTheDelayAndOnlyShowsTheLatestAmount()
    {
        var page = OpenPage();

        foreach (var amount in new[] { "1", "10", "100" })
        {
            await TypeAsync(page, amount);
            Assert.Empty(page.FindComponents<ManifoldView>());
            await AdvanceAsync(page, 100);
        }
        await TypeAsync(page, "1000");
        await AdvanceAsync(page, 199);
        Assert.Empty(page.FindComponents<ManifoldView>());

        await AdvanceAsync(page, 1);

        page.WaitForAssertion(() => Assert.Equal(1000, Plan(page).Wanted));
        await FinishInputEventsAsync();
        var latestPlan = Plan(page);
        await AdvanceAsync(page, 1000);
        Assert.Same(latestPlan, Plan(page));
    }

    [Theory]
    [InlineData("")]
    [InlineData("0")]
    [InlineData("-1")]
    [InlineData("abc")]
    [InlineData("1.5")]
    public async Task InvalidInput_ShowsTheErrorAndHidesOldOutputImmediately_AndCancelsPendingInput(string invalid)
    {
        var page = OpenPage();
        await ShowInitialPlanAsync(page);
        await TypeAsync(page, "240");

        await TypeAsync(page, invalid);

        Assert.Equal("Please type a whole number above 0.", page.Find(".rate-error").TextContent.Trim());
        Assert.Empty(page.FindAll(".output"));
        Assert.Empty(page.FindAll(".plan-error"));
        await AdvanceAsync(page, 1000);
        await FinishInputEventsAsync();
        Assert.Empty(page.FindComponents<ManifoldView>());
        Assert.Empty(page.FindAll(".output"));
        Assert.Equal(0, clock.ActiveTimers);
    }

    [Fact]
    public async Task InvalidInputThenValidInput_StartsAFreshDelay()
    {
        var page = OpenPage();
        await TypeAsync(page, "120");
        await AdvanceAsync(page, 150);
        await TypeAsync(page, "abc");

        await TypeAsync(page, "240");
        Assert.Empty(page.FindAll(".rate-error"));
        await AdvanceAsync(page, 199);
        Assert.Empty(page.FindComponents<ManifoldView>());

        await AdvanceAsync(page, 1);

        page.WaitForAssertion(() => Assert.Equal(240, Plan(page).Wanted));
        await FinishInputEventsAsync();
    }

    [Fact]
    public async Task ItemChangeWhileWaiting_NeverRestoresTheOldItem()
    {
        var page = OpenPage();
        await ShowInitialPlanAsync(page);
        await TypeAsync(page, "240");

        page.Find("#item").Change(TestItems.Screw.Id.ToString());
        Assert.All(page.FindComponents<ManifoldView>(), view => Assert.Equal(TestItems.Screw, view.Instance.Plan.Item));
        await AdvanceAsync(page, 200);

        page.WaitForAssertion(() =>
        {
            Assert.Equal(TestItems.Screw, Plan(page).Item);
            Assert.Equal(240, Plan(page).Wanted);
        });
        await FinishInputEventsAsync();
        var latestPlan = Plan(page);
        await AdvanceAsync(page, 1000);
        Assert.Same(latestPlan, Plan(page));
    }

    [Fact]
    public async Task ClearingTheItemWhileWaiting_KeepsOutputHidden()
    {
        var page = OpenPage();
        await TypeAsync(page, "120");

        page.Find("#item").Change("");

        Assert.Empty(page.FindAll(".output"));
        await AdvanceAsync(page, 1000);
        await FinishInputEventsAsync();
        Assert.Empty(page.FindAll(".output"));
        Assert.Empty(page.FindAll(".plan-error"));
        Assert.Equal(0, clock.ActiveTimers);
    }

    [Theory]
    [InlineData("#belt-level", "Mk6", BeltLevel.Mk6, PipeLevel.Mk1)]
    [InlineData("#pipe-level", "Mk2", BeltLevel.Mk1, PipeLevel.Mk2)]
    public async Task LevelChangeWhileWaiting_UsesTheLatestLevels(
        string selector, string value, BeltLevel belt, PipeLevel pipe)
    {
        var page = OpenPage();
        var item = selector == "#pipe-level" ? TestItems.Plastic : TestItems.IronPlate;
        page.Find("#item").Change(item.Id.ToString());
        await ShowInitialPlanAsync(page);
        await TypeAsync(page, "240");

        page.Find(selector).Change(value);
        await AdvanceAsync(page, 200);

        page.WaitForAssertion(() =>
        {
            Assert.Equal(240, Plan(page).Wanted);
            var view = Assert.Single(page.FindComponents<ManifoldView>()).Instance;
            Assert.Equal(new LineLevels(belt, pipe), view.Levels);
            Assert.Equal(belt, page.FindComponent<OutputBox>().Instance.Levels.Belt);
            // Check the calculated lines too, not only the dropdown values passed to the view.
            var expected = new Manifold(TestRecipes.Load()).Plan(item, 240, new LineLevels(belt, pipe), []);
            Assert.Equal(
                expected.MainLines.Select(line => (line.Item, line.Number, line.PerMinute, line.Makers.Count)),
                Plan(page).MainLines.Select(line => (line.Item, line.Number, line.PerMinute, line.Makers.Count)));
        });
        await FinishInputEventsAsync();
        var latestPlan = Plan(page);
        await AdvanceAsync(page, 1000);
        Assert.Same(latestPlan, Plan(page));
    }

    [Fact]
    public async Task ClosingThePage_CancelsTheDelayAndDoesNotDrawLater()
    {
        var page = OpenPage();
        await TypeAsync(page, "120");
        Assert.True(clock.ActiveTimers > 0, "A valid rate should have a pending typing delay.");

        await DisposeComponentsAsync();

        Assert.Equal(0, clock.ActiveTimers);
        var callsAfterClose = JSInterop.Invocations.Count;
        var drawsAfterClose = lines.Invocations["draw"].Count;
        var linksAfterClose = scroll.Invocations["link"].Count;
        clock.Advance(TimeSpan.FromSeconds(1));
        await FinishInputEventsAsync();
        Assert.Equal(callsAfterClose, JSInterop.Invocations.Count);
        Assert.Equal(drawsAfterClose, lines.Invocations["draw"].Count);
        Assert.Equal(linksAfterClose, scroll.Invocations["link"].Count);
    }
}
