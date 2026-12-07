// These tests were written by Claude as the "teammate", before the code exists (week 8, #38).
// Jiya writes Manifold (Core, namespace FactoryCalculator.Core.Calculation) to make them pass.
// Spec.md (Parallel flows, Manifold):
//   The Miners of one ore stand on a main belt. One splitter for each input, the last input takes the end of the belt.
//   The inputs go on in order: flow 1 first, then flow 2; inside one flow in step order.
//   When the next input does not fit (load + input is more than the line speed), a new main belt of that ore starts.
//   Miners: add up the Miner Output of the picks until it is at least the Main belt load, then add Normal Miners.
//   Use of the last Miner = (Main belt load - Miner Output of all other Miners) / its Miner Output
// Hand example 13 (Jiya's numbers): 100 Screw on Mk.1, Parallel flows: 2 flows of 50 Screw, Iron Ore main belt 1 with
// load 25 / 60, 1 Normal Miner with Use 0.42.
// The other numbers are worked out by Claude (Jiya's choice in #38). Every test shows how in its comment.
// An input is a Miner step: StepNumber is its place in the Steps of its flow. Flow 0 is flow 1.
using FactoryCalculator.Core.Calculation;
using FactoryCalculator.Core.Enums;
using FactoryCalculator.Core.Models;

namespace FactoryCalculator.Tests;

public class ManifoldTests
{
    private static readonly List<Recipe> RealRecipes = TestRecipes.Load();
    private static readonly Calculator RealCalculator = new(RealRecipes);

    // Belt Mk.3 carries 270/min: room for more than one Miner on one main belt.
    private static readonly LineLevels BeltMk3 = new(BeltLevel.Mk3, PipeLevel.Mk1);

    // No Miner picks for any main belt: every Miner starts on Normal.
    private static Dictionary<(Item Ore, int Number), List<NodeQuality>> NoPicks() => new();

    // count flows of the same item, each its own calculation, like FlowPlanner.Plan does with "Parallel flows".
    private static List<CalculationResult> Flows(Item item, double flowWanted, int count, LineLevels levels)
    {
        var flows = new List<CalculationResult>();
        for (int i = 0; i < count; i++)
        {
            flows.Add(RealCalculator.Calculate(item, flowWanted, null, levels));
        }
        return flows;
    }

    // One Miner: its quality and its machine card (number, use, no inputs, what it puts on the belt).
    // Use and output are compared to 6 decimals, so the order of the math in Manifold does not matter.
    private static void AssertMiner(NodeQuality quality, int number, double use, double outputPerMinute, BeltMiner actual)
    {
        Assert.Equal(quality, actual.Quality);
        Assert.Equal(number, actual.Tile.Number);
        Assert.Equal(use, actual.Tile.Use, 6);
        Assert.Equal(outputPerMinute, actual.Tile.OutputPerMinute, 6);
        Assert.Empty(actual.Tile.Inputs);
    }

