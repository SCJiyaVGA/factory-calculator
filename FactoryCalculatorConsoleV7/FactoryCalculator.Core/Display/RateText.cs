namespace FactoryCalculator.Core.Display;

using System.Globalization;
using FactoryCalculator.Core.Enums;
using FactoryCalculator.Core.RecipeData;

// Week 6 (#24): Spec.md says a fluid is shown with m³. This is the ONE place that writes a rate as text,
// so the page and the console all show it the same way.
// Tests: RateTextTests

public static class RateText
{
    // TODO (Jiya): #32 ask the item itself if it is a fluid (Fluids.cs goes away), and use the new Item from Models. Tests: RateTextTests
    // "75 m³/min" for a fluid (Fluids.IsFluid), "30/min" for any other item.
    // The number like "0.##" with CultureInfo.InvariantCulture (a dot, on any computer), like the page today.
    public static string For(Item item, double perMinute) => perMinute.ToString("0.##", CultureInfo.InvariantCulture) + (Fluids.IsFluid(item) ? " m³/min" : "/min");
}
