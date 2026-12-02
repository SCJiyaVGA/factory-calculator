namespace FactoryCalculator.Core.Calculation;

using FactoryCalculator.Core.Enums;

// Week 7 (#33): Claude made this file with only the stubs and the TODOs. Jiya writes the code.
// Week 7 (#33, split by Claude on Jiya's ask): only the belts. Pipes are in PipeSpeeds, the item's line in LineSpeeds.
// Tests: BeltSpeedsTests

public static class BeltSpeeds
{
    // How many items one belt carries per minute on this level.
    // (Renamed by Claude on Jiya's ask: it was BeltSpeed, Jiya's switch is the same.)
    public static double For(BeltLevel level) => level switch
    {
        BeltLevel.Mk1 => 60.0,
        BeltLevel.Mk2 => 120.0,
        BeltLevel.Mk3 => 270.0,
        BeltLevel.Mk4 => 480.0,
        BeltLevel.Mk5 => 780.0,
        BeltLevel.Mk6 => 1200.0,
        _ => throw new ArgumentOutOfRangeException(nameof(level))
    };
}