    // Two hand-made main belts for the BeltFor tests (they do not need Build):
    // Iron Ore main belt 1 feeds step 1 of flow 1 and step 1 of flow 2, Coal main belt 1 feeds step 2 of flow 1.
    private static List<MainBelt> TwoBelts() =>
    [
        new MainBelt(TestItems.IronOre, 1, 60, [], [new BeltFeed(0, 1, 30), new BeltFeed(1, 1, 30)]),
        new MainBelt(TestItems.Coal, 1, 30, [], [new BeltFeed(0, 2, 30)])
    ];

//This test is used to test hand example 13: the Miners of the Iron Ore main belt (load 25 on Mk.1).
    // From Spec example 13: Miner 1 (Normal): Miner Output = 30 * 2 * 1 = 60, 60 is at least 25, so 1 Miner.
    // Use of Miner 1 = (25 - 0) / 60 = 0.42 (rounded in the Spec).
    // The expected result is 1 Normal Miner with Use 25 / 60, and it puts 25 per minute on the belt.
    [Fact]
    public void Miners_HandExample13_OneNormalMiner()
    {
        // Arrange: the manifold with the real recipes
        var manifold = new Manifold(RealRecipes);

        // Act: the Miners for a load of 25 Iron Ore on Mk.1, with one Normal pick
        var miners = manifold.Miners(TestItems.IronOre, 25, TestLevels.BeltMk1PipeMk1, [NodeQuality.Normal]);

        // Assert: what must come out
        var miner = Assert.Single(miners);
        AssertMiner(NodeQuality.Normal, 1, 25.0 / 60, 25, miner);
        Assert.Equal(0.42, miner.Tile.Use, 2);
    }
//End of Hand Example 13 Miners Test

//This test is used to test a main belt with no picks: Miners are added on Normal until it is enough.
    // Load 100 on Mk.2 (120). Normal: 30 * 2 * min(1, 120/60) = 60.
    // Miner 1: 60 is less than 100. Miner 2: 60 + 60 = 120 is at least 100, so 2 Miners.
    // Use: Miner 1 = 1, Miner 2 = (100 - 60) / 60 = 0.67. On the belt: 60 and 40.
    [Fact]
    public void Miners_NoPicks_AddsNormalMinersUntilEnough()
    {
        // Arrange: the manifold with the real recipes
        var manifold = new Manifold(RealRecipes);

        // Act: the Miners for a load of 100 Iron Ore on Mk.2, no picks
        var miners = manifold.Miners(TestItems.IronOre, 100, TestLevels.BeltMk2PipeMk2, []);

        // Assert: what must come out
        Assert.Equal(2, miners.Count);
        AssertMiner(NodeQuality.Normal, 1, 1.0, 60, miners[0]);
        AssertMiner(NodeQuality.Normal, 2, (100.0 - 60) / 60, 40, miners[1]);
    }
//End of No Picks Miners Test

//This test is used to test the Machine cap of a Miner: a Pure Miner on Mk.1 makes 60, not 120.
    // Pure: port amount = 30 * 4 = 120, Speed factor = min(1, 60/120) = 0.5, Miner Output = 30 * 4 * 0.5 = 60.
    // Load 50: 60 is at least 50, so 1 Miner. Use = 50 / 60 = 0.83 (without the cap it would be 50 / 120).
    [Fact]
    public void Miners_PureOnMk1_IsCappedAt60()
    {
        // Arrange: the manifold with the real recipes
        var manifold = new Manifold(RealRecipes);

        // Act: the Miners for a load of 50 Iron Ore on Mk.1, with one Pure pick
        var miners = manifold.Miners(TestItems.IronOre, 50, TestLevels.BeltMk1PipeMk1, [NodeQuality.Pure]);

        // Assert: what must come out
        AssertMiner(NodeQuality.Pure, 1, 50.0 / 60, 50, Assert.Single(miners));
    }
//End of Miner Cap Test

//This test is used to test a Normal and a Pure Miner on one main belt (like the drawing in the issue).
    // Load 150 on Mk.3 (270): no cap. Normal = 30 * 2 = 60, Pure = 30 * 4 = 120.
    // Miner 1: 60 is less than 150. Miner 2: 60 + 120 = 180 is at least 150, so 2 Miners.
    // Use: Miner 1 = 1, Miner 2 = (150 - 60) / 120 = 0.75. On the belt: 60 and 90.
    [Fact]
    public void Miners_NormalAndPure_OnlyTheLastIsPartlyUsed()
    {
        // Arrange: the manifold with the real recipes
        var manifold = new Manifold(RealRecipes);

        // Act: the Miners for a load of 150 Iron Ore on Mk.3, picks Normal then Pure
        var miners = manifold.Miners(TestItems.IronOre, 150, BeltMk3, [NodeQuality.Normal, NodeQuality.Pure]);

        // Assert: what must come out
        Assert.Equal(2, miners.Count);
        AssertMiner(NodeQuality.Normal, 1, 1.0, 60, miners[0]);
        AssertMiner(NodeQuality.Pure, 2, (150.0 - 60) / 120, 90, miners[1]);
    }
//End of Normal And Pure Miners Test

//This test is used to test picks that are not needed any more: they go away from the end.
    // Load 100 on Mk.3. Miner 1 (Pure) = 120 is already at least 100, so only 1 Miner.
    // The two other picks (Pure, Normal) are not used. Use = 100 / 120 = 0.83.
    [Fact]
    public void Miners_ExtraPicks_AreNotUsed()
    {
        // Arrange: the manifold with the real recipes
        var manifold = new Manifold(RealRecipes);

        // Act: the Miners for a load of 100 Iron Ore on Mk.3, three picks
        var miners = manifold.Miners(TestItems.IronOre, 100, BeltMk3, [NodeQuality.Pure, NodeQuality.Pure, NodeQuality.Normal]);

        // Assert: what must come out
        AssertMiner(NodeQuality.Pure, 1, 100.0 / 120, 100, Assert.Single(miners));
    }
//End of Extra Picks Test

//This test is used to test picks that are not enough: Normal Miners are added after them.
    // Load 100 on Mk.2. Miner 1 (Impure) = 30, less than 100. Miner 2 (Normal, added) = 30 + 60 = 90, less than 100.
    // Miner 3 (Normal, added) = 90 + 60 = 150, at least 100, so 3 Miners.
    // Use: 1, 1, (100 - 90) / 60 = 0.17. On the belt: 30, 60 and 10.
    [Fact]
    public void Miners_PicksNotEnough_AddsNormalMiners()
    {
        // Arrange: the manifold with the real recipes
        var manifold = new Manifold(RealRecipes);

        // Act: the Miners for a load of 100 Iron Ore on Mk.2, one Impure pick
        var miners = manifold.Miners(TestItems.IronOre, 100, TestLevels.BeltMk2PipeMk2, [NodeQuality.Impure]);

        // Assert: what must come out
        Assert.Equal(3, miners.Count);
        AssertMiner(NodeQuality.Impure, 1, 1.0, 30, miners[0]);
        AssertMiner(NodeQuality.Normal, 2, 1.0, 60, miners[1]);
        AssertMiner(NodeQuality.Normal, 3, (100.0 - 90) / 60, 10, miners[2]);
    }
//End of Picks Not Enough Test

//This test is used to test "at least": when the Miners make exactly the load, no Miner is added.
    // Load 60 on Mk.1. Miner 1 (Normal) = 60, and 60 is at least 60, so 1 Miner with Use 60 / 60 = 1.
    [Fact]
    public void Miners_ExactlyEnough_NoExtraMiner()
    {
        // Arrange: the manifold with the real recipes
        var manifold = new Manifold(RealRecipes);

        // Act: the Miners for a load of 60 Iron Ore on Mk.1, one Normal pick
        var miners = manifold.Miners(TestItems.IronOre, 60, TestLevels.BeltMk1PipeMk1, [NodeQuality.Normal]);

        // Assert: what must come out
        AssertMiner(NodeQuality.Normal, 1, 1.0, 60, Assert.Single(miners));
    }
//End of Exactly Enough Test

//This test is used to test hand example 13: 2 flows of 50 Screw share one Iron Ore main belt.
    // From Spec example 13: the steps of one flow are 0 Screw, 1 Iron Rod, 2 Iron Ingot, 3 Iron Ore (the input, 12.5).
    // Main belt load = 12.5 + 12.5 = 25, not more than 60: 1 main belt.
    // Splitter 1 → flow 1 · 12.5, End of belt → flow 2 · 12.5. No picks, so 1 Normal Miner with Use 25 / 60.
    [Fact]
    public void Build_HandExample13_OneMainBeltForTwoFlows()
    {
        // Arrange: the manifold, and 2 flows of 50 Screw on Mk.1
        var manifold = new Manifold(RealRecipes);
        var flows = Flows(TestItems.Screw, 50, 2, TestLevels.BeltMk1PipeMk1);

        // Act: build the main belts
        var belts = manifold.Build(flows, TestLevels.BeltMk1PipeMk1, NoPicks());

        // Assert: what must come out
        var belt = Assert.Single(belts);
        Assert.Equal(TestItems.IronOre, belt.Ore);
        Assert.Equal(1, belt.Number);
        Assert.Equal(25, belt.PerMinute);
        Assert.Equal([new BeltFeed(0, 3, 12.5), new BeltFeed(1, 3, 12.5)], belt.Feeds);
        AssertMiner(NodeQuality.Normal, 1, 25.0 / 60, 25, Assert.Single(belt.Miners));
    }
//End of Hand Example 13 Build Test

//This test is used to test "Parallel flows" with only 1 flow: there is still a main belt (Spec.md).
    // Jiya's first try of example 13: 50 Screw on Mk.1 is only 1 flow (Screw 50 is under 60).
    // 1 Iron Ore main belt with one input, step 3 of flow 1 (12.5). It takes the end of the belt: no splitter.
    // 1 Normal Miner with Use 12.5 / 60.
    [Fact]
    public void Build_OneFlow_StillHasAMainBelt()
    {
        // Arrange: the manifold, and 1 flow of 50 Screw on Mk.1
        var manifold = new Manifold(RealRecipes);
        var flows = Flows(TestItems.Screw, 50, 1, TestLevels.BeltMk1PipeMk1);

        // Act: build the main belts
        var belts = manifold.Build(flows, TestLevels.BeltMk1PipeMk1, NoPicks());

        // Assert: what must come out
        var belt = Assert.Single(belts);
        Assert.Equal(12.5, belt.PerMinute);
        Assert.Equal([new BeltFeed(0, 3, 12.5)], belt.Feeds);
        AssertMiner(NodeQuality.Normal, 1, 12.5 / 60, 12.5, Assert.Single(belt.Miners));
    }
//End of One Flow Main Belt Test

//This test is used to test a full main belt: a second main belt of the same ore starts.
    // 2 flows of 60 Iron Ingot on Mk.1. The steps of one flow are 0 Iron Ingot, 1 Iron Ore (the input, 60).
    // Flow 1: 0 + 60 = 60 is not more than 60, so it goes on Iron Ore main belt 1.
    // Flow 2: 60 + 60 = 120 is more than 60, so a new main belt starts: Iron Ore main belt 2.
    // Each main belt: load 60, 1 Normal Miner with Use 60 / 60 = 1.
    [Fact]
    public void Build_IronIngot120Mk1_StartsASecondMainBelt()
    {
        // Arrange: the manifold, and 2 flows of 60 Iron Ingot on Mk.1
        var manifold = new Manifold(RealRecipes);
        var flows = Flows(TestItems.IronIngot, 60, 2, TestLevels.BeltMk1PipeMk1);

        // Act: build the main belts
        var belts = manifold.Build(flows, TestLevels.BeltMk1PipeMk1, NoPicks());

        // Assert: what must come out
        Assert.Equal(2, belts.Count);
        Assert.All(belts, belt => Assert.Equal(TestItems.IronOre, belt.Ore));
        var beltOne = Assert.Single(belts, belt => belt.Number == 1);
        var beltTwo = Assert.Single(belts, belt => belt.Number == 2);
        Assert.Equal(60, beltOne.PerMinute);
        Assert.Equal(60, beltTwo.PerMinute);
        Assert.Equal([new BeltFeed(0, 1, 60)], beltOne.Feeds);
        Assert.Equal([new BeltFeed(1, 1, 60)], beltTwo.Feeds);
        AssertMiner(NodeQuality.Normal, 1, 1.0, 60, Assert.Single(beltOne.Miners));
        AssertMiner(NodeQuality.Normal, 1, 1.0, 60, Assert.Single(beltTwo.Miners));
    }
//End of Second Main Belt Test

//This test is used to test that every main belt uses its own picks (the key is ore and number).
    // The same 2 Iron Ore main belts. Iron Ore main belt 2 gets the pick Impure, main belt 1 gets no pick.
    // Main belt 1: no pick, so 1 Normal Miner (Use 1).
    // Main belt 2: Impure = 30 is less than 60, add Normal: 30 + 60 = 90 is at least 60, so 2 Miners.
    // Use: 1 and (60 - 30) / 60 = 0.5. On the belt: 30 and 30.
    [Fact]
    public void Build_UsesThePicksOfEachMainBelt()
    {
        // Arrange: the manifold, 2 flows of 60 Iron Ingot on Mk.1, and an Impure pick for Iron Ore main belt 2
        var manifold = new Manifold(RealRecipes);
        var flows = Flows(TestItems.IronIngot, 60, 2, TestLevels.BeltMk1PipeMk1);
        Dictionary<(Item Ore, int Number), List<NodeQuality>> picks = new() { [(TestItems.IronOre, 2)] = [NodeQuality.Impure] };

        // Act: build the main belts
        var belts = manifold.Build(flows, TestLevels.BeltMk1PipeMk1, picks);

        // Assert: what must come out
        var beltOne = Assert.Single(belts, belt => belt.Number == 1);
        var beltTwo = Assert.Single(belts, belt => belt.Number == 2);
        AssertMiner(NodeQuality.Normal, 1, 1.0, 60, Assert.Single(beltOne.Miners));
        Assert.Equal(2, beltTwo.Miners.Count);
        AssertMiner(NodeQuality.Impure, 1, 1.0, 30, beltTwo.Miners[0]);
        AssertMiner(NodeQuality.Normal, 2, (60.0 - 30) / 60, 30, beltTwo.Miners[1]);
    }
//End of Picks Of Each Main Belt Test

//This test is used to test two inputs of the same ore in one flow: Spec example 10, 4 Rotor on Mk.1, Parallel flows.
    // Example 10 is from before the manifold (see its note in Spec.md). Here are its new Miner numbers.
    // 2 flows of 2 Rotor. The steps of one flow are 0 Rotor, 1 Iron Rod, 2 Iron Ingot, 3 Iron Ore (input, 10),
    // 4 Screw, 5 Iron Rod, 6 Iron Ingot, 7 Iron Ore (input, 12.5), so one flow has 2 inputs: 2 splitters.
    // Belt order: flow 1 step 3, flow 1 step 7, flow 2 step 3, flow 2 step 7.
    // Main belt load = 10 + 12.5 + 10 + 12.5 = 45, not more than 60: 1 main belt (3 splitters and the end of the belt).
    // 1 Normal Miner (60 is at least 45), Use 45 / 60 = 0.75. Before the manifold, example 10 had 4 Miners.
    [Fact]
    public void Build_Rotor4Mk1_TwoInputsInOneFlow()
    {
        // Arrange: the manifold, and 2 flows of 2 Rotor on Mk.1
        var manifold = new Manifold(RealRecipes);
        var flows = Flows(TestItems.Rotor, 2, 2, TestLevels.BeltMk1PipeMk1);

        // Act: build the main belts
        var belts = manifold.Build(flows, TestLevels.BeltMk1PipeMk1, NoPicks());

        // Assert: what must come out
        var belt = Assert.Single(belts);
        Assert.Equal(45, belt.PerMinute);
        Assert.Equal([new BeltFeed(0, 3, 10), new BeltFeed(0, 7, 12.5), new BeltFeed(1, 3, 10), new BeltFeed(1, 7, 12.5)], belt.Feeds);
        AssertMiner(NodeQuality.Normal, 1, 45.0 / 60, 45, Assert.Single(belt.Miners));
    }
//End of Two Inputs In One Flow Test

//This test is used to test two ores: every ore has its own main belt (Iron Ore and Coal never share one).
    // 2 flows of 30 Steel Ingot on Mk.1. Foundry: 45 Iron Ore + 45 Coal → 45 Steel Ingot.
    // One flow needs 30 * (45/45) = 30 Iron Ore (step 1) and 30 * (45/45) = 30 Coal (step 2).
    // Iron Ore main belt 1: 30 + 30 = 60. Coal main belt 1: 30 + 30 = 60. Each: 1 Normal Miner, Use 1.
    [Fact]
    public void Build_SteelIngot_EveryOreHasItsOwnMainBelt()
    {
        // Arrange: the manifold, and 2 flows of 30 Steel Ingot on Mk.1
        var manifold = new Manifold(RealRecipes);
        var flows = Flows(TestItems.SteelIngot, 30, 2, TestLevels.BeltMk1PipeMk1);

        // Act: build the main belts
        var belts = manifold.Build(flows, TestLevels.BeltMk1PipeMk1, NoPicks());

        // Assert: what must come out
        Assert.Equal(2, belts.Count);
        var ironOre = Assert.Single(belts, belt => belt.Ore == TestItems.IronOre);
        var coal = Assert.Single(belts, belt => belt.Ore == TestItems.Coal);
        Assert.Equal(1, ironOre.Number);
        Assert.Equal(1, coal.Number);
        Assert.Equal(60, ironOre.PerMinute);
        Assert.Equal(60, coal.PerMinute);
        Assert.Equal([new BeltFeed(0, 1, 30), new BeltFeed(1, 1, 30)], ironOre.Feeds);
        Assert.Equal([new BeltFeed(0, 2, 30), new BeltFeed(1, 2, 30)], coal.Feeds);
        AssertMiner(NodeQuality.Normal, 1, 1.0, 60, Assert.Single(ironOre.Miners));
        AssertMiner(NodeQuality.Normal, 1, 1.0, 60, Assert.Single(coal.Miners));
    }
//End of Two Ores Test

//This test is used to test that fluids do not change: an Oil Extractor is not a Miner, so no main belt.
    // 2 flows of 50 Plastic: the only raw material is Crude Oil from an Oil Extractor.
    // The expected result is no main belt at all.
    [Fact]
    public void Build_Plastic_FluidsHaveNoMainBelt()
    {
        // Arrange: the manifold, and 2 flows of 50 Plastic on Mk.1
        var manifold = new Manifold(RealRecipes);
        var flows = Flows(TestItems.Plastic, 50, 2, TestLevels.BeltMk1PipeMk1);

        // Act: build the main belts
        var belts = manifold.Build(flows, TestLevels.BeltMk1PipeMk1, NoPicks());

        // Assert: what must come out
        Assert.Empty(belts);
    }
//End of Fluids Test

//This test is used to test BeltFor: a fed Miner step gives back the main belt that feeds it.
    // TwoBelts: Iron Ore main belt 1 feeds step 1 of flow 2, Coal main belt 1 feeds step 2 of flow 1.
    // The expected result is that very belt from the list (Assert.Same: the same object, not a copy).
    [Fact]
    public void BeltFor_FedStep_ReturnsItsMainBelt()
    {
        // Arrange: two hand-made main belts
        var belts = TwoBelts();

        // Act: look for step 1 of flow 2, and step 2 of flow 1
        var forIronOre = Manifold.BeltFor(belts, 1, 1);
        var forCoal = Manifold.BeltFor(belts, 0, 2);

        // Assert: what must come out
        Assert.Same(belts[0], forIronOre);
        Assert.Same(belts[1], forCoal);
    }
//End of BeltFor Fed Step Test

//This test is used to test BeltFor when no main belt feeds the step: it gives back null.
    // Step 0 of flow 1 is not fed (for example the Steel Ingot step itself).
    // Step 2 of flow 2 is not fed either: the Coal belt only feeds step 2 of flow 1, so the flow must match too.
    // With no main belts at all (One flow only), nothing is fed.
    [Fact]
    public void BeltFor_StepNotFed_ReturnsNull()
    {
        // Arrange: two hand-made main belts
        var belts = TwoBelts();

        // Act and Assert: what must come out
        Assert.Null(Manifold.BeltFor(belts, 0, 0));
        Assert.Null(Manifold.BeltFor(belts, 1, 2));
        Assert.Null(Manifold.BeltFor([], 0, 1));
    }
//End of BeltFor Not Fed Test
}
