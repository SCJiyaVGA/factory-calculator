namespace FactoryCalculator.Core.Calculation;

using FactoryCalculator.Core.Enums;

// The pipe rules from Spec.md: pipes only have Mk.1 and Mk.2, and the user picks the pipe level on the page.
// Tests: PipeSpeedsTests

public static class PipeSpeeds
{
    // How many m³ one pipe carries per minute on this pipe level.
    public static double For(PipeLevel level) => level switch
    {
        PipeLevel.Mk1 => 300.0,
        PipeLevel.Mk2 => 600.0,
        _ => throw new ArgumentOutOfRangeException(nameof(level))
    };


    // The pipe level that goes with the belt level of the page (there is no pipe dropdown).
    public static PipeLevel LevelFor(BeltLevel level) => level switch
    {
        BeltLevel.Mk1 => PipeLevel.Mk1,
        BeltLevel.Mk2 or BeltLevel.Mk3 or BeltLevel.Mk4 or BeltLevel.Mk5 or BeltLevel.Mk6 => PipeLevel.Mk2,
        _ => throw new ArgumentOutOfRangeException(nameof(level))
    };
}
