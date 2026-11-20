namespace FactoryCalculator.Core.Calculation;

using FactoryCalculator.Core.Enums;
using FactoryCalculator.Core.Models;

// STUB: written by Claude so the tests compile. Jiya: replace the throw with your code.
// Tests: MachineTotalsTests
public static class MachineTotals
{
    // Adds up the rounded MachineCount of every step, per machine type. Unused machines are not in it.
    public static Dictionary<Machine, int> ByType(CalculationResult result)
    {
        var totals = new Dictionary<Machine, int>();
        foreach (var step in result.Steps)
        {
            if (totals.ContainsKey(step.Machine))
            {
                totals[step.Machine] += step.MachineCount;
            }
            else
            {
                totals[step.Machine] = step.MachineCount;
            }
        }
        return totals;
    }
}
