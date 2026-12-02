namespace FactoryCalculator.Core.Calculation;

using FactoryCalculator.Core.Enums;

// Week 7 (#33, split by Claude on Jiya's ask): Claude made this file with only the stubs and the TODOs. Jiya writes the code.
// The pipe rules from Spec.md: pipes only have Mk.1 and Mk.2, and the pipe level comes from the belt level.
// Tests: PipeSpeedsTests

public static class PipeSpeeds
{
    // How many m³ one pipe carries per minute on this pipe level.
    // TODO (Jiya): give back the pipe speed of each pipe level from Spec.md. A level that is not in the enum throws.
    public static double For(PipeLevel level) => level switch
    {
        PipeLevel.Mk1 => 300.0,
        PipeLevel.Mk2 => 600.0,
        _ => throw new ArgumentOutOfRangeException(nameof(level))
    };


    // The pipe level that goes with the belt level of the page (there is no pipe dropdown).
    // TODO (Jiya): belt Mk1 → pipe Mk1, belt Mk2 to Mk6 → pipe Mk2 (Spec.md). A level that is not in the enum throws.
    public static PipeLevel LevelFor(BeltLevel level) => level switch
    {
        BeltLevel.Mk1 => PipeLevel.Mk1,
        BeltLevel.Mk2 or BeltLevel.Mk3 or BeltLevel.Mk4 or BeltLevel.Mk5 or BeltLevel.Mk6 => PipeLevel.Mk2,
        _ => throw new ArgumentOutOfRangeException(nameof(level))
    };
}
