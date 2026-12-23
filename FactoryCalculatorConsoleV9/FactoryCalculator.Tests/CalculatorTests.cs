using FactoryCalculator.Core.Enums;
using FactoryCalculator.Core.Models;
using FactoryCalculator.Core.RecipeData;
using FactoryCalculator.Core.Calculation;
namespace FactoryCalculator.Tests;

public class CalculatorTests
{
    // Step has Inputs (a list: what this step needs per minute, one RecipeInput per input item) and OutputPerMinute (what it makes), Jiya's hand numbers.
    // An ore step has an empty Inputs list. Steps are compared with AssertSame.Steps, because a List inside a record is not compared by its content.
//This test is used to test the IronIngot when the user is requesting 120 Iron Ingots per minute.
    // The expected result is that the user will need 4 Smelters, 4 Miners and 120 Iron Ore per minute.
    [Fact]
    public void IronIngot120PerMinute_Needs4Smelters4MinersAnd120IronOre()
    {
        // Arrange: what goes in
        var item = TestItems.IronIngot;
        var perMinute = 120;
        // Recipes from my spec
        var recipes = TestRecipes.Load();

        // Act: run the calculation
        var calculator = new Calculator(recipes);
        var result = calculator.Calculate(item, perMinute);

        // Assert: what must come out
        List<Step> expectedSteps =
        [
            new Step(Item: TestItems.IronIngot, Machine: Machine.Smelter, MachineCount: 4, Inputs: [new RecipeInput(TestItems.IronOre, 120)], OutputPerMinute: 120),
            new Step(Item: TestItems.IronOre, Machine: Machine.Miner, MachineCount: 4, Inputs: [], OutputPerMinute: 120)
        ];
        List<RawMaterial> expectedRawMaterials =
        [
            new RawMaterial(Item: TestItems.IronOre, PerMinute: 120)
        ];

        AssertSame.Steps(expectedSteps, result.Steps);
        Assert.Equal(expectedRawMaterials, result.RawMaterials);
    }
//End of Iron Ingot Test

//This test is used to test the Cable Calculation when the user is requesting 130 Cables per minute.
    // The expected result is that the user will need 14 Constructors (5 for Cable, 9 for Wire), 5 Smelters, 5 Miners and 130 Copper Ore per minute.
    // Wire uses the wiki recipe: 15 Copper Ingot in, 30 Wire out per minute, so 260 Wire needs RoundUP(8.7) = 9 Constructors.
    [Fact]
    public void Cable130PerMinute_Needs14Constructors5Smelters5MinersAnd130CopperOre()
    {
        // Arrange: what goes in
        var item = TestItems.Cable;
        var perMinute = 130;
        // Recipes from my spec
        var recipes = TestRecipes.Load();

        // Act: run the calculation
        var calculator = new Calculator(recipes);
        var result = calculator.Calculate(item, perMinute);

        // Assert: what must come out
        List<Step> expectedSteps =
        [
            new Step(Item: TestItems.Cable, Machine: Machine.Constructor, MachineCount: 5, Inputs: [new RecipeInput(TestItems.Wire, 260)], OutputPerMinute: 130),
            new Step(Item: TestItems.Wire, Machine: Machine.Constructor, MachineCount: 9, Inputs: [new RecipeInput(TestItems.CopperIngot, 130)], OutputPerMinute: 260),
            new Step(Item: TestItems.CopperIngot, Machine: Machine.Smelter, MachineCount: 5, Inputs: [new RecipeInput(TestItems.CopperOre, 130)], OutputPerMinute: 130),
            new Step(Item: TestItems.CopperOre, Machine: Machine.Miner, MachineCount: 5, Inputs: [], OutputPerMinute: 130)
        ];
        List<RawMaterial> expectedRawMaterials =
        [
            new RawMaterial(Item: TestItems.CopperOre, PerMinute: 130)
        ];

        AssertSame.Steps(expectedSteps, result.Steps);
        Assert.Equal(expectedRawMaterials, result.RawMaterials);
    }
//End of Cable Test

//This test is used to test the IronPlate when the user is requesting 30 Iron Plates per minute.
    // The expected result is that the user will need 2 Constructors, 2 Smelters, 2 Miners and 45 Iron Ore per minute.
    [Fact]
    public void IronPlate30PerMinute_Needs2Constructors2Smelters2MinersAnd45IronOre()
    {
        // Arrange: what goes in
        var item = TestItems.IronPlate;
        var perMinute = 30;
        // Recipes from my spec
        var recipes = TestRecipes.Load();

        // Act: run the calculation
        var calculator = new Calculator(recipes);
        var result = calculator.Calculate(item, perMinute);

        // Assert: what must come out
        List<Step> expectedSteps =
        [
            new Step(Item: TestItems.IronPlate, Machine: Machine.Constructor, MachineCount: 2, Inputs: [new RecipeInput(TestItems.IronIngot, 45)], OutputPerMinute: 30),
            new Step(Item: TestItems.IronIngot, Machine: Machine.Smelter, MachineCount: 2, Inputs: [new RecipeInput(TestItems.IronOre, 45)], OutputPerMinute: 45),
            new Step(Item: TestItems.IronOre, Machine: Machine.Miner, MachineCount: 2, Inputs: [], OutputPerMinute: 45)
        ];
        List<RawMaterial> expectedRawMaterials =
        [
            new RawMaterial(Item: TestItems.IronOre, PerMinute: 45)
        ];

        AssertSame.Steps(expectedSteps, result.Steps);
        Assert.Equal(expectedRawMaterials, result.RawMaterials);
    }
//End of Iron Plate Test

//This test is used to test what happens when there is no recipe for the item the user is requesting.
    // The expected result is that Calculate throws an ArgumentException.
    [Fact]
    public void IronPlateWithEmptyRecipeList_ThrowsArgumentException()
    {
        // Arrange: what goes in
        var item = TestItems.IronPlate;
        var perMinute = 30;
        // No recipes at all
        var recipes = new List<Recipe>();

        // Act and Assert: the calculation must throw an ArgumentException
        Assert.Throws<ArgumentException>(() => new Calculator(recipes).Calculate(item, perMinute));
    }
//End of Empty Recipe List Test

//This test is used to test what happens when the user is requesting a raw ore directly, 50 Iron Ore per minute.
    // 50 is not a multiple of 30, so the machines are rounded up. The expected result is 2 Miners and 50 Iron Ore per minute.
    [Fact]
    public void IronOre50PerMinute_Needs2MinersAnd50IronOre()
    {
        // Arrange: what goes in
        var item = TestItems.IronOre;
        var perMinute = 50;
        // Recipes from my spec
        var recipes = TestRecipes.Load();

        // Act: run the calculation
        var calculator = new Calculator(recipes);
        var result = calculator.Calculate(item, perMinute);

        // Assert: what must come out
        List<Step> expectedSteps =
        [
            new Step(Item: TestItems.IronOre, Machine: Machine.Miner, MachineCount: 2, Inputs: [], OutputPerMinute: 50)
        ];
        List<RawMaterial> expectedRawMaterials =
        [
            new RawMaterial(Item: TestItems.IronOre, PerMinute: 50)
        ];

        AssertSame.Steps(expectedSteps, result.Steps);
        Assert.Equal(expectedRawMaterials, result.RawMaterials);
    }
//End of Iron Ore Test

//This test is used to test that the amounts are not rounded when the user is requesting 25 Iron Plates per minute (from my hand calculation).
    // The expected result is that the user will need 2 Constructors, 2 Smelters, 2 Miners and 37.5 Iron Ore per minute.
    [Fact]
    public void IronPlate25PerMinute_Needs2Constructors2Smelters2MinersAnd37_5IronOre()
    {
        // Arrange: what goes in
        var item = TestItems.IronPlate;
        var perMinute = 25;
        // Recipes from my spec
        var recipes = TestRecipes.Load();

        // Act: run the calculation
        var calculator = new Calculator(recipes);
        var result = calculator.Calculate(item, perMinute);

        // Assert: what must come out
        List<Step> expectedSteps =
        [
            new Step(Item: TestItems.IronPlate, Machine: Machine.Constructor, MachineCount: 2, Inputs: [new RecipeInput(TestItems.IronIngot, 37.5)], OutputPerMinute: 25),
            new Step(Item: TestItems.IronIngot, Machine: Machine.Smelter, MachineCount: 2, Inputs: [new RecipeInput(TestItems.IronOre, 37.5)], OutputPerMinute: 37.5),
            new Step(Item: TestItems.IronOre, Machine: Machine.Miner, MachineCount: 2, Inputs: [], OutputPerMinute: 37.5)
        ];
        List<RawMaterial> expectedRawMaterials =
        [
            new RawMaterial(Item: TestItems.IronOre, PerMinute: 37.5)
        ];

        AssertSame.Steps(expectedSteps, result.Steps);
        Assert.Equal(expectedRawMaterials, result.RawMaterials);
    }
//End of Iron Plate 25 Test

//This test is used to test a very small rate, when the user is requesting 1 Cable per minute (from my hand calculation).
    // Every step still needs at least 1 machine. The expected result is 2 Constructors, 1 Smelter, 1 Miner and 1 Copper Ore per minute.
    [Fact]
    public void Cable1PerMinute_Needs2Constructors1Smelter1MinerAnd1CopperOre()
    {
        // Arrange: what goes in
        var item = TestItems.Cable;
        var perMinute = 1;
        // Recipes from my spec
        var recipes = TestRecipes.Load();

        // Act: run the calculation
        var calculator = new Calculator(recipes);
        var result = calculator.Calculate(item, perMinute);

        // Assert: what must come out
        List<Step> expectedSteps =
        [
            new Step(Item: TestItems.Cable, Machine: Machine.Constructor, MachineCount: 1, Inputs: [new RecipeInput(TestItems.Wire, 2)], OutputPerMinute: 1),
            new Step(Item: TestItems.Wire, Machine: Machine.Constructor, MachineCount: 1, Inputs: [new RecipeInput(TestItems.CopperIngot, 1)], OutputPerMinute: 2),
            new Step(Item: TestItems.CopperIngot, Machine: Machine.Smelter, MachineCount: 1, Inputs: [new RecipeInput(TestItems.CopperOre, 1)], OutputPerMinute: 1),
            new Step(Item: TestItems.CopperOre, Machine: Machine.Miner, MachineCount: 1, Inputs: [], OutputPerMinute: 1)
        ];
        List<RawMaterial> expectedRawMaterials =
        [
            new RawMaterial(Item: TestItems.CopperOre, PerMinute: 1)
        ];

        AssertSame.Steps(expectedSteps, result.Steps);
        Assert.Equal(expectedRawMaterials, result.RawMaterials);
    }
//End of Cable 1 Test

//This test is used to test what happens when the user is requesting 0 or a negative amount of Iron Plates per minute.
    // My choice: Core refuses 0 or negative amounts. The expected result is that Calculate throws an ArgumentOutOfRangeException.
    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void IronPlateWithZeroOrNegativePerMinute_ThrowsArgumentOutOfRangeException(double perMinute)
    {
        // Arrange: what goes in (perMinute comes from InlineData)
        var item = TestItems.IronPlate;
        // Recipes from my spec
        var recipes = TestRecipes.Load();

        // Act and Assert: the calculation must throw an ArgumentOutOfRangeException
        Assert.Throws<ArgumentOutOfRangeException>(() => new Calculator(recipes).Calculate(item, perMinute));
    }
//End of Zero Or Negative Test

//This test is used to test the Rotor when the user is requesting 20 Rotors per minute (example 3 in my spec, wiki numbers).
    // Rotor has two inputs: Iron Rod and Screw. Rule A (spec line 16): the same item in two places gets its own steps and machines.
    // The steps come branch by branch: first the whole Iron Rod branch down to the ore, then the whole Screw branch.
    // The Iron Ore from both branches is one raw material with the total: 100 + 125 = 225.
    [Fact]
    public void Rotor20PerMinute_StepsBranchByBranchAnd225IronOre()
    {
        // Arrange: what goes in
        var item = TestItems.Rotor;
        var perMinute = 20;
        // Recipes from my spec
        var recipes = TestRecipes.Load();

        // Act: run the calculation
        var calculator = new Calculator(recipes);
        var result = calculator.Calculate(item, perMinute);

        // Assert: what must come out
        List<Step> expectedSteps =
        [
            new Step(Item: TestItems.Rotor, Machine: Machine.Assembler, MachineCount: 5, Inputs: [new RecipeInput(TestItems.IronRod, 100), new RecipeInput(TestItems.Screw, 500)], OutputPerMinute: 20),
            // Iron Rod branch
            new Step(Item: TestItems.IronRod, Machine: Machine.Constructor, MachineCount: 7, Inputs: [new RecipeInput(TestItems.IronIngot, 100)], OutputPerMinute: 100),
            new Step(Item: TestItems.IronIngot, Machine: Machine.Smelter, MachineCount: 4, Inputs: [new RecipeInput(TestItems.IronOre, 100)], OutputPerMinute: 100),
            new Step(Item: TestItems.IronOre, Machine: Machine.Miner, MachineCount: 4, Inputs: [], OutputPerMinute: 100),
            // Screw branch
            new Step(Item: TestItems.Screw, Machine: Machine.Constructor, MachineCount: 13, Inputs: [new RecipeInput(TestItems.IronRod, 125)], OutputPerMinute: 500),
            new Step(Item: TestItems.IronRod, Machine: Machine.Constructor, MachineCount: 9, Inputs: [new RecipeInput(TestItems.IronIngot, 125)], OutputPerMinute: 125),
            new Step(Item: TestItems.IronIngot, Machine: Machine.Smelter, MachineCount: 5, Inputs: [new RecipeInput(TestItems.IronOre, 125)], OutputPerMinute: 125),
            new Step(Item: TestItems.IronOre, Machine: Machine.Miner, MachineCount: 5, Inputs: [], OutputPerMinute: 125)
        ];
        List<RawMaterial> expectedRawMaterials =
        [
            new RawMaterial(Item: TestItems.IronOre, PerMinute: 225)
        ];

        AssertSame.Steps(expectedSteps, result.Steps);
        Assert.Equal(expectedRawMaterials, result.RawMaterials);
    }
//End of Rotor Test

//This test is used to test the machine totals of the Rotor example (the summary line of example 3 in my spec).
    // The expected result is 5 Assemblers, 29 Constructors (7 + 13 + 9), 9 Smelters (4 + 5) and 9 Miners (4 + 5).
    [Fact]
    public void Rotor20PerMinute_Totals5Assemblers29Constructors9Smelters9Miners()
    {
        // Arrange: what goes in
        var recipes = TestRecipes.Load();
        var result = new Calculator(recipes).Calculate(TestItems.Rotor, 20);

        // Act: add up the machines per type
        var totals = MachineTotals.ByType(result);

        // Assert: what must come out
        Dictionary<Machine, int> expected = new()
        {
            [Machine.Assembler] = 5,
            [Machine.Constructor] = 29,
            [Machine.Smelter] = 9,
            [Machine.Miner] = 9
        };
        Assert.Equal(expected, totals);
    }
//End of Rotor Totals Test

//This test is used to test a recipe where BOTH inputs are ores (new in week 5: Steel Ingot from the wiki).
    // 45 Steel Ingot per minute is exactly what one Foundry makes, so the ores are the wiki numbers: 45 Iron Ore and 45 Coal.
    // The expected result is the steps Steel Ingot, Iron Ore, Coal (recipe order) and two raw materials.
    [Fact]
    public void SteelIngot45PerMinute_NeedsIronOreAndCoal()
    {
        // Arrange: what goes in
        var recipes = TestRecipes.Load();

        // Act: run the calculation
        var result = new Calculator(recipes).Calculate(TestItems.SteelIngot, 45);

        // Assert: what must come out
        List<Item> expectedStepItems = [TestItems.SteelIngot, TestItems.IronOre, TestItems.Coal];
        Assert.Equal(expectedStepItems, result.Steps.Select(step => step.Item).ToList());
        Assert.Equal(Machine.Foundry, result.Steps[0].Machine);
        Assert.Equal(1, result.Steps[0].MachineCount);
        List<RawMaterial> expectedRawMaterials =
        [
            new RawMaterial(Item: TestItems.IronOre, PerMinute: 45),
            new RawMaterial(Item: TestItems.Coal, PerMinute: 45)
        ];
        Assert.Equal(expectedRawMaterials, result.RawMaterials);
    }
//End of Steel Ingot Test

//This test is used to test that every item in the real file can be calculated, even the deepest tree (Magnetic Field Generator).
    // No new numbers here: it only checks that Calculate does not crash, makes at least one step and ends at raw materials.
    [Fact]
    public void EveryItem_CanBeCalculated()
    {
        // Arrange: the real recipes and every item
        var recipes = TestRecipes.Load();
        var calculator = new Calculator(recipes);
        // Week 6 (#24): also Heavy Oil Residue, made by the Refinery (Plastic then goes into the Container)
        var allItems = TestItems.All;

        foreach (var item in allItems)
        {
            // Act: run the calculation
            var result = calculator.Calculate(item, 10);

            // Assert: what must come out
            Assert.Equal(item, result.Steps[0].Item);
            Assert.NotEmpty(result.RawMaterials);
        }
    }
//End of Every Item Test

//This test is used to test Spec example 7: 50 Plastic per minute, a recipe with a by-product (new in week 6, #24).
    // From Spec example 7: 3 Refinery, 2 Oil Extractor, 75 m³ Crude Oil, and 25 m³ Heavy Oil Residue as a by-product.
    // The by-product follows the wanted amount (50), not the rounded machines (Spec.md). It is only shown, never used.
    [Fact]
    public void Plastic50PerMinute_Needs3Refineries2OilExtractorsAndMakes25HeavyOilResidue()
    {
        // Arrange: what goes in
        var item = TestItems.Plastic;
        var perMinute = 50;
        var recipes = TestRecipes.Load();

        // Act: run the calculation
        var result = new Calculator(recipes).Calculate(item, perMinute);

        // Assert: what must come out
        List<Step> expectedSteps =
        [
            new Step(Item: TestItems.Plastic, Machine: Machine.Refinery, MachineCount: 3, Inputs: [new RecipeInput(TestItems.CrudeOil, 75)], OutputPerMinute: 50)
            {
                ByProducts = [new RecipeOutput(TestItems.HeavyOilResidue, 25)]
            },
            new Step(Item: TestItems.CrudeOil, Machine: Machine.OilExtractor, MachineCount: 2, Inputs: [], OutputPerMinute: 75)
        ];
        List<RawMaterial> expectedRawMaterials =
        [
            new RawMaterial(Item: TestItems.CrudeOil, PerMinute: 75)
        ];
        List<RecipeOutput> expectedByProducts =
        [
            new RecipeOutput(TestItems.HeavyOilResidue, 25)
        ];
        AssertSame.Steps(expectedSteps, result.Steps);
        Assert.Equal(expectedRawMaterials, result.RawMaterials);
        Assert.Equal(expectedByProducts, result.ByProducts);
    }
//End of Plastic Test

//This test is used to test that recipes with one output make no by-products (new in week 6, #24).
    // Spec example 3 (20 Rotor) has the longest tree. The expected result is an empty by-product list
    // in the result and in every step, so the old examples do not change.
    [Fact]
    public void Rotor20PerMinute_HasNoByProducts()
    {
        // Arrange and Act: run the calculation
        var result = new Calculator(TestRecipes.Load()).Calculate(TestItems.Rotor, 20);

        // Assert: what must come out
        Assert.Empty(result.ByProducts);
        Assert.All(result.Steps, step => Assert.Empty(step.ByProducts));
    }
//End of No By-products Test

//This test is used to test asking for the OTHER output of the Plastic recipe: Heavy Oil Residue (new in week 6, #24).
    // Patrizio (#24 comment): the recipe does not mark a main output. The item the user asks for is the main one,
    // so now Heavy Oil Residue is made by the Refinery and Plastic is the by-product that goes into the Container.
    // Only the shape is checked here, no numbers (there is no hand example for this in Spec.md).
    [Fact]
    public void HeavyOilResidue_MadeByRefinery_PlasticIsTheByProduct()
    {
        // Arrange: the real recipes
        var calculator = new Calculator(TestRecipes.Load());

        // Act: ask for Heavy Oil Residue
        var result = calculator.Calculate(TestItems.HeavyOilResidue, 10);

        // Assert: the Refinery makes it, from Crude Oil, and Plastic is its by-product
        Assert.Equal(2, result.Steps.Count);
        var refinery = result.Steps[0];
        Assert.Equal(TestItems.HeavyOilResidue, refinery.Item);
        Assert.Equal(Machine.Refinery, refinery.Machine);
        Assert.Equal(TestItems.CrudeOil, Assert.Single(refinery.Inputs).Item);
        Assert.Equal(TestItems.Plastic, Assert.Single(refinery.ByProducts).Item);

        // the Oil Extractor makes the Crude Oil and has no by-products
        var extractor = result.Steps[1];
        Assert.Equal(TestItems.CrudeOil, extractor.Item);
        Assert.Equal(Machine.OilExtractor, extractor.Machine);
        Assert.Empty(extractor.ByProducts);

        // in the totals: Crude Oil is the raw material, Plastic the by-product
        Assert.Equal(TestItems.CrudeOil, Assert.Single(result.RawMaterials).Item);
        Assert.Equal(TestItems.Plastic, Assert.Single(result.ByProducts).Item);
    }
//End of Other Output Test

