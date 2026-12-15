namespace FactoryCalculator.Core.Calculation;

using FactoryCalculator.Core.Enums;
using FactoryCalculator.Core.Models;

// Week 8 (#38): the manifold rules from Spec.md (Parallel flows, Manifold).
// The Miners of one ore stand on a main belt at the start, and splitters feed every flow that needs that ore.
// It is a class with a constructor (not static), because the Miner Output needs the Miner recipe from recipes.json,
// like Calculator. Calculator does not change: Manifold works with the flows Calculate already made.
// Tests: ManifoldTests

public class Manifold
{
    private readonly List<Recipe> recipes;

    // The recipes are needed for the Miner Output (recipes.json has the Impure rate of the Miner).
    public Manifold(List<Recipe> recipes)
    {
        this.recipes = recipes;
    }

    // The Miners of one main belt (Spec.md, Manifold: "Miners of one main belt"): the picks in order until their
    // Miner Output is at least load, then Normal Miners. Only the last Miner can be used less than 1.0.
    // Tests: ManifoldTests (Miners_...)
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

    // All main belts of all flows (Spec.md, Manifold). An input is a step with Machine.Miner, in flow order and step order.
    // A new main belt of that ore starts when the next input does not fit (load + input is more than the line speed).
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

    // The main belt that has a feed for step stepNumber of flow flow, or null when no main belt feeds it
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

    // ===== Week 9 (#44): the manifold for every item (Spec.md, Manifold for every item) =====
    // These methods are NEW and stand next to the old ones above (Miners, Build, BeltFor). The page still uses the old ones.
    // In step 7 the page switches to Plan, and the old ones go. Tests: ManifoldTests (the "#44" part at the end)

    // The makers of one main line of item, for a load of load per minute (Spec.md: The makers of one main belt).
    // Like Miners, but for every machine: the recipe is the first one in recipes.json with item in its outputs.
    //   - Only a Miner, an Oil Extractor or a Resource Well Extractor has a quality (NodeQualities.HasQuality): it uses
    //     picks in order, then Normal. Every other machine has Quality null and multiplier 1 (picks are not used).
    //   - Machine Output = recipe output * multiplier * Calculator.SpeedFactor(recipe, multiplier, levels).
    //   - Add makers until their Machine Output together is at least load. Only the last one has Use less than 1.
    //   - The machine numbers start at firstNumber (Smelter 3 can be the first maker of Iron Ingot main belt 2).
    //   - Tile.Inputs: every recipe input * Speed factor * Use (like MachineBreakdown.ForStep). Tile.OutputPerMinute: Machine Output * Use.
    // TODO (Jiya): write Makers (step 6a). Tests: ManifoldTests (Makers_...)
    public List<LineMaker> Makers(Item item, double load, LineLevels levels, List<NodeQuality> picks, int firstNumber)
    {
        var makers = new List<LineMaker>();
        var made = 0.0;
        var number = 0;
        NodeQuality? quality;
        var recipe = recipes.First(recipe => recipe.Outputs.Any(output => output.Item == item));

        while (made < load)
        {
            if (NodeQualities.HasQuality(recipe.Machine))
            {
                quality = number < picks.Count ? picks[number] : NodeQuality.Normal;
            }
            else
            {
                quality = null;
            }
            var multiplier = NodeQualities.MultiplierOrOne(quality);
            var factor = Calculator.SpeedFactor(recipe, multiplier, levels);
            var minerOutput = recipe.PerMinuteOf(item) * multiplier * factor;
            var use = Math.Min(1.0, (load - made) / minerOutput);
            var recipeInput = new List<RecipeInput>();
            foreach (var input in recipe.Inputs)
            {
                recipeInput.Add(new RecipeInput(input.Item, input.PerMinute * factor * use));
            }
            makers.Add(new LineMaker(recipe.Machine, quality, new MachineTile(firstNumber + number, use, recipeInput, minerOutput * use)));
            made += minerOutput;
            number++;
        }
        return makers;
    }

    // All items on the way, from item (the one you asked for) down to the ores (Spec.md: The order of the items).
    // An item comes only after every item that uses it. Example Rotor: Rotor, Screw, Iron Rod, Iron Ingot, Iron Ore.
    // Hint: the place of an item = the LONGEST way from item down to it (Rotor 0, Screw 1, Iron Rod 2 because of
    // Rotor → Screw → Iron Rod, not 1). Sort by place; items with the same place keep the order in which you find
    // them first (the order of the recipe inputs, like the steps of Calculate).
    // TODO (Jiya): write ItemOrder (step 6b). Tests: ManifoldTests (ItemOrder_...)
    public List<Item> ItemOrder(Item item)
    {
        var places = new Dictionary<Item, int>();
        var itemList = new List<Item>();
        WalkPlaces(item, 0, places, itemList);
        return itemList.OrderBy(item => places[item]).ToList();
    }

    private void WalkPlaces(Item item, int place, Dictionary<Item, int> places, List<Item> items)
    {
        if (!items.Contains(item))
        {
            items.Add(item);
        }
        if (places.TryGetValue(item, out var oldPlace) && oldPlace >= place)
        {
            return;
        }
        places[item] = place;
        var recipe = recipes.First(recipe => recipe.Outputs.Any(output => output.Item == item));
        foreach (var input in recipe.Inputs)
        {
            WalkPlaces(input.Item, place + 1, places, items);
        }
    }

