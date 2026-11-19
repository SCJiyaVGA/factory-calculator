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
      var tileInputs = new List<RecipeInput>();
      foreach (var input in recipe.Inputs)
      {
        tileInputs.Add(new RecipeInput(input.Item, input.PerMinute * use));
      }
      double outputPerMinute = recipe.OutputPerMinute * use;
      machineCards.Add(new MachineTile(i, use, tileInputs, outputPerMinute));
    }

    return machineCards;
  }
}
