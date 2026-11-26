namespace FactoryCalculator.Core.Calculation;

using FactoryCalculator.Core.Enums;
using FactoryCalculator.Core.Models;

// Tests: MachineBreakdownTests
public static class MachineBreakdown
{
  // The machine count before rounding up, like 1.5.
  // TODO (Jiya): #27, a Miner, Oil Extractor or Resource Well Extractor makes more on a better node (step.Quality).
  //   Use the same machine rate as Calculate in ExactMachineCount and in the tile OutputPerMinute in ForStep.
  //   Tests: MachineBreakdownTests (Quality_...)
  public static double ExactMachineCount(Step step, Recipe recipe)
  {
    var exactCount = step.OutputPerMinute / recipe.PerMinuteOf(step.Item);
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
      double outputPerMinute = recipe.PerMinuteOf(step.Item) * use;
      machineCards.Add(new MachineTile(i, use, tileInputs, outputPerMinute));
    }

    return machineCards;
  }
}