    // The main lines of one item for its users (Spec.md: Which user goes on which main belt, The makers of one main belt).
    //   - The users go on line 1 in order. When the next user does not fit (load + its input is more than
    //     LineSpeeds.For(item, levels)), a new line starts (number 2, 3, ...). Every user stays whole on one line.
    //   - Every line gets its own makers: Makers(item, line load, levels, its picks, firstNumber). The machine numbers
    //     count on over the lines: the first maker of line 2 has the number after the last maker of line 1.
    //   - The picks of line n are picks[(item, n)]; a line with no key has no picks (Makers then uses Normal).
    //   - ByProducts of a line: for every by-product of the recipe, line load * (by-product output / item output).
    // TODO (Jiya): write Lines (step 6b). Tests: ManifoldTests (Lines_...)
    public List<MainLine> Lines(Item item, List<LineUser> users, LineLevels levels, Dictionary<(Item Item, int Number), List<NodeQuality>> picks)
    {
        var result = new List<MainLine>();
        var load = 0.0;
        var number = 1;
        var nextNumber = 1;
        var feeds = new List<LineUser>();
        var lineSpeed = LineSpeeds.For(item, levels);
        var line = NewLines(item, number, load, feeds, levels, picks, nextNumber);
        foreach (var user in users)
        {
            if (load + user.PerMinute > lineSpeed)
            {
                line = NewLines(item, number, load, feeds, levels, picks, nextNumber);
                result.Add(line);
                nextNumber = nextNumber + line.Makers.Count;
                number++;
                load = 0.0;
                feeds = new List<LineUser>();
            }
            feeds.Add(user);
            load = load + user.PerMinute;
        }
        line = NewLines(item, number, load, feeds, levels, picks, nextNumber);
        result.Add(line);
        return result;
    }

    private MainLine NewLines(Item item, int number, double load, List<LineUser> feeds, LineLevels levels, Dictionary<(Item item, int Number), List<NodeQuality>> pick, int nextNumber)
    {
        var picks = pick.TryGetValue((item, number), out var p) ? p : new List<NodeQuality>();
        var makers = Makers(item, load, levels, picks, nextNumber);
        var recipe = recipes.First(recipe => recipe.Outputs.Any(output => output.Item == item));
        var outputs = new List<RecipeOutput>();
        foreach (var output in recipe.Outputs)
        {
            if (output.Item != item)
            {
                double byproduct = load * output.PerMinute / recipe.PerMinuteOf(item);
                outputs.Add(new RecipeOutput(output.Item, byproduct));
            }
        }
        return new MainLine(item, number, load, makers, feeds) { ByProducts = outputs };
    }

    // The whole plan for wanted per minute of item (Spec.md: Manifold for every item, The output).
    //   1. The output: Makers(item, wanted, levels, picks of (item, 1), 1) on ONE MainLine(item, 1, wanted, makers, [])
    //      with its ByProducts. It has no users and can be over the line speed.
    //   2. Every input on the machine card of a maker is a user of that input item: new LineUser(item it makes, Tile.Number, input).
    //   3. Then every other item of ItemOrder(item), in that order: Lines(that item, its users, levels, picks).
    //      The makers of these lines are the users of the next items (step 2 again).
    //   4. Totals(output, all main lines, the whole Calculate of item and wanted with levels).
    // TODO (Jiya): write Plan (step 6b). Tests: ManifoldTests (Plan_...)
    public ManifoldPlan Plan(Item item, double wanted, LineLevels levels, Dictionary<(Item Item, int Number), List<NodeQuality>> picks)
    {
        var output = NewLines(item, 1, wanted, [], levels, picks, 1);
        var users = new Dictionary<Item, List<LineUser>>();
        var mainLines = new List<MainLine>();
        AddUsers(item, output.Makers, users);
        foreach (var next in ItemOrder(item).Skip(1))
        {
            var itemLines = Lines(next, users[next], levels, picks);
            mainLines.AddRange(itemLines);
            foreach (var newLine in itemLines)
            {
                AddUsers(next, newLine.Makers, users);
            }
        }
        var whole = new Calculator(recipes).Calculate(item, wanted, null, levels);
        var totals = Totals(output, mainLines, whole);
        return new ManifoldPlan(item, wanted, output, mainLines, totals);
    }

    private void AddUsers(Item item, List<LineMaker> makers, Dictionary<Item, List<LineUser>> users)
    {
        foreach (var maker in makers)
        {
            foreach (var input in maker.Tile.Inputs)
            {
                users.TryAdd(input.Item, new List<LineUser>());
                users[input.Item].Add(new LineUser(item, maker.Tile.Number, input.PerMinute));
            }
        }
    }

    // The totals for the page (Spec.md: The totals). One Step for the output and one for every main line:
    // new Step(line.Item, the Machine of its makers, the number of its makers, [], line.PerMinute), so MachineTotals.ByType
    // counts every maker once. RawMaterials and ByProducts are the ones of whole (one Calculate of the whole wanted amount).
    // TODO (Jiya): write Totals (step 6c). Tests: ManifoldTests (Totals_...)
    public static CalculationResult Totals(MainLine output, List<MainLine> lines, CalculationResult whole)
    {
        var steps = new List<Step>();
        steps.Add(new Step(output.Item, output.Makers[0].Machine, output.Makers.Count, [], output.PerMinute));
        foreach (var line in lines)
        {
            steps.Add(new Step(line.Item, line.Makers[0].Machine, line.Makers.Count, [], line.PerMinute));
        }
        return new CalculationResult(steps, whole.RawMaterials) { ByProducts = whole.ByProducts };
    }
}
