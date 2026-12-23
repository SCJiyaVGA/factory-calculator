// These tests were written by Claude as the "teammate", before the code exists (week 8, #38, and week 9, #44).
// Jiya writes Manifold (Core, namespace FactoryCalculator.Core.Calculation) to make them pass.
// Week 9 (#44, step 7b-3, Jiya's OK): the tests of the old flow methods (Miners, Build, BeltFor) are gone with them.
using FactoryCalculator.Core.Calculation;
using FactoryCalculator.Core.Enums;
using FactoryCalculator.Core.Models;

namespace FactoryCalculator.Tests;

public class ManifoldTests
{
    private static readonly List<Recipe> RealRecipes = TestRecipes.Load();
    private static readonly Calculator RealCalculator = new(RealRecipes);

    // ===== Week 9 (#44): the manifold for every item =====
    // These tests were written by Claude as the "teammate", before the code exists (week 9, #44, step 5).
    // Jiya writes Manifold.Makers, ItemOrder, Lines, Plan and Totals (Core) to make them pass.
    // Spec.md (Manifold for every item):
    //   Makers: add makers until their Machine Output is at least the load. Only the last one has Use less than 1.
    //   Use of the last maker = (Main belt load - Machine Output of all other makers of the belt) / its Machine Output
    //   Users go on line 1 in order; when the next user does not fit (load + its input is more than the line speed), a new line starts.
    //   Every line has its own makers. The machine numbers count all makers of one item over all its lines.
    //   The output is one line with no users. The totals count every maker once.
    // Hand example 14 (Jiya's numbers) and the 100 Screw numbers of issue #44 ("Done when") are copied as they are.
    // The other numbers are worked out by Claude (like in #38). Every test shows how in its comment.
    // Recipes (recipes.json, per machine): Smelter 30 Iron Ore → 30 Iron Ingot, Constructor 15 Iron Ingot → 15 Iron Rod,
    // Constructor 10 Iron Rod → 40 Screw, Constructor 30 Iron Ingot → 20 Iron Plate, Miner 30 (Impure, Normal x2, Pure x4),
    // Assembler 20 Iron Rod + 100 Screw → 4 Rotor, Refinery 30 Crude Oil → 20 Plastic + 10 Heavy Oil Residue,
    // Oil Extractor 60 (Impure), Water Extractor 120 (no quality).

    // No picks for any line: every Miner and Extractor starts on Normal.
    private static Dictionary<(Item Item, int Number), List<NodeQuality>> NoLinePicks() => new();

    // One maker: its machine, its quality and its machine card (number, use, what it puts on the line).
    // Use and output are compared to 6 decimals, so the order of the math does not matter.
    private static void AssertMaker(Machine machine, NodeQuality? quality, int number, double use, double outputPerMinute, LineMaker actual)
    {
        Assert.Equal(machine, actual.Machine);
        Assert.Equal(quality, actual.Quality);
        Assert.Equal(number, actual.Tile.Number);
        Assert.Equal(use, actual.Tile.Use, 6);
        Assert.Equal(outputPerMinute, actual.Tile.OutputPerMinute, 6);
    }

    // One user: the item its machine makes, the machine number and what it takes off the line (to 6 decimals).
    private static void AssertUser(Item makes, int machineNumber, double perMinute, LineUser actual)
    {
        Assert.Equal(makes, actual.Makes);
        Assert.Equal(machineNumber, actual.MachineNumber);
        Assert.Equal(perMinute, actual.PerMinute, 6);
    }

    // The head of one line: its item, number and load (to 6 decimals).
    private static void AssertLine(Item item, int number, double perMinute, MainLine actual)
    {
        Assert.Equal(item, actual.Item);
        Assert.Equal(number, actual.Number);
        Assert.Equal(perMinute, actual.PerMinute, 6);
    }

