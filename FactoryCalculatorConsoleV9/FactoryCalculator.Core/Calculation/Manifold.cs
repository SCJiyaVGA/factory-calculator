namespace FactoryCalculator.Core.Calculation;

using FactoryCalculator.Core.Enums;
using FactoryCalculator.Core.Models;

// Week 8 (#38), week 9 (#44): the manifold rules from Spec.md (Manifold for every item).
// Every item on the way has its own main belts (main pipes for a fluid): makers put the item on a main line, users
// take it off with splitters. It is a class with a constructor (not static), because it needs the recipes from
// recipes.json, like Calculator.
// Week 9 (#44, step 7b-3, Jiya's OK): the old methods of the flows (Miners, Build, BeltFor, NewBelt) are gone.
// Tests: ManifoldTests

public class Manifold
{
    public const int MaximumMachines = 10000;
    public const int MaximumLines = 2000;
    private readonly List<Recipe> recipes;

    // One budget per request, shared by every item and line. Failed requests keep no state.
    private sealed class PlanBudget
    {
        private int machines;
        private int lines;

        public void AddMachine()
        {
            if (++machines > MaximumMachines) throw new PlanTooLargeException();
        }

        public void AddLine()
        {
            if (++lines > MaximumLines) throw new PlanTooLargeException();
        }
    }

    // The recipes are needed for the makers (recipes.json has the rate of every machine).
    public Manifold(List<Recipe> recipes)
    {
        this.recipes = recipes;
    }

    // ===== Week 9 (#44): the manifold for every item (Spec.md, Manifold for every item) =====
    // Tests: ManifoldTests (the "#44" part)

    // The makers of one main line of item, for a load of load per minute (Spec.md: The makers of one main belt).
    // For every machine: the recipe is the first one in recipes.json with item in its outputs.
    //   - Only a Miner, an Oil Extractor or a Resource Well Extractor has a quality (NodeQualities.HasQuality): it uses
    //     picks in order, then Normal. Every other machine has Quality null and multiplier 1 (picks are not used).
    //   - Machine Output = recipe output * multiplier * Calculator.SpeedFactor(recipe, multiplier, levels).
    //   - Add makers until their Machine Output together is at least load. Only the last one has Use less than 1.
    //   - The machine numbers start at firstNumber (Smelter 3 can be the first maker of Iron Ingot main belt 2).
    //   - Tile.Inputs: every recipe input * Speed factor * Use (like MachineBreakdown.ForStep). Tile.OutputPerMinute: Machine Output * Use.
    // Written by Jiya (step 6a). Tests: ManifoldTests (Makers_...)
    // Week 9 (#45, parameter added by Claude): newQuality is the quality of a maker with a node that has no pick
    // (Spec.md: the last top pick). It is optional: a call without it means Normal, like before.
    // Tests: ManifoldTests (NewQuality_...)
    public List<LineMaker> Makers(Item item, double load, LineLevels levels, List<NodeQuality> picks, int firstNumber, NodeQuality newQuality = NodeQuality.Normal)
        => Makers(item, load, levels, picks, firstNumber, new PlanBudget(), newQuality);

    private List<LineMaker> Makers(Item item, double load, LineLevels levels, List<NodeQuality> picks, int firstNumber, PlanBudget budget, NodeQuality newQuality)
    {
        if (!double.IsFinite(load) || load < 0) throw new ArgumentOutOfRangeException(nameof(load));
        var makers = new List<LineMaker>();
        var made = 0.0;
        var roundingError = 0.0;
        // Scale the rounding allowance to the load, so tiny positive requests still get a maker.
        var tolerance = load * 1e-12;
        var number = 0;
        NodeQuality? quality;
        var recipe = recipes.First(recipe => recipe.Outputs.Any(output => output.Item == item));

        while (made < load && load - made > tolerance)
        {
            budget.AddMachine();
            if (NodeQualities.HasQuality(recipe.Machine))
            {
                quality = number < picks.Count ? picks[number] : newQuality;
            }
            else
            {
                quality = null;
            }
            var multiplier = NodeQualities.MultiplierOrOne(quality);
            var factor = Calculator.SpeedFactor(recipe, multiplier, levels);
            var minerOutput = recipe.PerMinuteOf(item) * multiplier * factor;
            if (!double.IsFinite(minerOutput) || minerOutput <= 0)
                throw new InvalidOperationException("A machine must have a finite, positive output rate.");
            var use = Math.Min(1.0, (load - made) / minerOutput);
            var recipeInput = new List<RecipeInput>();
            foreach (var input in recipe.Inputs)
            {
                recipeInput.Add(new RecipeInput(input.Item, input.PerMinute * factor * use));
            }
            makers.Add(new LineMaker(recipe.Machine, quality, new MachineTile(firstNumber + number, use, recipeInput, minerOutput * use)));
            // Carry lost precision into the next addition instead of accumulating it over many makers.
            var correctedOutput = minerOutput - roundingError;
            var nextMade = made + correctedOutput;
            roundingError = (nextMade - made) - correctedOutput;
            made = nextMade;
            number++;
        }
        return makers;
    }

