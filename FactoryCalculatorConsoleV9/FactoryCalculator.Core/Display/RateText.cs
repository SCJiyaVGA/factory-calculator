namespace FactoryCalculator.Core.Display;

using System.Globalization;
using FactoryCalculator.Core.Models;

// Tests: RateTextTests

public static class RateText
{
    // A number for the page: at most 2 decimals, always with a dot, like "37.5" or "120".
    // The only place with this format (BeltText and MachineTileCard use it too). Tests: RateTextTests (Number_...)
    public static string Number(double value)
    {
        return value.ToString("0.##", CultureInfo.InvariantCulture);
    }

    public static string For(Item item, double perMinute) => Number(perMinute) + (item.IsFluid ? " m³/min" : "/min");
}
