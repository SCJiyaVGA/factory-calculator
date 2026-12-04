namespace FactoryCalculator.Core.Calculation;

using FactoryCalculator.Core.Models;

// Spec.md: a solid goes on belts, a fluid goes in pipes. Line speed is the speed of the belt or the pipe of that item.
// It is the only place that needs both BeltSpeeds and PipeSpeeds.
// Tests: LineSpeedsTests

public static class LineSpeeds
{
    // The speed of the line this item goes on, on the belt level of the page.
    // TODO (Jiya) 4a: take "LineLevels levels"; a fluid uses PipeSpeeds.For(levels.Pipe), a solid uses BeltSpeeds.For(levels.Belt). Tests: LineSpeedsTests
    public static double For(Item item, LineLevels levels) => item.IsFluid ? PipeSpeeds.For(levels.Pipe) : BeltSpeeds.For(levels.Belt);
}