    // A maker made by hand for the Totals test: only the machine and the number matter there.
    private static LineMaker HandMaker(Machine machine, int number) => new(machine, null, new MachineTile(number, 1.0, [], 0));

//This test is used to test the makers of one line of a normal machine: only the last one is partly used.
    // Smelter on Mk.1: ports 30 Iron Ore and 30 Iron Ingot, both not more than 60, so Speed factor 1, Machine Output 30.
    // Load 45: Smelter 1 = 30 is less than 45, Smelter 2: 30 + 30 = 60 is at least 45, so 2 Smelters.
    // Use: Smelter 1 = 1, Smelter 2 = (45 - 30) / 30 = 0.5. Inputs of one machine: 30 * 1 = 30 and 30 * 0.5 = 15 Iron Ore.
    // A Smelter has no node, so Quality is null.
    [Fact]
    public void Makers_Smelter_OnlyTheLastIsPartlyUsed()
    {
        // Arrange: the manifold with the real recipes
        var manifold = new Manifold(RealRecipes);

        // Act: the makers for a load of 45 Iron Ingot on Mk.1, numbers from 1
        var makers = manifold.Makers(TestItems.IronIngot, 45, TestLevels.BeltMk1PipeMk1, [], 1);

        // Assert: what must come out
        Assert.Equal(2, makers.Count);
        AssertMaker(Machine.Smelter, null, 1, 1.0, 30, makers[0]);
        AssertMaker(Machine.Smelter, null, 2, 0.5, 15, makers[1]);
        AssertSame.Inputs([new RecipeInput(TestItems.IronOre, 30)], makers[0].Tile.Inputs);
        AssertSame.Inputs([new RecipeInput(TestItems.IronOre, 15)], makers[1].Tile.Inputs);
    }
//End of Smelter Makers Test

//This test is used to test firstNumber: the numbers count on from the line before.
    // Load 30 Iron Ingot: 1 Smelter with Use 1. firstNumber 3, so it is Smelter 3 (like the first maker of belt 2 in example 14).
    [Fact]
    public void Makers_FirstNumber3_TheFirstMakerIsNumber3()
    {
        // Arrange: the manifold with the real recipes
        var manifold = new Manifold(RealRecipes);

        // Act: the makers for a load of 30 Iron Ingot on Mk.1, numbers from 3
        var makers = manifold.Makers(TestItems.IronIngot, 30, TestLevels.BeltMk1PipeMk1, [], 3);

        // Assert: what must come out
        AssertMaker(Machine.Smelter, null, 3, 1.0, 30, Assert.Single(makers));
    }
//End of First Number Test

//This test is used to test that Miners still use their picks, with the Machine cap (the rule of #38).
    // Load 90 Iron Ore on Mk.1. Miner 1 (Pure): port 30 * 4 = 120, Speed factor = min(1, 60/120) = 0.5, Machine Output 60.
    // 60 is less than 90, so Miner 2 is added on Normal: 30 * 2 = 60, 60 + 60 = 120 is at least 90.
    // Use: Miner 1 = 1, Miner 2 = (90 - 60) / 60 = 0.5. A Miner needs nothing, so its inputs are empty.
    [Fact]
    public void Makers_MinerPurePick_IsCappedThenNormalIsAdded()
    {
        // Arrange: the manifold with the real recipes
        var manifold = new Manifold(RealRecipes);

        // Act: the makers for a load of 90 Iron Ore on Mk.1, one Pure pick
        var makers = manifold.Makers(TestItems.IronOre, 90, TestLevels.BeltMk1PipeMk1, [NodeQuality.Pure], 1);

        // Assert: what must come out
        Assert.Equal(2, makers.Count);
        AssertMaker(Machine.Miner, NodeQuality.Pure, 1, 1.0, 60, makers[0]);
        AssertMaker(Machine.Miner, NodeQuality.Normal, 2, 0.5, 30, makers[1]);
        Assert.Empty(makers[0].Tile.Inputs);
        Assert.Empty(makers[1].Tile.Inputs);
    }
//End of Miner Picks Makers Test

//This test is used to test the Water Extractor: it has no quality, so the picks are not used.
    // Water on a Mk.1 pipe (300): Water Extractor 120, port 120 is not more than 300, so Machine Output 120 (multiplier 1).
    // Load 180: Extractor 1 = 120, Extractor 2: 240 is at least 180. Use: 1 and (180 - 120) / 120 = 0.5.
    // The Pure pick is not used: Quality is null for both.
    [Fact]
    public void Makers_WaterExtractor_HasNoQuality()
    {
        // Arrange: the manifold with the real recipes
        var manifold = new Manifold(RealRecipes);

        // Act: the makers for a load of 180 Water on a Mk.1 pipe, one Pure pick
        var makers = manifold.Makers(TestItems.Water, 180, TestLevels.BeltMk1PipeMk1, [NodeQuality.Pure], 1);

        // Assert: what must come out
        Assert.Equal(2, makers.Count);
        AssertMaker(Machine.WaterExtractor, null, 1, 1.0, 120, makers[0]);
        AssertMaker(Machine.WaterExtractor, null, 2, 0.5, 60, makers[1]);
    }
//End of Water Extractor Makers Test

//This test is used to test the inputs on the machine card: what ONE machine needs, with the Machine cap.
    // Assembler (Rotor) on Mk.1: Speed factor = min(1, 60/20, 60/100, 60/4) = 0.6, Machine Output = 4 * 0.6 = 2.4 (Spec example 9).
    // Load 3.6: Assembler 1 = 2.4, Assembler 2: 4.8 is at least 3.6. Use: 1 and (3.6 - 2.4) / 2.4 = 0.5.
    // Inputs: Assembler 1 = 20 * 0.6 = 12 Iron Rod and 100 * 0.6 = 60 Screw; Assembler 2 = 12 * 0.5 = 6 and 60 * 0.5 = 30.
    [Fact]
    public void Makers_RotorOnMk1_CardHasTheInputsOfOneMachine()
    {
        // Arrange: the manifold with the real recipes
        var manifold = new Manifold(RealRecipes);

        // Act: the makers for a load of 3.6 Rotor on Mk.1
        var makers = manifold.Makers(TestItems.Rotor, 3.6, TestLevels.BeltMk1PipeMk1, [], 1);

        // Assert: what must come out
        Assert.Equal(2, makers.Count);
        AssertMaker(Machine.Assembler, null, 1, 1.0, 2.4, makers[0]);
        AssertMaker(Machine.Assembler, null, 2, 0.5, 1.2, makers[1]);
        AssertSame.Inputs([new RecipeInput(TestItems.IronRod, 12), new RecipeInput(TestItems.Screw, 60)], makers[0].Tile.Inputs);
        AssertSame.Inputs([new RecipeInput(TestItems.IronRod, 6), new RecipeInput(TestItems.Screw, 30)], makers[1].Tile.Inputs);
    }
//End of Rotor Makers Test

//This test is used to test the order of the items of 100 Screw (Spec.md: The order of the items).
    // Screw uses Iron Rod, Iron Rod uses Iron Ingot, Iron Ingot uses Iron Ore: one straight chain.
    [Fact]
    public void ItemOrder_Screw_FromTheOutputDownToTheOre()
    {
        // Arrange: the manifold with the real recipes
        var manifold = new Manifold(RealRecipes);

        // Act: the order of the items of Screw
        var order = manifold.ItemOrder(TestItems.Screw);

        // Assert: what must come out
        Assert.Equal([TestItems.Screw, TestItems.IronRod, TestItems.IronIngot, TestItems.IronOre], order);
    }
//End of Screw Item Order Test

//This test is used to test an item that is used in two places (Spec.md example: Rotor).
    // Rotor uses Iron Rod AND Screw, and Screw uses Iron Rod too. Iron Rod must come after Screw,
    // so all its users (the Rotor Assemblers and the Screw Constructors) are known. Every item is in the list once.
    // Places (longest way): Rotor 0, Screw 1, Iron Rod 2, Iron Ingot 3, Iron Ore 4.
    [Fact]
    public void ItemOrder_Rotor_IronRodComesAfterScrew()
    {
        // Arrange: the manifold with the real recipes
        var manifold = new Manifold(RealRecipes);

        // Act: the order of the items of Rotor
        var order = manifold.ItemOrder(TestItems.Rotor);

        // Assert: what must come out
        Assert.Equal([TestItems.Rotor, TestItems.Screw, TestItems.IronRod, TestItems.IronIngot, TestItems.IronOre], order);
    }
//End of Rotor Item Order Test

//This test is used to test two items at the same place, and an item that two items use (Spec.md example).
    // Reinforced Iron Plate (Assembler) uses Iron Plate and Screw: both at place 1, in the order of the recipe inputs.
    // Iron Plate uses Iron Ingot (place 2), but Screw → Iron Rod → Iron Ingot is longer (place 3),
    // so Iron Ingot comes after Iron Rod. Places: RIP 0, Iron Plate 1, Screw 1, Iron Rod 2, Iron Ingot 3, Iron Ore 4.
    [Fact]
    public void ItemOrder_ReinforcedIronPlate_IronIngotComesAfterIronRod()
    {
        // Arrange: the manifold with the real recipes
        var manifold = new Manifold(RealRecipes);

        // Act: the order of the items of Reinforced Iron Plate
        var order = manifold.ItemOrder(TestItems.ReinforcedIronPlate);

        // Assert: what must come out
        Assert.Equal([TestItems.ReinforcedIronPlate, TestItems.IronPlate, TestItems.Screw, TestItems.IronRod, TestItems.IronIngot, TestItems.IronOre], order);
    }
//End of Reinforced Iron Plate Item Order Test

//This test is used to test hand example 14: the users of Iron Ingot make two main belts.
    // From Spec example 14 (Jiya's numbers): Constructor 1, 2 and 3 of Iron Plate need 30 Iron Ingot each.
    // Iron Ingot main belt 1: users Constructor 1 and 2, load 60 / 60, Smelter 1 and 2 (Use 1).
    // Iron Ingot main belt 2: user Constructor 3, load 30 / 60, Smelter 3 (Use 1).
    [Fact]
    public void Lines_HandExample14_IronIngotUsersMakeTwoBelts()
    {
        // Arrange: the manifold, and the 3 Constructors of example 14 as users
        var manifold = new Manifold(RealRecipes);
        List<LineUser> users = [new(TestItems.IronPlate, 1, 30), new(TestItems.IronPlate, 2, 30), new(TestItems.IronPlate, 3, 30)];

        // Act: the Iron Ingot lines on Mk.1
        var lines = manifold.Lines(TestItems.IronIngot, users, TestLevels.BeltMk1PipeMk1, NoLinePicks());

        // Assert: what must come out
        Assert.Equal(2, lines.Count);
        AssertLine(TestItems.IronIngot, 1, 60, lines[0]);
        Assert.Equal(2, lines[0].Users.Count);
        AssertUser(TestItems.IronPlate, 1, 30, lines[0].Users[0]);
        AssertUser(TestItems.IronPlate, 2, 30, lines[0].Users[1]);
        Assert.Equal(2, lines[0].Makers.Count);
        AssertMaker(Machine.Smelter, null, 1, 1.0, 30, lines[0].Makers[0]);
        AssertMaker(Machine.Smelter, null, 2, 1.0, 30, lines[0].Makers[1]);
        AssertLine(TestItems.IronIngot, 2, 30, lines[1]);
        AssertUser(TestItems.IronPlate, 3, 30, Assert.Single(lines[1].Users));
        AssertMaker(Machine.Smelter, null, 3, 1.0, 30, Assert.Single(lines[1].Makers));
    }
//End of Example 14 Lines Test

//This test is used to test "in order": a closed line never takes a user again, also when it would fit.
    // Users made by hand: 30, 20, 15 and 5 Iron Ingot. Line speed 60.
    // Line 1: 30, then 30 + 20 = 50. 50 + 15 = 65 is more than 60, so line 2 starts with 15.
    // The last user (5) would fit on line 1 (50 + 5 = 55), but line 1 is closed: it goes on line 2 (15 + 5 = 20).
    // Makers: line 1 (50) = Smelter 1 and 2, line 2 (20) = Smelter 3.
    [Fact]
    public void Lines_UsersInOrder_AClosedLineTakesNoMoreUsers()
    {
        // Arrange: the manifold, and 4 users made by hand
        var manifold = new Manifold(RealRecipes);
        List<LineUser> users = [new(TestItems.IronPlate, 1, 30), new(TestItems.IronPlate, 2, 20), new(TestItems.IronPlate, 3, 15), new(TestItems.IronPlate, 4, 5)];

        // Act: the Iron Ingot lines on Mk.1
        var lines = manifold.Lines(TestItems.IronIngot, users, TestLevels.BeltMk1PipeMk1, NoLinePicks());

        // Assert: what must come out
        Assert.Equal(2, lines.Count);
        AssertLine(TestItems.IronIngot, 1, 50, lines[0]);
        Assert.Equal([1, 2], lines[0].Users.Select(user => user.MachineNumber));
        Assert.Equal([1, 2], lines[0].Makers.Select(maker => maker.Tile.Number));
        AssertLine(TestItems.IronIngot, 2, 20, lines[1]);
        Assert.Equal([3, 4], lines[1].Users.Select(user => user.MachineNumber));
        Assert.Equal([3], lines[1].Makers.Select(maker => maker.Tile.Number));
    }
//End of Users In Order Lines Test

//This test is used to test the picks of each line: the key is (item, line number).
    // The 3 Smelters of example 14 need 30 Iron Ore each. Line 1: Smelter 1 and 2 (60), line 2: Smelter 3 (30).
    // Line 1 has no picks: Miner 1 Normal, Machine Output 60, Use 60 / 60 = 1.
    // Line 2 has the pick Pure: Miner 2 Pure, capped at 60 on Mk.1 (like #38), Use 30 / 60 = 0.5, it puts 30 on the line.
    [Fact]
    public void Lines_IronOre_UsesThePicksOfEachLine()
    {
        // Arrange: the manifold, the 3 Smelters of example 14 as users, and a Pure pick for Iron Ore main belt 2
        var manifold = new Manifold(RealRecipes);
        List<LineUser> users = [new(TestItems.IronIngot, 1, 30), new(TestItems.IronIngot, 2, 30), new(TestItems.IronIngot, 3, 30)];
        var picks = new Dictionary<(Item Item, int Number), List<NodeQuality>> { [(TestItems.IronOre, 2)] = [NodeQuality.Pure] };

        // Act: the Iron Ore lines on Mk.1
        var lines = manifold.Lines(TestItems.IronOre, users, TestLevels.BeltMk1PipeMk1, picks);

        // Assert: what must come out
        Assert.Equal(2, lines.Count);
        AssertLine(TestItems.IronOre, 1, 60, lines[0]);
        AssertMaker(Machine.Miner, NodeQuality.Normal, 1, 1.0, 60, Assert.Single(lines[0].Makers));
        AssertLine(TestItems.IronOre, 2, 30, lines[1]);
        AssertMaker(Machine.Miner, NodeQuality.Pure, 2, 0.5, 30, Assert.Single(lines[1].Makers));
    }
//End of Picks Of Each Line Test

//This test is used to test a fluid: it gets main pipes, with the pipe speed as its line speed.
    // 11 Refineries (Plastic) need 30 Crude Oil each. Mk.1 pipe: 300 m³.
    // Line 1: users 1 to 10 = 300, user 11 does not fit (330 is more than 300), so line 2: 30.
    // Oil Extractor Normal: 60 * 2 = 120, port 120 is not more than 300, so Machine Output 120.
    // Line 1 (300): Extractor 1 and 2 = 240, Extractor 3: 360 is at least 300, Use (300 - 240) / 120 = 0.5.
    // Line 2 (30): Extractor 4, Use 30 / 120 = 0.25.
    [Fact]
    public void Lines_CrudeOil_IsAMainPipeWithThePipeSpeed()
    {
        // Arrange: the manifold, and 11 Refineries as users
        var manifold = new Manifold(RealRecipes);
        var users = Enumerable.Range(1, 11).Select(number => new LineUser(TestItems.Plastic, number, 30)).ToList();

        // Act: the Crude Oil lines on a Mk.1 pipe
        var lines = manifold.Lines(TestItems.CrudeOil, users, TestLevels.BeltMk1PipeMk1, NoLinePicks());

        // Assert: what must come out
        Assert.Equal(2, lines.Count);
        AssertLine(TestItems.CrudeOil, 1, 300, lines[0]);
        Assert.Equal(10, lines[0].Users.Count);
        Assert.Equal(3, lines[0].Makers.Count);
        AssertMaker(Machine.OilExtractor, NodeQuality.Normal, 1, 1.0, 120, lines[0].Makers[0]);
        AssertMaker(Machine.OilExtractor, NodeQuality.Normal, 3, 0.5, 60, lines[0].Makers[2]);
        AssertLine(TestItems.CrudeOil, 2, 30, lines[1]);
        AssertUser(TestItems.Plastic, 11, 30, Assert.Single(lines[1].Users));
        AssertMaker(Machine.OilExtractor, NodeQuality.Normal, 4, 0.25, 30, Assert.Single(lines[1].Makers));
    }
//End of Crude Oil Main Pipe Test

//This test is used to test the by-products of a line (Spec.md: By-product of a main belt).
    // Refinery (Plastic) on Mk.1: ports 30 Crude Oil (pipe 300), 20 Plastic (belt 60), 10 Heavy Oil Residue (pipe 300): Speed factor 1.
    // Users made by hand: 30 and 10 Plastic, load 40. Refinery 1 and 2 (40 / 20 = 2, both Use 1).
    // By-product = 40 * (10 / 20) = 20 Heavy Oil Residue.
    [Fact]
    public void Lines_Plastic_HasTheByProductsOfItsMakers()
    {
        // Arrange: the manifold, and 2 users of Plastic made by hand
        var manifold = new Manifold(RealRecipes);
        List<LineUser> users = [new(TestItems.CircuitBoard, 1, 30), new(TestItems.CircuitBoard, 2, 10)];

        // Act: the Plastic lines on Mk.1
        var lines = manifold.Lines(TestItems.Plastic, users, TestLevels.BeltMk1PipeMk1, NoLinePicks());

        // Assert: what must come out
        var line = Assert.Single(lines);
        AssertLine(TestItems.Plastic, 1, 40, line);
        Assert.Equal(2, line.Makers.Count);
        var byProduct = Assert.Single(line.ByProducts);
        Assert.Equal(TestItems.HeavyOilResidue, byProduct.Item);
        Assert.Equal(20, byProduct.PerMinute, 6);
    }
//End of Plastic By-products Test

//This test is used to test the "Done when" of issue #44: 100 Screw with Mk.1 belts and every Miner on Normal
    // gives 1 Miner, 1 Smelter, 2 Constructors for Iron Rod and 3 Constructors for Screw.
    // Worked out by Claude with the rules:
    // Output: Screw Constructor 40 (Speed factor 1). 100: Constructor 1 and 2 (Use 1), Constructor 3 (Use (100 - 80) / 40 = 0.5).
    //   One line of 100 with no users (100 is more than 60: the page shows the warning, Plan does not change).
    //   Inputs: 10, 10 and 5 Iron Rod.
    // Iron Rod: users Screw 1, 2, 3 (10 + 10 + 5 = 25), 1 line. Constructor 15: Constructor 1 (Use 1), 2 (Use (25 - 15) / 15 = 0.67).
    //   Inputs: 15 and 10 Iron Ingot.
    // Iron Ingot: users Iron Rod 1, 2 (25), 1 line. Smelter 1, Use 25 / 30 = 0.83. Input: 25 Iron Ore.
    // Iron Ore: user Iron Ingot 1 (25), 1 line. Miner 1 Normal, Use 25 / 60 = 0.42.
    [Fact]
    public void Plan_Screw100Mk1_DoneWhenOfIssue44()
    {
        // Arrange: the manifold with the real recipes
        var manifold = new Manifold(RealRecipes);

        // Act: the plan for 100 Screw on Mk.1, no picks
        var plan = manifold.Plan(TestItems.Screw, 100, TestLevels.BeltMk1PipeMk1, NoLinePicks());

        // Assert: the output line
        Assert.Equal(TestItems.Screw, plan.Item);
        Assert.Equal(100, plan.Wanted);
        AssertLine(TestItems.Screw, 1, 100, plan.Output);
        Assert.Empty(plan.Output.Users);
        Assert.Equal(3, plan.Output.Makers.Count);
        AssertMaker(Machine.Constructor, null, 3, 0.5, 20, plan.Output.Makers[2]);

        // Assert: the main lines, in the order of ItemOrder
        Assert.Equal([TestItems.IronRod, TestItems.IronIngot, TestItems.IronOre], plan.MainLines.Select(line => line.Item));
        var ironRod = plan.MainLines[0];
        AssertLine(TestItems.IronRod, 1, 25, ironRod);
        Assert.Equal(3, ironRod.Users.Count);
        AssertUser(TestItems.Screw, 1, 10, ironRod.Users[0]);
        AssertUser(TestItems.Screw, 2, 10, ironRod.Users[1]);
        AssertUser(TestItems.Screw, 3, 5, ironRod.Users[2]);
        Assert.Equal(2, ironRod.Makers.Count);
        AssertMaker(Machine.Constructor, null, 2, (25.0 - 15) / 15, 10, ironRod.Makers[1]);
        var ironIngot = plan.MainLines[1];
        AssertLine(TestItems.IronIngot, 1, 25, ironIngot);
        AssertUser(TestItems.IronRod, 2, 10, ironIngot.Users[1]);
        AssertMaker(Machine.Smelter, null, 1, 25.0 / 30, 25, Assert.Single(ironIngot.Makers));
        var ironOre = plan.MainLines[2];
        AssertLine(TestItems.IronOre, 1, 25, ironOre);
        AssertMaker(Machine.Miner, NodeQuality.Normal, 1, 25.0 / 60, 25, Assert.Single(ironOre.Makers));

        // Assert: the totals count every maker once (3 + 2 Constructors)
        var machines = MachineTotals.ByType(plan.Totals);
        Assert.Equal(5, machines[Machine.Constructor]);
        Assert.Equal(1, machines[Machine.Smelter]);
        Assert.Equal(1, machines[Machine.Miner]);
    }
//End of Done When Plan Test

//This test is used to test hand example 14 from the start to the end: 60 Iron Plate on Mk.1, every Miner on Normal.
    // From Spec example 14 (Jiya's numbers):
    // Output: Constructor 1, 2, 3 (Use 1), 60 / 60, no warning. Each needs 30 Iron Ingot.
    // Iron Ingot main belt 1: Constructor 1, 2 (60), Smelter 1, 2. Iron Ingot main belt 2: Constructor 3 (30), Smelter 3.
    // Iron Ore main belt 1: Smelter 1, 2 (60), Miner 1 (Use 1). Iron Ore main belt 2: Smelter 3 (30), Miner 2 (Use 0.5).
    // Totals: 3 Constructors, 3 Smelters, 2 Miners and 90 Iron Ore.
    [Fact]
    public void Plan_HandExample14_IronPlate60Mk1()
    {
        // Arrange: the manifold with the real recipes
        var manifold = new Manifold(RealRecipes);

        // Act: the plan for 60 Iron Plate on Mk.1, no picks
        var plan = manifold.Plan(TestItems.IronPlate, 60, TestLevels.BeltMk1PipeMk1, NoLinePicks());

        // Assert: the output
        AssertLine(TestItems.IronPlate, 1, 60, plan.Output);
        Assert.Equal(3, plan.Output.Makers.Count);
        AssertMaker(Machine.Constructor, null, 3, 1.0, 20, plan.Output.Makers[2]);

        // Assert: the 4 main belts
        Assert.Equal(4, plan.MainLines.Count);
        AssertLine(TestItems.IronIngot, 1, 60, plan.MainLines[0]);
        Assert.Equal([1, 2], plan.MainLines[0].Users.Select(user => user.MachineNumber));
        Assert.Equal([1, 2], plan.MainLines[0].Makers.Select(maker => maker.Tile.Number));
        AssertLine(TestItems.IronIngot, 2, 30, plan.MainLines[1]);
        AssertUser(TestItems.IronPlate, 3, 30, Assert.Single(plan.MainLines[1].Users));
        AssertMaker(Machine.Smelter, null, 3, 1.0, 30, Assert.Single(plan.MainLines[1].Makers));
        AssertLine(TestItems.IronOre, 1, 60, plan.MainLines[2]);
        Assert.Equal([1, 2], plan.MainLines[2].Users.Select(user => user.MachineNumber));
        AssertMaker(Machine.Miner, NodeQuality.Normal, 1, 1.0, 60, Assert.Single(plan.MainLines[2].Makers));
        AssertLine(TestItems.IronOre, 2, 30, plan.MainLines[3]);
        AssertUser(TestItems.IronIngot, 3, 30, Assert.Single(plan.MainLines[3].Users));
        AssertMaker(Machine.Miner, NodeQuality.Normal, 2, 0.5, 30, Assert.Single(plan.MainLines[3].Makers));

        // Assert: the totals
        var machines = MachineTotals.ByType(plan.Totals);
        Assert.Equal(3, machines[Machine.Constructor]);
        Assert.Equal(3, machines[Machine.Smelter]);
        Assert.Equal(2, machines[Machine.Miner]);
        var ore = Assert.Single(plan.Totals.RawMaterials);
        Assert.Equal(TestItems.IronOre, ore.Item);
        Assert.Equal(90, ore.PerMinute, 6);
    }
//End of Example 14 Plan Test

//This test is used to test an item that is needed in two places: Iron Rod is made once, on one set of main belts.
    // 6 Rotor on Mk.2 (belt 120): no Machine cap (Rotor ports 20, 100 and 4 are not more than 120), so every machine is full speed.
    // Output: Assembler 4. Assembler 1 (Use 1): 20 Iron Rod, 100 Screw. Assembler 2 (Use (6 - 4) / 4 = 0.5): 10 Iron Rod, 50 Screw.
    // Screw: users Rotor 1 (100), Rotor 2 (50). 100 + 50 = 150 is more than 120, so Screw main belt 1 (100) and 2 (50).
    //   Screw Constructor 40. Belt 1: Constructor 1, 2 (Use 1), 3 (Use 0.5); belt 2: Constructor 4 (Use 1), 5 (Use 0.25).
    //   Iron Rod inputs: 10, 10, 5, 10, 2.5.
    // Iron Rod: users Rotor 1 (20), Rotor 2 (10), then Screw 1 to 5 (in the order of ItemOrder: Rotor before Screw).
    //   20 + 10 + 10 + 10 + 5 + 10 + 2.5 = 67.5, 1 line. Iron Rod Constructor 15: 4 with Use 1, Constructor 5 with Use 0.5.
    // Iron Ingot: 67.5, 1 line, Smelter 30: Smelter 1, 2 (Use 1), Smelter 3 (Use 7.5 / 30 = 0.25).
    // Iron Ore: 67.5, 1 line, Miner Normal 60 (Mk.2): Miner 1 (Use 1), Miner 2 (Use 7.5 / 60 = 0.125).
    // Totals: 2 Assemblers, 10 Constructors (5 Screw + 5 Iron Rod), 3 Smelters, 2 Miners.
    [Fact]
    public void Plan_Rotor6Mk2_IronRodIsMadeOnce()
    {
        // Arrange: the manifold with the real recipes
        var manifold = new Manifold(RealRecipes);

        // Act: the plan for 6 Rotor on Mk.2, no picks
        var plan = manifold.Plan(TestItems.Rotor, 6, TestLevels.BeltMk2PipeMk2, NoLinePicks());

        // Assert: the main lines: 2 Screw belts, then only ONE Iron Rod belt
        Assert.Equal([TestItems.Screw, TestItems.Screw, TestItems.IronRod, TestItems.IronIngot, TestItems.IronOre], plan.MainLines.Select(line => line.Item));
        Assert.Equal([1, 2, 1, 1, 1], plan.MainLines.Select(line => line.Number));
        AssertLine(TestItems.Screw, 1, 100, plan.MainLines[0]);
        AssertLine(TestItems.Screw, 2, 50, plan.MainLines[1]);
        Assert.Equal([4, 5], plan.MainLines[1].Makers.Select(maker => maker.Tile.Number));

        // Assert: the Iron Rod belt has the users of BOTH items: first the Rotor Assemblers, then the Screw Constructors
        var ironRod = plan.MainLines[2];
        AssertLine(TestItems.IronRod, 1, 67.5, ironRod);
        Assert.Equal(7, ironRod.Users.Count);
        AssertUser(TestItems.Rotor, 1, 20, ironRod.Users[0]);
        AssertUser(TestItems.Rotor, 2, 10, ironRod.Users[1]);
        AssertUser(TestItems.Screw, 1, 10, ironRod.Users[2]);
        AssertUser(TestItems.Screw, 5, 2.5, ironRod.Users[6]);
        Assert.Equal(5, ironRod.Makers.Count);
        AssertMaker(Machine.Constructor, null, 5, 0.5, 7.5, ironRod.Makers[4]);

        // Assert: the totals
        var machines = MachineTotals.ByType(plan.Totals);
        Assert.Equal(2, machines[Machine.Assembler]);
        Assert.Equal(10, machines[Machine.Constructor]);
        Assert.Equal(3, machines[Machine.Smelter]);
        Assert.Equal(2, machines[Machine.Miner]);
    }
//End of Rotor Plan Test

//This test is used to test the picks in Plan: the key (item, line number) also works for the output line.
    // 30 Iron Ingot on Mk.1: Smelter 1 needs 30 Iron Ore. Iron Ore main belt 1 has the pick Pure:
    // Miner 1 Pure, capped at 60 on Mk.1, Use 30 / 60 = 0.5.
    // 30 Iron Ore (the ore itself is the item you asked for): the output line is (Iron Ore, 1), pick Impure:
    // Miner 1 Impure = 30, Use 1. There are no main lines.
    [Fact]
    public void Plan_Picks_AreUsedForMainLinesAndForTheOutput()
    {
        // Arrange: the manifold, a Pure pick and an Impure pick for Iron Ore main belt 1
        var manifold = new Manifold(RealRecipes);
        var pure = new Dictionary<(Item Item, int Number), List<NodeQuality>> { [(TestItems.IronOre, 1)] = [NodeQuality.Pure] };
        var impure = new Dictionary<(Item Item, int Number), List<NodeQuality>> { [(TestItems.IronOre, 1)] = [NodeQuality.Impure] };

        // Act: the plan for 30 Iron Ingot, and the plan for 30 Iron Ore, on Mk.1
        var ingotPlan = manifold.Plan(TestItems.IronIngot, 30, TestLevels.BeltMk1PipeMk1, pure);
        var orePlan = manifold.Plan(TestItems.IronOre, 30, TestLevels.BeltMk1PipeMk1, impure);

        // Assert: what must come out
        var ironOre = Assert.Single(ingotPlan.MainLines);
        AssertMaker(Machine.Miner, NodeQuality.Pure, 1, 0.5, 30, Assert.Single(ironOre.Makers));
        AssertMaker(Machine.Miner, NodeQuality.Impure, 1, 1.0, 30, Assert.Single(orePlan.Output.Makers));
        Assert.Empty(orePlan.MainLines);
    }
//End of Picks Plan Test

//This test is used to test a fluid in Plan: Crude Oil gets a main pipe, and the output has its by-product.
    // 20 Plastic on Mk.1: Refinery 1 (Use 1), needs 30 Crude Oil, by-product 20 * (10 / 20) = 10 Heavy Oil Residue.
    // Crude Oil main pipe 1: user Plastic 1 (30), Oil Extractor 1 Normal (120), Use 30 / 120 = 0.25.
    // Totals: 1 Refinery, 1 Oil Extractor, raw material 30 Crude Oil, by-product 10 Heavy Oil Residue.
    [Fact]
    public void Plan_Plastic20Mk1_CrudeOilMainPipeAndByProduct()
    {
        // Arrange: the manifold with the real recipes
        var manifold = new Manifold(RealRecipes);

        // Act: the plan for 20 Plastic on Mk.1, no picks
        var plan = manifold.Plan(TestItems.Plastic, 20, TestLevels.BeltMk1PipeMk1, NoLinePicks());

        // Assert: the output and its by-product
        AssertMaker(Machine.Refinery, null, 1, 1.0, 20, Assert.Single(plan.Output.Makers));
        var byProduct = Assert.Single(plan.Output.ByProducts);
        Assert.Equal(TestItems.HeavyOilResidue, byProduct.Item);
        Assert.Equal(10, byProduct.PerMinute, 6);

        // Assert: the main pipe
        var crudeOil = Assert.Single(plan.MainLines);
        AssertLine(TestItems.CrudeOil, 1, 30, crudeOil);
        AssertUser(TestItems.Plastic, 1, 30, Assert.Single(crudeOil.Users));
        AssertMaker(Machine.OilExtractor, NodeQuality.Normal, 1, 0.25, 30, Assert.Single(crudeOil.Makers));

        // Assert: the totals
        var machines = MachineTotals.ByType(plan.Totals);
        Assert.Equal(1, machines[Machine.Refinery]);
        Assert.Equal(1, machines[Machine.OilExtractor]);
        var raw = Assert.Single(plan.Totals.RawMaterials);
        Assert.Equal(TestItems.CrudeOil, raw.Item);
        Assert.Equal(30, raw.PerMinute, 6);
    }
//End of Plastic Plan Test

//This test is used to test Totals by itself, with lines made by hand (the 100 Screw of issue #44).
    // Output: 3 Constructors, Iron Rod: 2 Constructors, Iron Ingot: 1 Smelter, Iron Ore: 1 Miner.
    // One Step for the output and one for every line: 4 Steps. MachineTotals.ByType then counts 5 Constructors, 1 Smelter, 1 Miner.
    [Fact]
    public void Totals_Screw100_CountsEveryMakerOnce()
    {
        // Arrange: the lines of 100 Screw made by hand, and the whole calculation
        var output = new MainLine(TestItems.Screw, 1, 100, [HandMaker(Machine.Constructor, 1), HandMaker(Machine.Constructor, 2), HandMaker(Machine.Constructor, 3)], []);
        List<MainLine> lines =
        [
            new MainLine(TestItems.IronRod, 1, 25, [HandMaker(Machine.Constructor, 1), HandMaker(Machine.Constructor, 2)], []),
            new MainLine(TestItems.IronIngot, 1, 25, [HandMaker(Machine.Smelter, 1)], []),
            new MainLine(TestItems.IronOre, 1, 25, [HandMaker(Machine.Miner, 1)], [])
        ];
        var whole = RealCalculator.Calculate(TestItems.Screw, 100, null, TestLevels.BeltMk1PipeMk1);

        // Act: the totals
        var totals = Manifold.Totals(output, lines, whole);

        // Assert: what must come out
        Assert.Equal(4, totals.Steps.Count);
        Assert.Equal(TestItems.Screw, totals.Steps[0].Item);
        Assert.Equal(3, totals.Steps[0].MachineCount);
        Assert.Equal(100, totals.Steps[0].OutputPerMinute);
        var machines = MachineTotals.ByType(totals);
        Assert.Equal(5, machines[Machine.Constructor]);
        Assert.Equal(1, machines[Machine.Smelter]);
        Assert.Equal(1, machines[Machine.Miner]);
    }
//End of Totals Test

//This test is used to test that raw materials and by-products do not change (Spec.md: The totals).
    // They are the ones of one Calculate of the whole wanted amount: 20 Plastic needs 30 Crude Oil, by-product 10 Heavy Oil Residue.
    [Fact]
    public void Totals_Plastic20_RawMaterialsAndByProductsOfTheWholeCalculation()
    {
        // Arrange: the lines of 20 Plastic made by hand, and the whole calculation
        var output = new MainLine(TestItems.Plastic, 1, 20, [HandMaker(Machine.Refinery, 1)], []);
        List<MainLine> lines = [new MainLine(TestItems.CrudeOil, 1, 30, [HandMaker(Machine.OilExtractor, 1)], [])];
        var whole = RealCalculator.Calculate(TestItems.Plastic, 20, null, TestLevels.BeltMk1PipeMk1);

        // Act: the totals
        var totals = Manifold.Totals(output, lines, whole);

        // Assert: what must come out
        Assert.Equal(whole.RawMaterials, totals.RawMaterials);
        Assert.Equal(whole.ByProducts, totals.ByProducts);
    }
//End of Totals Raw Materials Test

