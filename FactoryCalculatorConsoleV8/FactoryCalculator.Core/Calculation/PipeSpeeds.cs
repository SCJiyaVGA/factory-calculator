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
}
