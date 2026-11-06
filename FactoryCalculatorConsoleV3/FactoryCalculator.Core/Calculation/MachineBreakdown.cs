namespace FactoryCalculator.Core.Calculation;
using FactoryCalculator.Core.Models;

// STUB: written by Claude so the tests compile. Jiya: replace the throws with your code.
// Tests: MachineBreakdownTests
public static class MachineBreakdown
{
    // The machine count before rounding up, like 1.5.
    public static double ExactMachineCount(Step step, Recipe recipe)
    {
        var exactCount = step.OutputPerMinute / recipe.OutputPerMinute;
        return exactCount;
    }

    // One tile per machine: full ones first, then one partial tile if the count is not whole.
    public static List<MachineTile> ForStep(Step step, Recipe recipe)
    {
        throw new NotImplementedException();
    }
}