    // Written by Claude (#45, drafted by Sol). New nodes use the last top pick.

    // New Miners use Pure, while the existing machine cap still applies.
    [Fact]
    public void NewQuality_NoPicks_MinersArePure()
    {
        // Arrange
        var manifold = new Manifold(RealRecipes);
        // Act
        // Load 90, first number 1, count 2: ManifoldTests.cs:104-119.
        // Pure stays capped at 60 on Mk.1: Spec.md:111.
        var makers = manifold.Makers(
            TestItems.IronOre, 90, TestLevels.BeltMk1PipeMk1, [], 1, NodeQuality.Pure);
        // Assert
        Assert.Equal(2, makers.Count);
        Assert.All(makers, maker =>
        {
            Assert.Equal(Machine.Miner, maker.Machine);
            Assert.Equal(NodeQuality.Pure, maker.Quality);
        });
    }

    // An old pick wins; only the extra Miner gets the new quality.
    [Fact]
    public void NewQuality_ExistingPick_WinsBeforeNewPureMiner()
    {
        // Arrange
        var manifold = new Manifold(RealRecipes);
        // Act
        // Load 60 with an Impure pick needs another Miner: HomeTests.cs:1064-1076.
        // Spec.md:114 changes that new Miner's quality to the last top pick.
        var makers = manifold.Makers(
            TestItems.IronOre, 60, TestLevels.BeltMk1PipeMk1,
            [NodeQuality.Impure], 1, NodeQuality.Pure);
        // Assert
        Assert.Equal(
            [NodeQuality.Impure, NodeQuality.Pure],
            makers.Select(maker => maker.Quality!.Value));
    }

