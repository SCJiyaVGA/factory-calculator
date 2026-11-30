// These tests were written by Claude as the "teammate", before the code exists (week 5, page layout).
// Jiya writes FlowTree.Build to make them pass:
//   a record in Core (namespace FactoryCalculator.Core.Models):
//     FlowNode(Step Step, List<FlowNode> Inputs)
//     One step, plus one child node per recipe input, in recipe order. An ore has an empty Inputs list.
//   a public static class in Core (namespace FactoryCalculator.Core.Calculation) with
//     FlowNode Build(CalculationResult result)
//     The root is the item the user asked for (the first step from Calculator.Calculate).
// Why: the page draws two flows next to each other for a machine with two inputs.
// A flat list of steps can not tell the page which step feeds which, a tree can.
//
// Numbers: all from the Spec examples (example 2: Cable, example 3: Rotor).
// The tests use the real Calculator, because the page gives Build what the Calculator gives back.
using FactoryCalculator.Core.Calculation;
using FactoryCalculator.Core.Enums;
using FactoryCalculator.Core.Models;
using FactoryCalculator.Core.RecipeData;

namespace FactoryCalculator.Tests;

public class FlowTreeTests
{
    // Runs the Calculator with the recipes from the Spec.
    private static CalculationResult Calculate(Item item, double perMinute) => new Calculator(TestRecipes.Load()).Calculate(item, perMinute);

//This test is used to test that the root of the tree is the item the user asked for, 20 Rotors per minute.
    // From Spec example 3: 5 Assemblers make 20 Rotor.
    // The expected result is a root step of Rotor, Assembler, 5 machines, 20/min.
    [Fact]
    public void Build_Rotor20PerMinute_RootIsRotor()
    {
        // Arrange: what goes in
        var result = Calculate(TestItems.Rotor, 20);

        // Act: make the tree
        var root = FlowTree.Build(result);

        // Assert: what must come out
        Assert.Equal(TestItems.Rotor, root.Step.Item);
        Assert.Equal(Machine.Assembler, root.Step.Machine);
        Assert.Equal(5, root.Step.MachineCount);
        Assert.Equal(20, root.Step.OutputPerMinute);
    }
//End of Root Test

//This test is used to test that a machine with two inputs gets two children, in recipe order, 20 Rotors per minute.
    // From Spec example 3: the Rotor needs 100 Iron Rod and 500 Screw.
    // The expected result is 2 children: Iron Rod 100/min first (left), then Screw 500/min (right).
    [Fact]
    public void Build_Rotor20PerMinute_RootHasTwoInputsInRecipeOrder()
    {
        // Arrange: what goes in
        var result = Calculate(TestItems.Rotor, 20);

        // Act: make the tree
        var root = FlowTree.Build(result);

        // Assert: what must come out
        Assert.Equal(2, root.Inputs.Count);
        Assert.Equal(TestItems.IronRod, root.Inputs[0].Step.Item);
        Assert.Equal(100, root.Inputs[0].Step.OutputPerMinute);
        Assert.Equal(TestItems.Screw, root.Inputs[1].Step.Item);
        Assert.Equal(500, root.Inputs[1].Step.OutputPerMinute);
    }
//End of Two Inputs Test

//This test is used to test the whole Iron Rod flow of 20 Rotors per minute, from the Iron Rod down to the ore.
    // From Spec example 3: 7 Constructors (Iron Rod 100), 4 Smelters (Iron Ingot 100), 4 Miners (Iron Ore 100).
    // The expected result is a chain Iron Rod -> Iron Ingot -> Iron Ore, and the ore has no inputs.
    [Fact]
    public void Build_Rotor20PerMinute_IronRodFlowGoesDownToOre()
    {
        // Arrange: what goes in
        var result = Calculate(TestItems.Rotor, 20);

        // Act: make the tree
        var ironRod = FlowTree.Build(result).Inputs[0];

        // Assert: what must come out
        Assert.Equal(7, ironRod.Step.MachineCount);
        var ironIngot = Assert.Single(ironRod.Inputs);
        Assert.Equal(TestItems.IronIngot, ironIngot.Step.Item);
        Assert.Equal(4, ironIngot.Step.MachineCount);
        var ironOre = Assert.Single(ironIngot.Inputs);
        Assert.Equal(TestItems.IronOre, ironOre.Step.Item);
        Assert.Equal(4, ironOre.Step.MachineCount);
        Assert.Empty(ironOre.Inputs);
    }
//End of Iron Rod Flow Test

//This test is used to test the whole Screw flow of 20 Rotors per minute (it has its own Iron Rod, Spec rule: each place gets its own machine).
    // From Spec example 3: 13 Constructors (Screw 500), 9 Constructors (Iron Rod 125), 5 Smelters (Iron Ingot 125), 5 Miners (Iron Ore 125).
    // The expected result is a chain Screw -> Iron Rod -> Iron Ingot -> Iron Ore, and the ore has no inputs.
    [Fact]
    public void Build_Rotor20PerMinute_ScrewFlowGoesDownToOre()
    {
        // Arrange: what goes in
        var result = Calculate(TestItems.Rotor, 20);

        // Act: make the tree
        var screw = FlowTree.Build(result).Inputs[1];

        // Assert: what must come out
        Assert.Equal(13, screw.Step.MachineCount);
        var ironRod = Assert.Single(screw.Inputs);
        Assert.Equal(TestItems.IronRod, ironRod.Step.Item);
        Assert.Equal(9, ironRod.Step.MachineCount);
        Assert.Equal(125, ironRod.Step.OutputPerMinute);
        var ironIngot = Assert.Single(ironRod.Inputs);
        Assert.Equal(TestItems.IronIngot, ironIngot.Step.Item);
        Assert.Equal(5, ironIngot.Step.MachineCount);
        var ironOre = Assert.Single(ironIngot.Inputs);
        Assert.Equal(TestItems.IronOre, ironOre.Step.Item);
        Assert.Equal(5, ironOre.Step.MachineCount);
        Assert.Empty(ironOre.Inputs);
    }
//End of Screw Flow Test

//This test is used to test a flow with only one input on every step, 130 Cables per minute.
    // From Spec example 2: Cable, Wire, Copper Ingot, Copper Ore.
    // The expected result is one straight chain, each node has exactly one child, and the ore has none.
    [Fact]
    public void Build_Cable130PerMinute_IsOneStraightChain()
    {
        // Arrange: what goes in
        var result = Calculate(TestItems.Cable, 130);

        // Act: make the tree
        var cable = FlowTree.Build(result);

        // Assert: what must come out
        Assert.Equal(TestItems.Cable, cable.Step.Item);
        var wire = Assert.Single(cable.Inputs);
        Assert.Equal(TestItems.Wire, wire.Step.Item);
        var copperIngot = Assert.Single(wire.Inputs);
        Assert.Equal(TestItems.CopperIngot, copperIngot.Step.Item);
        var copperOre = Assert.Single(copperIngot.Inputs);
        Assert.Equal(TestItems.CopperOre, copperOre.Step.Item);
        Assert.Empty(copperOre.Inputs);
    }
//End of Straight Chain Test

//This test is used to test an ore on its own, 120 Iron Ore per minute.
    // From the Spec input rules: an ore only needs Miners.
    // The expected result is a root of Iron Ore with no inputs.
    [Fact]
    public void Build_IronOre120PerMinute_IsOneNodeWithNoInputs()
    {
        // Arrange: what goes in
        var result = Calculate(TestItems.IronOre, 120);

        // Act: make the tree
        var root = FlowTree.Build(result);

        // Assert: what must come out
        Assert.Equal(TestItems.IronOre, root.Step.Item);
        Assert.Empty(root.Inputs);
    }
//End of Ore Only Test
}
