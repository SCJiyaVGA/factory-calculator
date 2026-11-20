// These tests were written by Claude as the "teammate", before the code exists.
// Jiya writes FlowStep.razor to make them pass:
// a component in Web (folder Components, namespace FactoryCalculator.Web.Components) with
//   [Parameter] Step Step
//   [Parameter] Recipe Recipe
//   [Parameter] bool IsFirst   (the top step: no splitter belt above it)
//   [Parameter] bool IsLast    (the final item: no merger belt below it, and highlighted)
// It uses MachineBreakdown.ForStep and draws one MachineTileCard per tile.
// CSS classes the tests look for:
//   .flow-step             the outside of one step
//   .belt-split            the splitter lines above the tiles (not when IsFirst)
//   .belt-merge            the merger lines below the tiles (not when IsLast)
//   .step-output           the item it makes, at the bottom, like "Iron Plate 30/min" (issue #19)
//   .step-output--final    also on .step-output, only when IsLast
// Order inside .flow-step: belt-split, step-tiles, belt-merge, step-output.
// There is no .step-header any more (issue #19): the machine cards show the machines.
//
// Numbers: the Steps are Jiya's hand numbers from CalculatorTests, the exact counts are from the Spec.
using Bunit;
using FactoryCalculator.Core.Enums;
using FactoryCalculator.Core.Models;
using FactoryCalculator.Core.RecipeData;
using FactoryCalculator.Web.Components;

namespace FactoryCalculator.Tests.Web;

public class FlowStepTests : BunitContext
{
    // The Constructor step of 30 Iron Plates per minute, from CalculatorTests.
    private static readonly Step IronPlateStep = new(Item: Item.IronPlate, Machine: Machine.Constructor, MachineCount: 2, Inputs: [new RecipeInput(Item.IronIngot, 45)], OutputPerMinute: 30);

    // Finds the recipe that makes this item, from the recipes in the Spec.
    private static Recipe RecipeFor(Item item) => new Recipes().LoadDefault().Single(recipe => recipe.Output == item);