    // Water keeps no quality, so a top pick cannot change its rate.
    [Fact]
    public void NewQuality_Water_StillHasNoQuality()
    {
        // Arrange
        var manifold = new Manifold(RealRecipes);
        // Act
        // Load 180, first number 1, count 2: ManifoldTests.cs:125-141.
        var makers = manifold.Makers(
            TestItems.Water, 180, TestLevels.BeltMk1PipeMk1,
            [NodeQuality.Pure], 1, NodeQuality.Pure);
        // Assert
        Assert.Equal(2, makers.Count);
        Assert.All(makers, maker =>
        {
            Assert.Equal(Machine.WaterExtractor, maker.Machine);
            Assert.Null(maker.Quality);
        });
    }

    // Public Lines must pass the new quality to makers on every line.
    [Fact]
    public void NewQuality_Lines_AllNewMinersArePure()
    {
        // Arrange
        var manifold = new Manifold(RealRecipes);
        // Users, machine numbers, loads and two single-Miner lines:
        // ManifoldTests.cs:274-294 (Lines_IronOre_UsesThePicksOfEachLine).
        List<LineUser> users =
        [
            new(TestItems.IronIngot, 1, 30),
            new(TestItems.IronIngot, 2, 30),
            new(TestItems.IronIngot, 3, 30)
        ];
        // Act
        var lines = manifold.Lines(
            TestItems.IronOre, users, TestLevels.BeltMk1PipeMk1,
            NoLinePicks(), NodeQuality.Pure);
        // Assert
        Assert.Equal(2, lines.Count);
        Assert.All(lines, line =>
            Assert.Equal(NodeQuality.Pure, Assert.Single(line.Makers).Quality));
    }