    // Week 6 (#27, tests by Claude): node quality. Spec.md: Impure 1x, Normal 2x, Pure 4x the JSON rate,
    // Impure when the user picks nothing, each Miner / Oil Extractor / Resource Well Extractor step has its own quality,
    // all other machines keep their numbers. The key of qualities is the place of the step in result.Steps.
    // Numbers only come from Jiya's hand example 8. The other tests check the quality or compare with no quality.

//This test is used to test hand example 8 in Spec.md: 60 Iron Ingot per minute with the Miner on Normal.
    // The expected result is 2 Smelters, 1 Miner on Normal and 60 Iron Ore per minute.
    [Fact]
    public void Quality_IronIngot60PerMinute_MinerOnNormal_Needs2Smelters1MinerAnd60IronOre()
    {
        // Arrange: what goes in. Step 0 is the Smelter, step 1 is the Miner.
        var item = TestItems.IronIngot;
        var perMinute = 60;
        var qualities = new Dictionary<int, NodeQuality> { [1] = NodeQuality.Normal };
        var calculator = new Calculator(TestRecipes.Load());

        // Act: run the calculation
        var result = calculator.Calculate(item, perMinute, qualities);

        // Assert: what must come out
        List<Step> expectedSteps =
        [
            new Step(Item: TestItems.IronIngot, Machine: Machine.Smelter, MachineCount: 2, Inputs: [new RecipeInput(TestItems.IronOre, 60)], OutputPerMinute: 60),
            new Step(Item: TestItems.IronOre, Machine: Machine.Miner, MachineCount: 1, Inputs: [], OutputPerMinute: 60)
        ];
        List<RawMaterial> expectedRawMaterials =
        [
            new RawMaterial(Item: TestItems.IronOre, PerMinute: 60)
        ];

        AssertSame.Steps(expectedSteps, result.Steps);
        Assert.Equal(expectedRawMaterials, result.RawMaterials);
        Assert.Null(result.Steps[0].Quality);
        Assert.Equal(NodeQuality.Normal, result.Steps[1].Quality);
    }
//End of Hand Example 8 Test

//This test is used to test the default when the user picks nothing (no qualities, or an empty one).
    // The expected result is the Miner step is Impure and the numbers are the same as hand example 1 (4 Miners).
    [Fact]
    public void Quality_NoPick_MinerIsImpure()
    {
        // Arrange: the real recipes
        var calculator = new Calculator(TestRecipes.Load());

        // Act: once without qualities, once with an empty one
        var noQualities = calculator.Calculate(TestItems.IronIngot, 120);
        var emptyQualities = calculator.Calculate(TestItems.IronIngot, 120, new Dictionary<int, NodeQuality>());

        // Assert: both are Impure, with 4 Miners like hand example 1
        Assert.Equal(NodeQuality.Impure, noQualities.Steps[1].Quality);
        Assert.Equal(4, noQualities.Steps[1].MachineCount);
        Assert.Equal(NodeQuality.Impure, emptyQualities.Steps[1].Quality);
        Assert.Equal(4, emptyQualities.Steps[1].MachineCount);
    }
//End of No Pick Test

//This test is used to test that two Miner steps can have different qualities.
    // Steel Ingot: step 0 is the Foundry, step 1 the Iron Ore Miner, step 2 the Coal Miner.
    // The expected result is each Miner step gets its own quality, the Foundry has none.
    [Fact]
    public void Quality_TwoMinerSteps_EachGetsItsOwnQuality()
    {
        // Arrange: Pure for the Iron Ore Miner, Normal for the Coal Miner
        var qualities = new Dictionary<int, NodeQuality> { [1] = NodeQuality.Pure, [2] = NodeQuality.Normal };
        var calculator = new Calculator(TestRecipes.Load());

        // Act: run the calculation
        var result = calculator.Calculate(TestItems.SteelIngot, 45, qualities);

        // Assert: what must come out
        Assert.Equal(Machine.Foundry, result.Steps[0].Machine);
        Assert.Null(result.Steps[0].Quality);
        Assert.Equal(TestItems.IronOre, result.Steps[1].Item);
        Assert.Equal(NodeQuality.Pure, result.Steps[1].Quality);
        Assert.Equal(TestItems.Coal, result.Steps[2].Item);
        Assert.Equal(NodeQuality.Normal, result.Steps[2].Quality);
    }
//End of Two Miner Steps Test

//This test is used to test that only the node machines change (Spec.md).
    // The expected result is the Foundry step and the raw materials are the same as with no quality at all.
    [Fact]
    public void Quality_PureMiners_OtherMachinesAndRawMaterialsDoNotChange()
    {
        // Arrange: both Miners on Pure
        var qualities = new Dictionary<int, NodeQuality> { [1] = NodeQuality.Pure, [2] = NodeQuality.Pure };
        var calculator = new Calculator(TestRecipes.Load());

        // Act: once with qualities, once without
        var withQuality = calculator.Calculate(TestItems.SteelIngot, 45, qualities);
        var withoutQuality = calculator.Calculate(TestItems.SteelIngot, 45);

        // Assert: the Foundry and the raw materials are the same
        AssertSame.Step(withoutQuality.Steps[0], withQuality.Steps[0]);
        Assert.Equal(withoutQuality.RawMaterials, withQuality.RawMaterials);
    }
//End of Other Machines Test

//This test is used to test a quality picked for a step that has no node.
    // The expected result is it is ignored: the Smelter has no quality and keeps its number.
    [Fact]
    public void Quality_PickForSmelter_IsIgnored()
    {
        // Arrange: step 0 is the Smelter
        var qualities = new Dictionary<int, NodeQuality> { [0] = NodeQuality.Pure };
        var calculator = new Calculator(TestRecipes.Load());

        // Act: run the calculation
        var result = calculator.Calculate(TestItems.IronIngot, 120, qualities);

        // Assert: the Smelter has no quality and still 4 machines (hand example 1)
        Assert.Null(result.Steps[0].Quality);
        Assert.Equal(4, result.Steps[0].MachineCount);
    }
//End of Ignored Pick Test

//This test is used to test the Oil Extractor and the Resource Well Extractor.
    // The expected result is they get the quality the user picked, like a Miner.
    [Theory]
    [InlineData(nameof(TestItems.CrudeOil), Machine.OilExtractor)]
    [InlineData(nameof(TestItems.NitrogenGas), Machine.ResourceWellExtractor)]
    public void Quality_FluidExtractor_GetsThePickedQuality(string itemName, Machine machine)
    {
        // Arrange: the items from their names (an attribute can only hold text)
        var item = TestItems.Get(itemName);

        // Arrange: step 0 is the extractor itself
        var qualities = new Dictionary<int, NodeQuality> { [0] = NodeQuality.Pure };
        var calculator = new Calculator(TestRecipes.Load());

        // Act: run the calculation
        var result = calculator.Calculate(item, 60, qualities);

        // Assert: what must come out
        Assert.Equal(machine, result.Steps[0].Machine);
        Assert.Equal(NodeQuality.Pure, result.Steps[0].Quality);
    }
//End of Fluid Extractor Test

//This test is used to test machines that need nothing but do not stand on a node.
    // Sulfuric Acid: step 0 is the Refinery, step 1 the Sulfur Miner, step 2 the Water Extractor.
    // Excited Photonic Matter: step 0 is the Converter.
    // The expected result is the Water Extractor and the Converter have no quality.
    [Fact]
    public void Quality_WaterExtractorAndConverter_HaveNoQuality()
    {
        // Arrange: the real recipes
        var calculator = new Calculator(TestRecipes.Load());

        // Act: run both calculations
        var sulfuricAcid = calculator.Calculate(TestItems.SulfuricAcid, 50);
        var photonicMatter = calculator.Calculate(TestItems.ExcitedPhotonicMatter, 200);

        // Assert: what must come out
        Assert.Equal(Machine.WaterExtractor, sulfuricAcid.Steps[2].Machine);
        Assert.Null(sulfuricAcid.Steps[2].Quality);
        Assert.Equal(Machine.Converter, photonicMatter.Steps[0].Machine);
        Assert.Null(photonicMatter.Steps[0].Quality);
    }
//End of No Node Test

