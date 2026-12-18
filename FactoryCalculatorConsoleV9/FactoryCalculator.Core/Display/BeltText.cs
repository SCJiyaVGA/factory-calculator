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

    // ===== Week 9 (#44): the texts of the manifold for every item (Spec.md, Web Page, Manifold for every item) =====
    // Week 9 (#44, step 7b-3, Jiya's OK): the old texts of the flows (MainBeltName, Splitter of a MainBelt) are gone.

    // The name of a main line: "Iron Rod main belt 1" for a solid, "Water main pipe 2" for a fluid (Item.IsFluid).
    // The item name comes from DisplayName.For, the number is the line's own Number.
    // Written by Jiya (step 6c). Tests: BeltTextTests (LineName_...)
    public static string LineName(MainLine line) => $"{DisplayName.For(line.Item)} main {(line.Item.IsFluid ? "pipe" : "belt")} {line.Number}";


    // The splitter of one user on its line: "Splitter 1" for the first user, "Splitter 2" for the second, ...,
    // but the last user takes the end: "End of belt" (solid) or "End of pipe" (fluid).
    // Written by Jiya (step 6c). Tests: BeltTextTests (Splitter_...)
    public static string Splitter(MainLine line, LineUser user)
        => Splitter(line.Item, line.Users.IndexOf(user), line.Users.Count);

    // Render loops already know the position, so naming a whole line stays linear.
    public static string Splitter(Item item, int place, int count)
    {
        var endText = item.IsFluid ? "End of pipe" : "End of belt";
        return place == count - 1 ? endText : $"Splitter {place + 1}";
    }

    // The merger of one maker on its line: the first maker starts the line, so it has no merger (null).
    // The second maker has "Merger 1", the third "Merger 2", ...
    // Written by Jiya (step 6c). Tests: BeltTextTests (Merger_...)
    public static string? Merger(MainLine line, LineMaker maker)
        => Merger(line.Makers.IndexOf(maker));

    public static string? Merger(int place) => place == 0 ? null : $"Merger {place}";

    // The warning of the output box (Spec.md, Web Page): null when output.PerMinute is not more than its line speed, else
    // "Belt or pipe speed is not sufficient for the output: one [level] [belt or pipe] carries [line speed] [item] per minute instead of [wanted]."
    // A fluid writes " m³" after the line speed. Numbers like Load: "0.##" with CultureInfo.InvariantCulture.
    // Example: "Belt or pipe speed is not sufficient for the output: one Mk.1 belt carries 60 Screw per minute instead of 100."
    // Written by Jiya (step 6c). Tests: BeltTextTests (OutputWarning_...)
    public static string? OutputWarning(MainLine output, LineLevels levels)
    {
        var speed = LineSpeeds.For(output.Item, levels);
        if (output.PerMinute <= speed)
        {
            return null;
        }
        string level = "";
        if (output.Item.IsFluid)
        {
            level = levels.Pipe.ToString();
        }
        else
        {
            level = levels.Belt.ToString();
        }
        level = level.Replace("Mk", "Mk.");
        var type = output.Item.IsFluid ? "pipe" : "belt";
        var unit = output.Item.IsFluid ? " m³" : "";
        var name = DisplayName.For(output.Item);
        return $"Belt or pipe speed is not sufficient for the output: one {level} {type} carries {speed.ToString("0.##", CultureInfo.InvariantCulture)}{unit} {name} per minute instead of {output.PerMinute.ToString("0.##", CultureInfo.InvariantCulture)}.";
    }
}