    // Plan must reach output nodes, every ore belt, and fluid extractors.
    [Fact]
    public void NewQuality_Plan_AllNodeMakersArePure()
    {
        // Arrange
        var manifold = new Manifold(RealRecipes);
        (Item Item, double Wanted)[] cases =
        [
            // Existing output-node load: ManifoldTests.cs:512.
            (TestItems.IronOre, 30),
            // Multiple ore belts: ManifoldTests.cs:417-435.
            (TestItems.IronPlate, 60),
            // Oil on a main pipe: ManifoldTests.cs:533-545.
            (TestItems.Plastic, 20),
            // Resource Well Extractor load: CalculatorTests.cs:555-567.
            (TestItems.NitrogenGas, 60)
        ];
        // Act
        var plans = cases.Select(testCase => manifold.Plan(
            testCase.Item, testCase.Wanted, TestLevels.BeltMk1PipeMk1,
            NoLinePicks(), NodeQuality.Pure)).ToList();
        // Assert
        foreach (var plan in plans)
        {
            var nodes = plan.MainLines.Append(plan.Output)
                .SelectMany(line => line.Makers)
                .Where(maker => NodeQualities.HasQuality(maker.Machine)).ToList();
            Assert.NotEmpty(nodes);
            Assert.All(nodes, maker => Assert.Equal(NodeQuality.Pure, maker.Quality));
        }
    }