    // Week 7 (#33, tests by Claude, Jiya writes the Machine cap in Calculate):
    //   Calculate(item, perMinute, qualities, levels). levels null = no belt limit.
    //   Week 8 (belt and pipe split): levels is a LineLevels (belt and pipe), see TestLevels.cs.
    //   Step.SpeedFactor: 1.0, or smaller when one machine has to run slower so no port is over its line speed.
    //   Machine Output = recipe output * quality multiplier * Speed factor, Needed and By-product do not change.
    // No hand numbers here: these tests check the rules of Spec.md (see BeltCheck.cs).
    // The tests with your numbers (hand example 9, 4 Rotor on Mk.1) come later.

//This test is used to test that no belt level changes nothing (levels null = no belt limit).
    // The expected result is every step has Speed factor 1, also a Pure Miner that makes 120.
    [Fact]
    public void Cap_NoLevel_EverySpeedFactorIs1()
    {
        // Arrange: the real recipes, a Pure Miner for the Iron Ore
        var calculator = new Calculator(TestRecipes.Load());
        var pure = new Dictionary<int, NodeQuality> { [0] = NodeQuality.Pure };

        // Act: run both calculations with no level
        var rotor = calculator.Calculate(TestItems.Rotor, 20);
        var ironOre = calculator.Calculate(TestItems.IronOre, 120, pure);

        // Assert: what must come out
        Assert.All(rotor.Steps, step => Assert.Equal(1.0, step.SpeedFactor));
        Assert.All(ironOre.Steps, step => Assert.Equal(1.0, step.SpeedFactor));
    }
//End of No Level Cap Test

//This test is used to test a level where no port is over (Mk.6 is 1200/min, 120 Iron Ingot is far under it).
    // The expected result is the same steps as with no level, and every Speed factor is 1.
    [Fact]
    public void Cap_Mk6IronIngot120_SameStepsAsNoLevel()
    {
        // Arrange: the real recipes
        var calculator = new Calculator(TestRecipes.Load());

        // Act: once on Mk.6, once with no level
        var withLevel = calculator.Calculate(TestItems.IronIngot, 120, null, TestLevels.BeltMk6PipeMk2);
        var withoutLevel = calculator.Calculate(TestItems.IronIngot, 120);

        // Assert: what must come out
        AssertSame.Steps(withoutLevel.Steps, withLevel.Steps);
        Assert.All(withLevel.Steps, step => Assert.Equal(1.0, step.SpeedFactor));
    }
//End of Nothing Over Test

//This test is used to test that the level only changes the machines (Spec.md).
    // The expected result is every step has the same item, output, Needed inputs and by-products as with no level,
    // and the raw materials and by-products of the whole calculation are the same.
    [Theory]
    [InlineData(nameof(TestItems.Rotor), 20)]
    [InlineData(nameof(TestItems.Plastic), 50)]
    [InlineData(nameof(TestItems.IronIngot), 120)]
    public void Cap_Mk1_NeededRawMaterialsAndByProductsDoNotChange(string itemName, double perMinute)
    {
        // Arrange: the item from its name (an attribute can only hold text)
        var item = TestItems.Get(itemName);
        var calculator = new Calculator(TestRecipes.Load());

        // Act: once on Mk.1, once with no level
        var withLevel = calculator.Calculate(item, perMinute, null, TestLevels.BeltMk1PipeMk1);
        var withoutLevel = calculator.Calculate(item, perMinute);

        // Assert: what must come out
        Assert.Equal(withoutLevel.Steps.Count, withLevel.Steps.Count);
        for (int i = 0; i < withoutLevel.Steps.Count; i++)
        {
            Assert.Equal(withoutLevel.Steps[i].Item, withLevel.Steps[i].Item);
            Assert.Equal(withoutLevel.Steps[i].OutputPerMinute, withLevel.Steps[i].OutputPerMinute);
            Assert.Equal(withoutLevel.Steps[i].Inputs, withLevel.Steps[i].Inputs);
            Assert.Equal(withoutLevel.Steps[i].ByProducts, withLevel.Steps[i].ByProducts);
        }
        Assert.Equal(withoutLevel.RawMaterials, withLevel.RawMaterials);
        Assert.Equal(withoutLevel.ByProducts, withLevel.ByProducts);
    }
//End of Only Machines Change Test

//This test is used to test a Miner that makes more than one belt carries: a Pure Miner on Mk.1.
    // The expected result is a Speed factor under 1 (the Miner runs slower), and not fewer Miners than with no level.
    [Fact]
    public void Cap_PureMinerOnMk1_SpeedFactorUnder1()
    {
        // Arrange: the real recipes, a Pure Miner for the Iron Ore
        var calculator = new Calculator(TestRecipes.Load());
        var pure = new Dictionary<int, NodeQuality> { [0] = NodeQuality.Pure };

        // Act: once on Mk.1, once with no level
        var withLevel = calculator.Calculate(TestItems.IronOre, 120, pure, TestLevels.BeltMk1PipeMk1);
        var withoutLevel = calculator.Calculate(TestItems.IronOre, 120, pure);

        // Assert: what must come out
        Assert.True(withLevel.Steps[0].SpeedFactor < 1.0);
        Assert.True(withLevel.Steps[0].SpeedFactor > 0.0);
        Assert.True(withLevel.Steps[0].MachineCount >= withoutLevel.Steps[0].MachineCount);
    }
//End of Pure Miner Cap Test

//This test is used to test the Machine cap for every item in the file on Mk.1 (Spec.md, Machine cap).
    // The expected result for every step:
    //   - the Speed factor is above 0 and at most 1
    //   - no port of one machine (input, output, by-product) is over its line speed
    //   - the Speed factor is not smaller than needed: it is 1, or one port is exactly at its line speed
    [Fact]
    public void Cap_EveryItemOnMk1_NoPortOfOneMachineIsOver()
    {
        // Arrange: the real recipes
        var calculator = new Calculator(TestRecipes.Load());

        foreach (var item in TestItems.All)
        {
            // Act: run the calculation on Mk.1
            var result = calculator.Calculate(item, 10, null, TestLevels.BeltMk1PipeMk1);

            // Assert: what must come out
            foreach (var step in result.Steps)
            {
                Assert.True(step.SpeedFactor > 0.0 && step.SpeedFactor <= 1.0, $"{step.Item.Name}: Speed factor {step.SpeedFactor}");
                var ports = BeltCheck.PortsOfOneMachine(step);
                foreach (var port in ports)
                {
                    Assert.True(port.PerMinute <= LineSpeeds.For(port.Item, TestLevels.BeltMk1PipeMk1) + BeltCheck.Tiny,
                        $"{step.Item.Name}: one machine moves {port.PerMinute}/min {port.Item.Name}");
                }
                bool onePortIsFull = ports.Any(port => Math.Abs(port.PerMinute - LineSpeeds.For(port.Item, TestLevels.BeltMk1PipeMk1)) < BeltCheck.Tiny);
                Assert.True(step.SpeedFactor == 1.0 || onePortIsFull, $"{step.Item.Name}: Speed factor {step.SpeedFactor} is smaller than needed");
            }
        }
    }
//End of Every Item Cap Test

//This test is used to test that the Machines formula uses the capped Machine Output, for every item on Mk.1.
    // Machines = roundUP(wanted / Machine Output), so the machines are just enough:
    // The expected result is MachineCount machines make the output, one machine less does not.
    [Fact]
    public void Cap_EveryItemOnMk1_MachinesUseTheCappedOutput()
    {
        // Arrange: the real recipes
        var calculator = new Calculator(TestRecipes.Load());

        foreach (var item in TestItems.All)
        {
            // Act: run the calculation on Mk.1
            var result = calculator.Calculate(item, 10, null, TestLevels.BeltMk1PipeMk1);

            // Assert: what must come out
            foreach (var step in result.Steps)
            {
                var oneMachine = BeltCheck.CappedMachineOutput(step);
                Assert.True(step.MachineCount * oneMachine >= step.OutputPerMinute - BeltCheck.Tiny,
                    $"{step.Item.Name}: {step.MachineCount} machines are not enough");
                Assert.True((step.MachineCount - 1) * oneMachine < step.OutputPerMinute + BeltCheck.Tiny,
                    $"{step.Item.Name}: {step.MachineCount} machines are too many");
            }
        }
    }
//End of Capped Machines Test

//This test is used to test hand example 9 in the Calculator: 2.4 Rotor per minute on Mk.1.
    // Week 8 (#40): example 9 is an old example in Spec.md now, but its numbers are still right for the Calculator.
    // From Spec example 9 (Machine cap): one Assembler moves 100 Screws per minute, Mk.1 carries 60,
    // so its Speed factor is min(1, 60/20, 60/100, 60/4) = 0.6 and one Assembler makes 2.4 Rotor.
    // The expected result is the steps of example 9: 1 Assembler, 1 + 2 + 1 Constructors, 2 Smelters, 2 Miners, 27 Iron Ore.
    [Fact]
    public void Rotor2_4Mk1_AssemblerSpeedFactor0_6AndExample9Steps()
    {
        // Arrange: the real recipes
        var calculator = new Calculator(TestRecipes.Load());

        // Act: run the calculation on Mk.1
        var result = calculator.Calculate(TestItems.Rotor, 2.4, null, TestLevels.BeltMk1PipeMk1);

        // Assert: what must come out
        List<Step> expectedSteps =
        [
            new Step(Item: TestItems.Rotor, Machine: Machine.Assembler, MachineCount: 1, Inputs: [new RecipeInput(TestItems.IronRod, 12), new RecipeInput(TestItems.Screw, 60)], OutputPerMinute: 2.4),
            // Iron Rod branch
            new Step(Item: TestItems.IronRod, Machine: Machine.Constructor, MachineCount: 1, Inputs: [new RecipeInput(TestItems.IronIngot, 12)], OutputPerMinute: 12),
            new Step(Item: TestItems.IronIngot, Machine: Machine.Smelter, MachineCount: 1, Inputs: [new RecipeInput(TestItems.IronOre, 12)], OutputPerMinute: 12),
            new Step(Item: TestItems.IronOre, Machine: Machine.Miner, MachineCount: 1, Inputs: [], OutputPerMinute: 12),
            // Screw branch
            new Step(Item: TestItems.Screw, Machine: Machine.Constructor, MachineCount: 2, Inputs: [new RecipeInput(TestItems.IronRod, 15)], OutputPerMinute: 60),
            new Step(Item: TestItems.IronRod, Machine: Machine.Constructor, MachineCount: 1, Inputs: [new RecipeInput(TestItems.IronIngot, 15)], OutputPerMinute: 15),
            new Step(Item: TestItems.IronIngot, Machine: Machine.Smelter, MachineCount: 1, Inputs: [new RecipeInput(TestItems.IronOre, 15)], OutputPerMinute: 15),
            new Step(Item: TestItems.IronOre, Machine: Machine.Miner, MachineCount: 1, Inputs: [], OutputPerMinute: 15)
        ];
        AssertSame.Steps(expectedSteps, result.Steps);
        Assert.Equal(0.6, result.Steps[0].SpeedFactor);
        Assert.All(result.Steps.Skip(1), step => Assert.Equal(1.0, step.SpeedFactor));
        Assert.Equal([new RawMaterial(TestItems.IronOre, 27)], result.RawMaterials);
    }
//End of Hand Example 9 Calculator Test

