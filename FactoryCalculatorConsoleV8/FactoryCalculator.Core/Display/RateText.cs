namespace FactoryCalculator.Core.Display;

using System.Globalization;
using FactoryCalculator.Core.Models;

// Tests: RateTextTests

public static class RateText
{
    public static string For(Item item, double perMinute) => perMinute.ToString("0.##", CultureInfo.InvariantCulture) + (item.IsFluid ? " m³/min" : "/min");
}
