namespace FactoryCalculator.Core.Calculation;

using FactoryCalculator.Core.Models;

// Spec.md: a solid goes on belts, a fluid goes in pipes. Line speed is the speed of the belt or the pipe of that item.
// It is the only place that needs both BeltSpeeds and PipeSpeeds.
// Tests: LineSpeedsTests

public static class LineSpeeds
{
    // The speed of the line this item goes on, on the belt level of the page.
    public static double For(Item item, LineLevels levels) => item.IsFluid ? PipeSpeeds.For(levels.Pipe) : BeltSpeeds.For(levels.Belt);

    public static double SpeedFactor(Recipe recipe, double multiplier, LineLevels? levels)
    {
        if (levels is null)
        {
            return 1.0;
        }
        var factor = 1.0;
        foreach (var input in recipe.Inputs)
        {
            var portAmount = input.PerMinute * multiplier;
            var lineSpeed = LineSpeeds.For(input.Item, levels);
            factor = Math.Min(factor, lineSpeed / portAmount);
        }
        foreach (var output in recipe.Outputs)
        {
            var portAmount = output.PerMinute * multiplier;
            var lineSpeed = LineSpeeds.For(output.Item, levels);
            factor = Math.Min(factor, lineSpeed / portAmount);
        }
        return factor;
    }
}
