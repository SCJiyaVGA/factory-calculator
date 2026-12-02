namespace FactoryCalculator.Core.Display;

using FactoryCalculator.Core.Enums;
using FactoryCalculator.Core.Models;

// Week 7 (#33): Claude made this file with only the stubs and the TODOs. Jiya writes the code.
// The belt texts of the page (Spec.md, Web Page). Numbers like RateText: "0.##" with CultureInfo.InvariantCulture.
// Tests: BeltTextTests

public static class BeltText
{
    // The text of one option in the belt level dropdown, like "Mk.1 · belt 60/min · pipe 300 m³/min".
    // TODO (Jiya): the level name with a dot ("Mk.1"), then the belt speed (BeltSpeeds.For) and the pipe speed (PipeSpeeds.For with PipeSpeeds.LevelFor).
    public static string Option(BeltLevel level)
    {
        throw new NotImplementedException();
    }

    // The belt load of one step, like "45 / 60" for a solid or "75 / 300 m³" for a fluid.
    // TODO (Jiya): the per minute number, " / ", the line speed from LineSpeeds.For, and " m³" only for a fluid.
    public static string Load(Item item, double perMinute, BeltLevel level)
    {
        throw new NotImplementedException();
    }
}
