// These tests were written by Claude as the "teammate", before the code exists.
// Jiya writes ThemeToggle.razor to make them pass:
// a component in Web (folder Components, namespace FactoryCalculator.Web.Components) with
//   [Parameter] bool IsDark
//   [Parameter] EventCallback<bool> IsDarkChanged    (so the page can use @bind-IsDark)
//   @inject IJSRuntime JS
// What it does:
//   - When it first shows, it reads localStorage key "theme".
//     If the value is "light", it calls IsDarkChanged with false. Anything else: it does nothing.
//   - The button has class .theme-toggle.
//     aria-label is "Switch to light theme" when IsDark, "Switch to dark theme" when not.
//   - A click calls IsDarkChanged with the opposite value,
//     and saves "light" or "dark" with localStorage.setItem("theme", ...).
//
// bUnit has a fake JavaScript (JSInterop). It is strict: every JS call must be set up first,
// or the test fails. That is how we check the right calls are made.
using Bunit;
using FactoryCalculator.Web.Components;

namespace FactoryCalculator.Tests.Web;

public class ThemeToggleTests : BunitContext
{
    // The last value the toggle sent to the page, or null if it sent nothing.
    private bool? _sentToPage;

    // Draws the toggle. savedTheme is what the fake localStorage gives back.
    private IRenderedComponent<ThemeToggle> RenderToggle(bool isDark, string? savedTheme)
    {
        JSInterop.Setup<string?>("localStorage.getItem", "theme").SetResult(savedTheme);
        // SetVoidResult: the fake save finishes right away (without it, the await would wait forever).
        JSInterop.SetupVoid("localStorage.setItem", "theme", "light").SetVoidResult();
        JSInterop.SetupVoid("localStorage.setItem", "theme", "dark").SetVoidResult();

        return Render<ThemeToggle>(parameters => parameters
            .Add(p => p.IsDark, isDark)
            .Add(p => p.IsDarkChanged, (bool value) => _sentToPage = value));
    }

//This test is used to test the button text for screen readers when the page is dark.
    // The expected result is aria-label "Switch to light theme".
    [Fact]
    public void Dark_ButtonSaysSwitchToLight()
    {
        // Arrange and Act: draw the toggle on a dark page, nothing saved
        var component = RenderToggle(isDark: true, savedTheme: null);

        // Assert: what must come out
        Assert.Equal("Switch to light theme", component.Find(".theme-toggle").GetAttribute("aria-label"));
    }
//End of Dark Label Test

//This test is used to test the button text for screen readers when the page is light.
    // The expected result is aria-label "Switch to dark theme".
    [Fact]
    public void Light_ButtonSaysSwitchToDark()
    {
        // Arrange and Act: draw the toggle on a light page
        var component = RenderToggle(isDark: false, savedTheme: "light");

        // Assert: what must come out
        Assert.Equal("Switch to dark theme", component.Find(".theme-toggle").GetAttribute("aria-label"));
    }
//End of Light Label Test

//This test is used to test that the toggle reads the saved theme when it first shows.
    // The expected result is one call to localStorage.getItem.
    [Fact]
    public void FirstShow_ReadsSavedTheme()
    {
        // Arrange and Act: draw the toggle
        RenderToggle(isDark: true, savedTheme: null);

        // Assert: what must come out
        JSInterop.VerifyInvoke("localStorage.getItem", 1);
    }
//End of Reads Saved Theme Test

//This test is used to test that a saved "light" theme is sent to the page.
    // The expected result is IsDarkChanged is called with false.
    [Fact]
    public void SavedLight_TellsPageToBeLight()
    {
        // Arrange and Act: draw the toggle on a dark page, but "light" is saved
        RenderToggle(isDark: true, savedTheme: "light");

        // Assert: what must come out
        Assert.False(_sentToPage);
    }
//End of Saved Light Test

//This test is used to test that nothing changes when no theme is saved yet (first visit), or "dark" is saved.
    // The expected result is IsDarkChanged is not called, so the page stays dark.
    [Theory]
    [InlineData(null)]
    [InlineData("dark")]
    public void NothingOrDarkSaved_PageStaysDark(string? savedTheme)
    {
        // Arrange and Act: draw the toggle on a dark page
        RenderToggle(isDark: true, savedTheme: savedTheme);

        // Assert: what must come out
        Assert.Null(_sentToPage);
    }
//End of Nothing Saved Test

//This test is used to test a click on a dark page.
    // The expected result is IsDarkChanged(false) and "light" is saved.
    [Fact]
    public void ClickOnDark_GoesLightAndSaves()
    {
        // Arrange: draw the toggle on a dark page
        var component = RenderToggle(isDark: true, savedTheme: null);

        // Act: click the button
        component.Find(".theme-toggle").Click();

        // Assert: what must come out
        Assert.False(_sentToPage);
        var saveCall = JSInterop.VerifyInvoke("localStorage.setItem");
        Assert.Equal(["theme", "light"], saveCall.Arguments);
    }
//End of Click Dark Test

//This test is used to test a click on a light page.
    // The expected result is IsDarkChanged(true) and "dark" is saved.
    [Fact]
    public void ClickOnLight_GoesDarkAndSaves()
    {
        // Arrange: draw the toggle on a light page
        var component = RenderToggle(isDark: false, savedTheme: "light");
        _sentToPage = null;

        // Act: click the button
        component.Find(".theme-toggle").Click();

        // Assert: what must come out
        Assert.True(_sentToPage);
        var saveCall = JSInterop.VerifyInvoke("localStorage.setItem");
        Assert.Equal(["theme", "dark"], saveCall.Arguments);
    }
//End of Click Light Test
}
