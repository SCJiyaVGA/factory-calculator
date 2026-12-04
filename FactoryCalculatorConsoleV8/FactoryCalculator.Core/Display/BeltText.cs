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
    // TODO (Jiya): only the belt speed now: delete the pipeSpeed line and change the return. Tests: BeltTextTests (Option_EachBeltLevel_ShowsBeltSpeed), HomeTests (BeltLevel_SixLevelsInOrder_StartsOnMk1)
    public static string Option(BeltLevel level)
    {
        var levelName = level.ToString().Replace("Mk", "Mk.");
        var beltSpeed = BeltSpeeds.For(level);
        return $"{levelName} · {beltSpeed:F0}/min";
    }

    // The text of one option in the pipe level dropdown, like "Mk.1 · 300 m³/min".
    // TODO (Jiya): write the overload Option(PipeLevel level) here. Tests: BeltTextTests (Option_EachPipeLevel_ShowsPipeSpeed)
    public static string Option(PipeLevel level)
    {
        var levelName = level.ToString().Replace("Mk", "Mk.");
        var pipeSpeed = PipeSpeeds.For(level);
        return $"{levelName} · {pipeSpeed:F0} m³/min";
    }

    // The belt load of one step, like "45 / 60" for a solid or "75 / 300 m³" for a fluid.
    // TODO (Jiya) 4b: take "LineLevels levels" and pass levels to LineSpeeds.For. Tests: BeltTextTests (Load_...), FlowStepTests (BeltLoad_...)
    public static string Load(Item item, double perMinute, LineLevels levels)
    {
        var lineSpeed = LineSpeeds.For(item, levels);
        var unit = item.IsFluid ? " m³" : "";
        var loadText = $"{perMinute.ToString("0.##", CultureInfo.InvariantCulture)} / {lineSpeed.ToString("0.##", CultureInfo.InvariantCulture)}{unit}";
        return loadText;
    }
}

