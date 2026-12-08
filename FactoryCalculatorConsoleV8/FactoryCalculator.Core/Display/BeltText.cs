namespace FactoryCalculator.Core.Display;

using FactoryCalculator.Core.Enums;
using FactoryCalculator.Core.Models;
using FactoryCalculator.Core.Calculation;
using System.Globalization;

// The belt texts of the page (Spec.md, Web Page). Numbers like RateText: "0.##" with CultureInfo.InvariantCulture.
// Tests: BeltTextTests
public static class BeltText
{
    // The text of one option in the belt level dropdown, like "Mk.1 · 60/min".
    public static string Option(BeltLevel level)
    {
        var levelName = level.ToString().Replace("Mk", "Mk.");
        var beltSpeed = BeltSpeeds.For(level);
        return $"{levelName} · {beltSpeed:F0}/min";
    }

    // The text of one option in the pipe level dropdown, like "Mk.1 · 300 m³/min".
    public static string Option(PipeLevel level)
    {
        var levelName = level.ToString().Replace("Mk", "Mk.");
        var pipeSpeed = PipeSpeeds.For(level);
        return $"{levelName} · {pipeSpeed:F0} m³/min";
    }

    // The belt load of one step, like "45 / 60" for a solid or "75 / 300 m³" for a fluid.
    public static string Load(Item item, double perMinute, LineLevels levels)
    {
        var lineSpeed = LineSpeeds.For(item, levels);
        var unit = item.IsFluid ? " m³" : "";
        var loadText = $"{perMinute.ToString("0.##", CultureInfo.InvariantCulture)} / {lineSpeed.ToString("0.##", CultureInfo.InvariantCulture)}{unit}";
        return loadText;
    }

    // Week 8 (#38, stub by Claude): the name of a main belt, like "Iron Ore main belt 1" (Spec.md, Web Page, Manifold).
    // The number counts only the main belts of that ore: Iron Ore main belt 2, Coal main belt 1.
    // TODO (Jiya): the ore with DisplayName.For, then " main belt ", then the belt's Number. Tests: BeltTextTests (MainBeltName_...)
    public static string MainBeltName(MainBelt belt) => $"{DisplayName.For(belt.Ore)} main belt {belt.Number}";
    // Week 8 (#38, stub by Claude): the splitter of one input on its main belt (Spec.md, Manifold):
    // "Splitter 1" for the first feed, "Splitter 2" for the second, ..., but "End of belt" for the last feed,
    // because the last input takes the end of the main belt and needs no splitter.
    // TODO (Jiya): find the place of feed in belt.Feeds (the first place is 0). The last place gives "End of belt",
    // every other place gives "Splitter " and the place + 1. Tests: BeltTextTests (Splitter_...)
    public static string Splitter(MainBelt belt, BeltFeed feed)
    {
        var place = belt.Feeds.IndexOf(feed);
        return place == belt.Feeds.Count - 1 ? "End of belt" : $"Splitter {place + 1}";
    }
}

