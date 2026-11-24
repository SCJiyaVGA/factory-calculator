namespace FactoryCalculator.Core.Display;

using FactoryCalculator.Core.Enums;

// Week 6 (#24): Spec.md says a fluid is shown with m³. This is the ONE place that writes a rate as text,
// so the page and the console all show it the same way.
// STUB: written by Claude so the code compiles. Jiya: replace the throw with your code.
// Tests: RateTextTests
public static class RateText
{
    // "75 m³/min" for a fluid (Fluids.IsFluid), "30/min" for any other item.
    // The number like "0.##" with CultureInfo.InvariantCulture (a dot, on any computer), like the page today.
    public static string For(Item item, double perMinute) => throw new NotImplementedException();
}
