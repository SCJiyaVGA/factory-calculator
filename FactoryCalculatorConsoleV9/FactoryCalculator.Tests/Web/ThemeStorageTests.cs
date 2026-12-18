using Bunit;
using FactoryCalculator.Web.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;

namespace FactoryCalculator.Tests.Web;

public class ThemeStorageTests : BunitContext
{
    [Theory]
    [InlineData(true, "Switch to light theme")]
    [InlineData(false, "Switch to dark theme")]
    public void FailedRead_KeepsTheCurrentTheme(bool isDark, string label)
    {
        JSInterop.Setup<string?>("localStorage.getItem", "theme")
            .SetException(new JSException("SecurityError: storage access is blocked"));
        var changes = new List<bool>();

        var component = Render<ThemeToggle>(parameters => parameters
            .Add(p => p.IsDark, isDark)
            .Add(p => p.IsDarkChanged, (bool value) => changes.Add(value)));

        Assert.Empty(changes);
        Assert.Equal(label, component.Find(".theme-toggle").GetAttribute("aria-label"));
        JSInterop.VerifyInvoke("localStorage.getItem", 1);
    }

    [Theory]
    [InlineData(true, false, "light")]
    [InlineData(false, true, "dark")]
    public async Task FailedWrite_StillAppliesTheSelectedTheme(bool isDark, bool expected, string storedValue)
    {
        JSInterop.Setup<string?>("localStorage.getItem", "theme").SetResult(null);
        JSInterop.SetupVoid("localStorage.setItem", "theme", storedValue)
            .SetException(new JSException("QuotaExceededError: storage cannot be written"));
        var changes = new List<bool>();
        var component = Render<ThemeToggle>(parameters => parameters
            .Add(p => p.IsDark, isDark)
            .Add(p => p.IsDarkChanged, (bool value) => changes.Add(value)));

        await component.Find(".theme-toggle").ClickAsync(new MouseEventArgs());

        Assert.Equal([expected], changes);
        JSInterop.VerifyInvoke("localStorage.setItem", 1);
    }

    [Fact]
    public async Task PendingWrite_AppliesTheThemeBeforeSavingFinishes()
    {
        JSInterop.Setup<string?>("localStorage.getItem", "theme").SetResult(null);
        var save = JSInterop.SetupVoid("localStorage.setItem", "theme", "light");
        var changes = new List<bool>();
        var component = Render<ThemeToggle>(parameters => parameters
            .Add(p => p.IsDark, true)
            .Add(p => p.IsDarkChanged, (bool value) => changes.Add(value)));
        var click = component.Find(".theme-toggle").ClickAsync(new MouseEventArgs());
        await component.InvokeAsync(() => { });

        try
        {
            Assert.Equal([false], changes);
            Assert.False(click.IsCompleted);
        }
        finally
        {
            save.SetVoidResult();
            await click.WaitAsync(TimeSpan.FromSeconds(2), Xunit.TestContext.Current.CancellationToken);
        }
    }
}