    // All items on the way, from item (the one you asked for) down to the ores (Spec.md: The order of the items).
    // An item comes only after every item that uses it. Example Rotor: Rotor, Screw, Iron Rod, Iron Ingot, Iron Ore.
    // How: the place of an item = the LONGEST way from item down to it (Rotor 0, Screw 1, Iron Rod 2 because of
    // Rotor → Screw → Iron Rod, not 1). Sort by place; items with the same place keep the order in which you find
    // them first (the order of the recipe inputs, like the steps of Calculate).
    // Written by Jiya with the helper WalkPlaces (step 6b). Tests: ManifoldTests (ItemOrder_...)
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
    // Written by Jiya with the helper NewLines (step 6b). Tests: ManifoldTests (Lines_...)
    // Week 9 (#45, parameter added by Claude): newQuality, see Makers.
    // Tests: ManifoldTests (NewQuality_...)
    public List<MainLine> Lines(Item item, List<LineUser> users, LineLevels levels, Dictionary<(Item Item, int Number), List<NodeQuality>> picks, NodeQuality newQuality = NodeQuality.Normal)
        => Lines(item, users, levels, picks, new PlanBudget(), newQuality);

    private List<MainLine> Lines(Item item, List<LineUser> users, LineLevels levels, Dictionary<(Item Item, int Number), List<NodeQuality>> picks, PlanBudget budget, NodeQuality newQuality)
    {
        var result = new List<MainLine>();
        var load = 0.0;
        var number = 1;
        var nextNumber = 1;
        var feeds = new List<LineUser>();
        var lineSpeed = LineSpeeds.For(item, levels);
        MainLine line;
        foreach (var user in users)
        {
            if (load + user.PerMinute > lineSpeed)
            {
                line = NewLines(item, number, load, feeds, levels, picks, nextNumber, budget, newQuality);
                result.Add(line);
                nextNumber = nextNumber + line.Makers.Count;
                number++;
                load = 0.0;
                feeds = new List<LineUser>();
            }
            feeds.Add(user);
            load = load + user.PerMinute;
        }
        line = NewLines(item, number, load, feeds, levels, picks, nextNumber, budget, newQuality);
        result.Add(line);
        return result;
    }

    private MainLine NewLines(Item item, int number, double load, List<LineUser> feeds, LineLevels levels, Dictionary<(Item item, int Number), List<NodeQuality>> pick, int nextNumber, PlanBudget budget, NodeQuality newQuality)
    {
        budget.AddLine();
        var picks = pick.TryGetValue((item, number), out var p) ? p : new List<NodeQuality>();
        var makers = Makers(item, load, levels, picks, nextNumber, budget, newQuality);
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
    // Written by Jiya with the helper AddUsers (step 6b). Tests: ManifoldTests (Plan_...)
    // Week 9 (#45, parameter added by Claude): newQuality, see Makers. The page gives its last top pick here.
    // Tests: ManifoldTests (NewQuality_...), HomeTests (TopNode_...)
    public ManifoldPlan Plan(Item item, double wanted, LineLevels levels, Dictionary<(Item Item, int Number), List<NodeQuality>> picks, NodeQuality newQuality = NodeQuality.Normal)
    {
        if (!double.IsFinite(wanted) || wanted <= 0) throw new ArgumentOutOfRangeException(nameof(wanted));
        var budget = new PlanBudget();
        var output = NewLines(item, 1, wanted, [], levels, picks, 1, budget, newQuality);
        var users = new Dictionary<Item, List<LineUser>>();
        var mainLines = new List<MainLine>();
        AddUsers(item, output.Makers, users);
        foreach (var next in ItemOrder(item).Skip(1))
        {
            var itemLines = Lines(next, users[next], levels, picks, budget, newQuality);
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
                if (!users.TryGetValue(input.Item, out var itemUsers))
                {
                    itemUsers = [];
                    users.Add(input.Item, itemUsers);
                }
                itemUsers.Add(new LineUser(item, maker.Tile.Number, input.PerMinute));
            }
        }
    }

    // The totals for the page (Spec.md: The totals). One Step for the output and one for every main line:
    // new Step(line.Item, the Machine of its makers, the number of its makers, [], line.PerMinute), so MachineTotals.ByType
    // counts every maker once. RawMaterials and ByProducts are the ones of whole (one Calculate of the whole wanted amount).
    // Written by Jiya (step 6c). Tests: ManifoldTests (Totals_...)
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