    // Old callers still get Normal when they leave out the new argument.
    [Fact]
    public void NewQuality_Omitted_StillUsesNormal()
    {
        // Arrange
        var manifold = new Manifold(RealRecipes);
        // Act
        // Load 90 and first number 1: ManifoldTests.cs:114.
        // Default Normal: Spec.md:114.
        var makers = manifold.Makers(
            TestItems.IronOre, 90, TestLevels.BeltMk1PipeMk1, [], 1);
        // Assert
        Assert.NotEmpty(makers);
        Assert.All(makers, maker => Assert.Equal(NodeQuality.Normal, maker.Quality));
    }

    // ===== Miner level (tests drafted by Sol 6.1, placed by Claude) =====

//This test is used to test Mk2 and Mk3 Miner output and use.
    // The expected result is two Mk2 Miners (120 + 60), or one Mk3 Miner (180).
    // recipes.json: Iron Ore 30/min. Normal x2: Mk2 = 120, Mk3 = 240.
    // Load 180: Mk2 uses 1 and 0.5; Mk3 uses 0.75. Mk6 carries 1200/min.
    [Theory]
    [InlineData(MinerLevel.Mk2, 2, 1.0, 120.0)]
    [InlineData(MinerLevel.Mk3, 1, 0.75, 180.0)]
    public void MinerLevel_Makers_Normal_UsesLevel(
        MinerLevel level, int count, double firstUse, double firstOutput)
    {
        // Arrange
        var manifold = new Manifold(RealRecipes);
        var levels = new LineLevels(BeltLevel.Mk6, PipeLevel.Mk2, level);

        // Act
        var makers = manifold.Makers(TestItems.IronOre, 180, levels, [], 1);

        // Assert
        Assert.Equal(count, makers.Count);
        AssertMaker(Machine.Miner, NodeQuality.Normal, 1, firstUse, firstOutput, makers[0]);
        if (count == 2)
        {
            AssertMaker(Machine.Miner, NodeQuality.Normal, 2, 0.5, 60, makers[1]);
        }
        Assert.All(makers, maker => Assert.Empty(maker.Tile.Inputs));
    }
//End of Miner Level Output Test

//This test is used to test quality and Miner level together.
    // The expected result is two Pure Mk2 Miners, with use 1 and 0.5.
    // recipes.json: 30 * Pure 4 * Mk2 2 = 240/min, below Mk6's 1200/min.
    // Load 360: first output 240, last output 120, last use 120 / 240 = 0.5.
    [Fact]
    public void MinerLevel_Makers_PureMk2_MultipliesQualityAndLevel()
    {
        // Arrange
        var manifold = new Manifold(RealRecipes);
        var levels = new LineLevels(BeltLevel.Mk6, PipeLevel.Mk2, MinerLevel.Mk2);

        // Act
        var makers = manifold.Makers(
            TestItems.IronOre, 360, levels, [NodeQuality.Pure], 1, NodeQuality.Pure);

        // Assert
        Assert.Equal(2, makers.Count);
        AssertMaker(Machine.Miner, NodeQuality.Pure, 1, 1.0, 240, makers[0]);
        AssertMaker(Machine.Miner, NodeQuality.Pure, 2, 0.5, 120, makers[1]);
    }
//End of Quality And Miner Level Test

//This test is used to test the belt cap after applying the Miner level.
    // The expected result is two Pure Mk3 Miners, producing 60 and 30.
    // recipes.json: 30 * Pure 4 * Mk3 4 = 480/min.
    // Mk1 belt: factor 60 / 480 = 0.125, output 60. Load 90: use 1 and 0.5.
    [Fact]
    public void MinerLevel_Makers_Mk1Belt_StillCapsTheMiner()
    {
        // Arrange
        var manifold = new Manifold(RealRecipes);
        var levels = new LineLevels(BeltLevel.Mk1, PipeLevel.Mk2, MinerLevel.Mk3);

        // Act
        var makers = manifold.Makers(
            TestItems.IronOre, 90, levels, [NodeQuality.Pure], 1, NodeQuality.Pure);

        // Assert
        Assert.Equal(2, makers.Count);
        AssertMaker(Machine.Miner, NodeQuality.Pure, 1, 1.0, 60, makers[0]);
        AssertMaker(Machine.Miner, NodeQuality.Pure, 2, 0.5, 30, makers[1]);
    }
//End of Miner Level Belt Cap Test

//This test is used to test Extractors with Miner Mk3.
    // The expected result is the same output, quality and use as Miner Mk1.
    // recipes.json: Oil 60 * Pure 4 = 240; Nitrogen 30 * Pure 4 = 120.
    // Loads 360 and 180 need two machines with use 1 and 0.5; pipe Mk2 carries 600.
    [Theory]
    [InlineData(nameof(TestItems.CrudeOil), Machine.OilExtractor, 360.0, 240.0)]
    [InlineData(nameof(TestItems.NitrogenGas), Machine.ResourceWellExtractor, 180.0, 120.0)]
    public void MinerLevel_Makers_Extractors_DoNotChange(
        string itemName, Machine machine, double load, double output)
    {
        // Arrange
        var manifold = new Manifold(RealRecipes);
        var item = TestItems.Get(itemName);
        var levels = new LineLevels(BeltLevel.Mk6, PipeLevel.Mk2, MinerLevel.Mk3);

        // Act
        var makers = manifold.Makers(item, load, levels, [], 1, NodeQuality.Pure);
        var original = manifold.Makers(
            item, load, TestLevels.BeltMk6PipeMk2, [], 1, NodeQuality.Pure);

        // Assert
        Assert.Equal(2, makers.Count);
        AssertMaker(machine, NodeQuality.Pure, 1, 1.0, output, makers[0]);
        AssertMaker(machine, NodeQuality.Pure, 2, 0.5, output / 2, makers[1]);
        AssertSame.Tiles(original.Select(maker => maker.Tile).ToList(),
            makers.Select(maker => maker.Tile).ToList());
    }
//End of Extractors Keep Their Output Test

//This test is used to test that a plan changes only its Miners.
    // The expected result is 3 Miners becoming 2, with every other line and raw material unchanged.
    // recipes.json: 120 Plates need 180 Ingots and 180 Ore.
    // Constructors: 120 / 20 = 6; Smelters: 180 / 30 = 6.
    // Normal Miners: Mk1 180 / 60 = 3; Mk2 uses 120 + 60 = 2. Mk6 carries 1200.
    [Fact]
    public void MinerLevel_Plan_FewerMiners_OtherLinesAndRawMaterialsStayTheSame()
    {
        // Arrange
        var manifold = new Manifold(RealRecipes);

        // Act
        var original = manifold.Plan(
            TestItems.IronPlate, 120, TestLevels.BeltMk6PipeMk2, NoLinePicks());
        var changed = manifold.Plan(TestItems.IronPlate, 120,
            new LineLevels(BeltLevel.Mk6, PipeLevel.Mk2, MinerLevel.Mk2), NoLinePicks());

        // Assert
        var beforeOre = original.MainLines.Single(line => line.Item == TestItems.IronOre);
        var afterOre = changed.MainLines.Single(line => line.Item == TestItems.IronOre);
        Assert.Equal(3, beforeOre.Makers.Count);
        Assert.Equal(2, afterOre.Makers.Count);
        Assert.Equal(beforeOre.Users, afterOre.Users);
        AssertLine(TestItems.IronOre, 1, 180, afterOre);
        AssertMaker(Machine.Miner, NodeQuality.Normal, 1, 1.0, 120, afterOre.Makers[0]);
        AssertMaker(Machine.Miner, NodeQuality.Normal, 2, 0.5, 60, afterOre.Makers[1]);

        var beforeLines = original.MainLines.Append(original.Output)
            .Where(line => line.Item != TestItems.IronOre).ToList();
        var afterLines = changed.MainLines.Append(changed.Output)
            .Where(line => line.Item != TestItems.IronOre).ToList();
        Assert.Equal(beforeLines.Count, afterLines.Count);
        for (int i = 0; i < beforeLines.Count; i++)
        {
            var before = beforeLines[i];
            var after = afterLines[i];
            AssertLine(before.Item, before.Number, before.PerMinute, after);
            Assert.Equal(before.Users, after.Users);
            Assert.Equal(before.ByProducts, after.ByProducts);
            AssertSame.Tiles(before.Makers.Select(maker => maker.Tile).ToList(),
                after.Makers.Select(maker => maker.Tile).ToList());
            Assert.Equal(before.Makers.Select(maker => (maker.Machine, maker.Quality)),
                after.Makers.Select(maker => (maker.Machine, maker.Quality)));
        }
        AssertSame.Steps(original.Totals.Steps.Where(step => step.Machine != Machine.Miner).ToList(),
            changed.Totals.Steps.Where(step => step.Machine != Machine.Miner).ToList());
        Assert.Equal(original.Totals.RawMaterials, changed.Totals.RawMaterials);
        Assert.Equal(new RawMaterial(TestItems.IronOre, 180),
            Assert.Single(changed.Totals.RawMaterials));
        Assert.Equal(original.Totals.ByProducts, changed.Totals.ByProducts);
        var machines = MachineTotals.ByType(changed.Totals);
        Assert.Equal(2, machines[Machine.Miner]);
        Assert.Equal(6, machines[Machine.Smelter]);
        Assert.Equal(6, machines[Machine.Constructor]);
    }
//End of Miner Level Plan Test
}
