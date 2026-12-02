namespace FactoryCalculator.Core.Calculation;

using FactoryCalculator.Core.Enums;
using FactoryCalculator.Core.Models;

// Week 7 (#33, split by Claude on Jiya's ask): Claude made this file with only the stub and the TODO. Jiya writes the code.
// Spec.md: a solid goes on belts, a fluid goes in pipes. Line speed is the speed of the belt or the pipe of that item.
// It is the only place that needs both BeltSpeeds and PipeSpeeds.
// Tests: LineSpeedsTests

public static class LineSpeeds
{
    // The speed of the line this item goes on, on the belt level of the page.
    // TODO (Jiya): the pipe speed for a fluid (with the pipe level of this belt level), the belt speed for a solid.
    public static double For(Item item, BeltLevel level) => item.IsFluid ? PipeSpeeds.For(PipeSpeeds.LevelFor(level)) : BeltSpeeds.For(level);
}