    // Draws one step with the given values.
    private IRenderedComponent<FlowStep> RenderStep(Step step, bool isFirst, bool isLast)
    {
        return Render<FlowStep>(parameters => parameters
            .Add(p => p.Step, step)
            .Add(p => p.Recipe, RecipeFor(step.Item))
            .Add(p => p.IsFirst, isFirst)
            .Add(p => p.IsLast, isLast));
    }

//This test is used to test that a step has no header card on top any more (issue #19).
    // The expected result is no .step-header.
    [Fact]
    public void Step_HasNoHeader()
    {
        // Arrange and Act: draw the step in the middle of the flow
        var component = RenderStep(IronPlateStep, isFirst: false, isLast: false);

        // Assert: what must come out
        Assert.Empty(component.FindAll(".step-header"));
    }
//End of No Header Test

//This test is used to test the step output (bottom part) for 30 Iron Plates per minute.
    // The expected result is "Iron Plate" and "30/min", but NOT the machine.
    [Fact]
    public void Output_ShowsItemAndRateOnly()
    {
        // Arrange and Act: draw the step in the middle of the flow
        var component = RenderStep(IronPlateStep, isFirst: false, isLast: false);

        // Assert: what must come out
        var output = component.Find(".step-output").TextContent;
        Assert.Contains("Iron Plate", output);
        Assert.Contains("30/min", output);
        Assert.DoesNotContain("Constructor", output);
    }
//End of Output Test

//This test is used to test the order inside a middle step: machine cards first, item at the bottom.
    // The expected result is splitter, tiles, merger, output.
    [Fact]
    public void MiddleStep_OutputIsAtTheBottom()
    {
        // Arrange and Act: draw the step in the middle of the flow
        var component = RenderStep(IronPlateStep, isFirst: false, isLast: false);

        // Assert: what must come out
        var parts = component.Find(".flow-step").Children.Select(part => part.ClassList[0]).ToList();
        Assert.Equal(["belt-split", "step-tiles", "belt-merge", "step-output"], parts);
    }
//End of Middle Step Order Test

//This test is used to test the order inside the last step (no merger belt).
    // The expected result is splitter, tiles, output.
    [Fact]
    public void LastStep_OutputIsAtTheBottom()
    {
        // Arrange and Act: draw the step as the last step
        var component = RenderStep(IronPlateStep, isFirst: false, isLast: true);

        // Assert: what must come out
        var parts = component.Find(".flow-step").Children.Select(part => part.ClassList[0]).ToList();
        Assert.Equal(["belt-split", "step-tiles", "step-output"], parts);
    }
//End of Last Step Order Test

//This test is used to test that the step draws one tile per machine.
    // The expected result is 2 MachineTileCards for 2 Constructors, numbered 1 and 2.
    [Fact]
    public void Step_DrawsOneTilePerMachine()
    {
        // Arrange and Act: draw the step
        var component = RenderStep(IronPlateStep, isFirst: false, isLast: false);

        // Assert: what must come out
        var tiles = component.FindComponents<MachineTileCard>();
        Assert.Equal(2, tiles.Count);
        Assert.Equal(1, tiles[0].Instance.Tile.Number);
        Assert.Equal(2, tiles[1].Instance.Tile.Number);
        Assert.Equal(Machine.Constructor, tiles[0].Instance.Machine);
        // Week 5: the card has no Input parameter any more, the inputs are inside the tile.
        List<Item> expectedInputs = [Item.IronIngot];
        Assert.Equal(expectedInputs, tiles[0].Instance.Tile.Inputs.Select(tileInput => tileInput.Item));
        Assert.Equal(Item.IronPlate, tiles[0].Instance.Output);
    }
//End of One Tile Per Machine Test

//This test is used to test that the second tile of 30 Iron Plates per minute is the half used one.
    // The expected result is the second tile has the .machine-tile--partial class, the first does not.
    [Fact]
    public void Step_LastTileIsPartial()
    {
        // Arrange and Act: draw the step
        var component = RenderStep(IronPlateStep, isFirst: false, isLast: false);

        // Assert: what must come out
        var tiles = component.FindAll(".machine-tile");
        Assert.False(tiles[0].ClassList.Contains("machine-tile--partial"));
        Assert.True(tiles[1].ClassList.Contains("machine-tile--partial"));
    }
//End of Last Tile Partial Test

//This test is used to test the belts on a step in the middle of the flow.
    // The expected result is a splitter above and a merger below.
    [Fact]
    public void MiddleStep_HasSplitterAndMerger()
    {
        // Arrange and Act: draw the step in the middle
        var component = RenderStep(IronPlateStep, isFirst: false, isLast: false);

        // Assert: what must come out
        Assert.NotEmpty(component.FindAll(".belt-split"));
        Assert.NotEmpty(component.FindAll(".belt-merge"));
    }
//End of Middle Step Belts Test

//This test is used to test the belts on the first step (the ore at the top).
    // The expected result is no splitter above (nothing comes in), but a merger below.
    [Fact]
    public void FirstStep_HasNoSplitter()
    {
        // Arrange and Act: draw the Miner step as the first step
        var step = new Step(Item: Item.IronOre, Machine: Machine.Miner, MachineCount: 2, Inputs: [], OutputPerMinute: 45);
        var component = RenderStep(step, isFirst: true, isLast: false);

        // Assert: what must come out
        Assert.Empty(component.FindAll(".belt-split"));
        Assert.NotEmpty(component.FindAll(".belt-merge"));
    }
//End of First Step Belts Test

//This test is used to test the last step (the item the user asked for).
    // The expected result is a splitter above, no merger below, and the output (bottom part) is highlighted.
    [Fact]
    public void LastStep_HasNoMergerAndIsHighlighted()
    {
        // Arrange and Act: draw the step as the last step
        var component = RenderStep(IronPlateStep, isFirst: false, isLast: true);

        // Assert: what must come out
        Assert.NotEmpty(component.FindAll(".belt-split"));
        Assert.Empty(component.FindAll(".belt-merge"));
        Assert.True(component.Find(".step-output").ClassList.Contains("step-output--final"));
    }
//End of Last Step Test

//This test is used to test that a step that is not last is not highlighted.
    // The expected result is no .step-output--final class.
    [Fact]
    public void MiddleStep_IsNotHighlighted()
    {
        // Arrange and Act: draw the step in the middle
        var component = RenderStep(IronPlateStep, isFirst: false, isLast: false);

        // Assert: what must come out
        Assert.False(component.Find(".step-output").ClassList.Contains("step-output--final"));
    }
//End of Not Highlighted Test

//This test is used to test a step with two inputs, the Assembler step of 20 Rotors per minute (week 5 layout).
    // From Spec example 3: 5 Assemblers, each takes Iron Rod and Screw.
    // The expected result is 5 cards, and every card shows both inputs: Iron Rod first, then Screw.
    [Fact]
    public void TwoInputStep_EveryCardShowsBothInputs()
    {
        // Arrange and Act: draw the Assembler step from CalculatorTests as the last step
        var step = new Step(Item: Item.Rotor, Machine: Machine.Assembler, MachineCount: 5, Inputs: [new RecipeInput(Item.IronRod, 100), new RecipeInput(Item.Screw, 500)], OutputPerMinute: 20);
        var component = RenderStep(step, isFirst: false, isLast: true);

        // Assert: what must come out
        var cards = component.FindAll(".machine-tile");
        Assert.Equal(5, cards.Count);
        foreach (var card in cards)
        {
            var lines = card.QuerySelectorAll(".tile-in-line").Select(line => line.TextContent).ToList();
            Assert.Equal(2, lines.Count);
            Assert.Contains("Iron Rod", lines[0]);
            Assert.Contains("Screw", lines[1]);
        }
    }
//End of Two Input Step Test
}
