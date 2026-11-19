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
       var machineCards = new List<MachineTile>();
       var exactCount = ExactMachineCount(step, recipe);
       double use;
       double inputPerMachine = 0;
       if (recipe.Inputs.Count != 0)
        {
            inputPerMachine = recipe.Inputs[0].PerMinute;
        }
       for (int i = 1; i <= step.MachineCount; i++)
        {
          if (i == step.MachineCount)
          {
            use = exactCount - (step.MachineCount - 1);
          }
          else
          {
            use = 1.0;
          }
        double inputPerMinute = inputPerMachine * use;
        double outputPerMinute = recipe.OutputPerMinute * use;
        // STUB (week 5, Claude): MachineTile has a list of inputs now, so an empty list goes in for the moment.
        // Jiya: fill the list with one RecipeInput per recipe input. Your old line is below as a comment.
        // machineCards.Add(new MachineTile(i, use, inputPerMinute, outputPerMinute));
        machineCards.Add(new MachineTile(i, use, [], outputPerMinute));
        }
       
       return machineCards;
    }
}
