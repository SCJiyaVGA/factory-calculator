namespace FactoryCalculator.Core.Calculation;

using FactoryCalculator.Core.Models;

// Tests: MachineBreakdownTests
public static class MachineBreakdown
{
  // The machine count before rounding up, like 1.5.
  //   Tests: MachineBreakdownTests (Quality_...)
  // TODO (Jiya): week 7 (#33): one machine makes less when step.SpeedFactor is under 1 (Machine cap in Spec.md).
  //   Use it here and in ForStep, so the cards show the slower machine. Tests: MachineBreakdownTests (Cap_...)
  public static double ExactMachineCount(Step step, Recipe recipe)
  {
    var multiplier = NodeQualities.MultiplierOrOne(step.Quality);
    var exactCount = step.OutputPerMinute / (recipe.PerMinuteOf(step.Item) * multiplier * step.SpeedFactor);
    return exactCount;
  }

  // One tile per machine: full ones first, then one partial tile if the count is not whole.
  public static List<MachineTile> ForStep(Step step, Recipe recipe)
  {
    var machineCards = new List<MachineTile>();
    var multiplier = NodeQualities.MultiplierOrOne(step.Quality);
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
        tileInputs.Add(new RecipeInput(input.Item, input.PerMinute * step.SpeedFactor * use));
      }
      double outputPerMinute = recipe.PerMinuteOf(step.Item) * multiplier * step.SpeedFactor * use;
      machineCards.Add(new MachineTile(i, use, tileInputs, outputPerMinute));
    }

    return machineCards;
  }
}
