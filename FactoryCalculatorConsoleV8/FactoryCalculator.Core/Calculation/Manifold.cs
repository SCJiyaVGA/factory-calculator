namespace FactoryCalculator.Core.Calculation;

using FactoryCalculator.Core.Enums;
using FactoryCalculator.Core.Models;

// Week 8 (#38, stubs by Claude): the manifold rules from Spec.md (Parallel flows, Manifold).
// The Miners of one ore stand on a main belt at the start, and splitters feed every flow that needs that ore.
// It is a class with a constructor (not static), because the Miner Output needs the Miner recipe from recipes.json,
// like Calculator. Calculator does not change: Manifold works with the flows Calculate already made.
// Tests: ManifoldTests

public class Manifold
{
    private readonly List<Recipe> recipes;

    // TODO (Jiya): keep the recipes, like the constructor of Calculator: a field "private readonly List<Recipe> recipes;"
    // above the constructor, and "this.recipes = recipes;" in it. Tests: all ManifoldTests
    public Manifold(List<Recipe> recipes)
    {
        this.recipes = recipes;
    }

    // TODO (Jiya): the Miners of one main belt (Spec.md, Manifold: "Miners of one main belt").
    // Go through picks in order and add up their Miner Output until it is at least load; picks that are not
    // needed are not used. When the picks are not enough, add Normal Miners. One BeltMiner per Miner, the Use of
    // every Miner is 1.0 except the last one. Tests: ManifoldTests (Miners_...)
    public List<BeltMiner> Miners(Item ore, double load, LineLevels levels, List<NodeQuality> picks)
    {
        var minerRecipe = recipes.First(recipe => recipe.Outputs.Any(output => output.Item == ore));
        var miners = new List<BeltMiner>();
        var made = 0.0;
        var number = 1;
        while (made < load)
        {
            var quality = number <= picks.Count ? picks[number - 1] : NodeQuality.Normal;
            var multiplier = NodeQualities.Multiplier(quality);
            var minerOutput = minerRecipe.PerMinuteOf(ore) * multiplier * Calculator.SpeedFactor(minerRecipe, multiplier, levels);
            var use = Math.Min(1.0, (load - made) / minerOutput);
            miners.Add(new BeltMiner(quality, new MachineTile(number, use, [], minerOutput * use)));
            made += minerOutput;
            number++;
        }
        return miners;
    }

    // TODO (Jiya): all main belts of all flows (Spec.md, Manifold). An input is a step with Machine.Miner.
    // Go through the flows in order (flow 0 first), and in each flow through the steps in order.
    // A new main belt of that ore starts when the input does not fit (load + input is more than the line speed).
    // minerPicks has the picks of one main belt under its key (ore, number), for example
    //   minerPicks[(ironOre, 2)] = [NodeQuality.Impure]   the first Miner of Iron Ore main belt 2 is Impure.
    // A main belt with no key in minerPicks has no picks (Miners adds Normal ones). Tests: ManifoldTests (Build_...)
    public List<MainBelt> Build(List<CalculationResult> flows, LineLevels levels, Dictionary<(Item Ore, int Number), List<NodeQuality>> minerPicks)
    {
        var belts = new List<MainBelt>();
        var inputsPerOre = new Dictionary<Item, List<BeltFeed>>();

        for (var f = 0; f < flows.Count; f++)
        {
            for (var i = 0; i < flows[f].Steps.Count; i++)
            {
                var step = flows[f].Steps[i];
                if (step.Machine == Machine.Miner)
                {
                    inputsPerOre.TryAdd(step.Item, new List<BeltFeed>());
                    inputsPerOre[step.Item].Add(new BeltFeed(f, i, step.OutputPerMinute));
                }
            }
        }
        foreach (var pair in inputsPerOre)
        {
            var load = 0.0;
            var number = 1;
            var feeds = new List<BeltFeed>();
            var lineSpeed = LineSpeeds.For(pair.Key, levels);
            foreach (var input in pair.Value)
            {
                if (load + input.PerMinute > lineSpeed)
                {
                    belts.Add(NewBelt(pair.Key, number, load, feeds, levels, minerPicks));
                    number++;
                    load = 0.0;
                    feeds = new List<BeltFeed>();
                }
                feeds.Add(input);
                load += input.PerMinute;
            }
            belts.Add(NewBelt(pair.Key, number, load, feeds, levels, minerPicks));
        }
        return belts;
    }


    private MainBelt NewBelt(Item ore, int number, double load, List<BeltFeed> feeds, LineLevels levels, Dictionary<(Item Ore, int Number), List<NodeQuality>> minerPicks)
    {
        var picks = minerPicks.TryGetValue((ore, number), out var p) ? p : new List<NodeQuality>();
        var miners = Miners(ore, load, levels, picks);
        return new MainBelt(ore, number, load, miners, feeds);
    }

    // TODO (Jiya): the main belt that has a feed for step stepNumber of flow flow, or null when no main belt feeds it
    // (for example a Smelter step, or a fluid). Tests: ManifoldTests (BeltFor_...)
    public static MainBelt? BeltFor(List<MainBelt> belts, int flow, int stepNumber)
    {
        foreach (var belt in belts)
        {
            foreach (var feed in belt.Feeds)
            {
                if (feed.Flow == flow && feed.StepNumber == stepNumber)
                {
                    return belt;
                }
            }
        }
        return null;
    }
}
