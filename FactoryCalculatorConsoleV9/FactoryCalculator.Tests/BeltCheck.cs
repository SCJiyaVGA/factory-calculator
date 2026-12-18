// Written by Claude for the tests (week 7, #33: belt and pipe levels).
// Why this file: many belt tests check the same Spec.md rules, with no hand numbers:
//   - no port of ONE machine is over its line speed (Machine cap)
//   - no step output and no by-product of a WHOLE step is over its line speed (the merger of the step)
// The checks use Jiya's LineSpeeds.For and NodeQualities.MultiplierOrOne.
// Tiny is a small number for the "is it equal?" checks, because a double can be 59.99999999 instead of 60.
using FactoryCalculator.Core.Calculation;
using FactoryCalculator.Core.Enums;
using FactoryCalculator.Core.Models;

namespace FactoryCalculator.Tests;

public static class BeltCheck
{
    public const double Tiny = 0.000001;

    // The recipe the Calculator uses for this item: the first one in the file with the item in its outputs.
    public static Recipe RecipeFor(Item item) => TestRecipes.Load().First(recipe => recipe.Outputs.Any(output => output.Item == item));

    // Every port of ONE machine of this step (each input and each output), per minute, after the quality and the Speed factor.
    public static List<(Item Item, double PerMinute)> PortsOfOneMachine(Step step)
    {
        var recipe = RecipeFor(step.Item);
        var multiplier = NodeQualities.MultiplierOrOne(step.Quality);
        var ports = new List<(Item Item, double PerMinute)>();
        foreach (var input in recipe.Inputs)
        {
            ports.Add((input.Item, input.PerMinute * multiplier * step.SpeedFactor));
        }
        foreach (var output in recipe.Outputs)
        {
            ports.Add((output.Item, output.PerMinute * multiplier * step.SpeedFactor));
        }
        return ports;
    }

    // The output of one machine of this step after the quality and the Speed factor (Spec.md: Machine Output).
    public static double CappedMachineOutput(Step step)
    {
        var recipe = RecipeFor(step.Item);
        return recipe.PerMinuteOf(step.Item) * NodeQualities.MultiplierOrOne(step.Quality) * step.SpeedFactor;
    }

    // Every line of the whole calculation: each step output and each by-product of each step.
    public static List<(Item Item, double PerMinute)> Lines(CalculationResult result)
    {
        var lines = new List<(Item Item, double PerMinute)>();
        foreach (var step in result.Steps)
        {
            lines.Add((step.Item, step.OutputPerMinute));
            foreach (var byProduct in step.ByProducts)
            {
                lines.Add((byProduct.Item, byProduct.PerMinute));
            }
        }
        return lines;
    }

    // Fails the test when one line of the calculation is over its line speed.
    // Week 8 (belt and pipe split): levels has the belt level and the pipe level. A record writes itself as text
    // like "LineLevels { Belt = Mk1, Pipe = Mk1 }", so the message shows both.
    public static void NoLineOver(CalculationResult result, LineLevels levels)
    {
        foreach (var line in Lines(result))
        {
            Assert.True(line.PerMinute <= LineSpeeds.For(line.Item, levels) + Tiny,
                $"{line.Item.Name} is {line.PerMinute}/min, more than the line speed {LineSpeeds.For(line.Item, levels)} on {levels}");
        }
    }

    // true when at least one line of the calculation is over its line speed.
    public static bool SomeLineOver(CalculationResult result, LineLevels levels) =>
        Lines(result).Any(line => line.PerMinute > LineSpeeds.For(line.Item, levels) + Tiny);
}