    // ===== Miner level (tests drafted by Sol 6.1, placed by Claude) =====

//This test is used to test Calculate with Miner Mk2.
    // The expected result is 4 Smelters, 1 Normal Miner and 120 Iron Ore.
    // recipes.json: Smelter 30/min; Normal Mk2 Miner 30 * 2 * 2 = 120/min.
    // Mk6 carries 1200/min, so neither machine is capped.
    [Fact]
    public void MinerLevel_Calculate_Mk2_UsesLevelAndQuality()
    {
        // Arrange
        var calculator = new Calculator(TestRecipes.Load());
        var qualities = new Dictionary<int, NodeQuality> { [1] = NodeQuality.Normal };
        var levels = new LineLevels(BeltLevel.Mk6, PipeLevel.Mk2, MinerLevel.Mk2);

        // Act
        var result = calculator.Calculate(TestItems.IronIngot, 120, qualities, levels);

        // Assert
        AssertSame.Steps(
        [
            new Step(TestItems.IronIngot, Machine.Smelter, 4,
                [new RecipeInput(TestItems.IronOre, 120)], 120),
            new Step(TestItems.IronOre, Machine.Miner, 1, [], 120)
        ], result.Steps);
        Assert.Equal(NodeQuality.Normal, result.Steps[1].Quality);
        Assert.All(result.Steps, step => Assert.Equal(1.0, step.SpeedFactor));
        Assert.Equal(new RawMaterial(TestItems.IronOre, 120), Assert.Single(result.RawMaterials));
    }
//End of Calculate Miner Level Test

//This test is used to test Calculate when LineLevels leaves out the Miner level.
    // The expected result is the same steps as explicit Mk1, including 4 Impure Miners.
    // recipes.json: 120 Ore / 30 = 4 Miners; 120 Ingots / 30 = 4 Smelters.
    [Fact]
    public void MinerLevel_Calculate_OmittedLevel_KeepsMk1Results()
    {
        // Arrange
        var calculator = new Calculator(TestRecipes.Load());
        var omitted = new LineLevels(BeltLevel.Mk6, PipeLevel.Mk2);
        var explicitMk1 = new LineLevels(BeltLevel.Mk6, PipeLevel.Mk2, MinerLevel.Mk1);

        // Act
        var result = calculator.Calculate(TestItems.IronIngot, 120, null, omitted);
        var expected = calculator.Calculate(TestItems.IronIngot, 120, null, explicitMk1);

        // Assert
        AssertSame.Steps(expected.Steps, result.Steps);
        Assert.Equal(4, result.Steps.Single(step => step.Machine == Machine.Miner).MachineCount);
        Assert.Equal(expected.RawMaterials, result.RawMaterials);
        Assert.Equal(expected.ByProducts, result.ByProducts);
        Assert.Equal(expected.Steps.Select(step => (step.Quality, step.SpeedFactor)),
            result.Steps.Select(step => (step.Quality, step.SpeedFactor)));
    }
//End of Calculate Default Miner Level Test
}
