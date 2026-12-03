namespace FactoryCalculator.Core.Calculation;

using FactoryCalculator.Core.Enums;
using FactoryCalculator.Core.Models;

// Spec.md: a solid goes on belts, a fluid goes in pipes. Line speed is the speed of the belt or the pipe of that item.
// It is the only place that needs both BeltSpeeds and PipeSpeeds.
// Tests: LineSpeedsTests

public static class LineSpeeds
{
    // The speed of the line this item goes on, on the belt level of the page.
    public static double For(Item item, BeltLevel level) => item.IsFluid ? PipeSpeeds.For(PipeSpeeds.LevelFor(level)) : BeltSpeeds.For(level);
}
