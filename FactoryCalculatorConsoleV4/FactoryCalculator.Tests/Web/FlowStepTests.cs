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
//   .step-header           like "Iron Plate 30/min 2 Constructor (1.5)"
//   .step-header--final    also on .step-header, only when IsLast
//   .belt-split            the splitter lines above the tiles (not when IsFirst)
//   .belt-merge            the merger lines below the tiles (not when IsLast)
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
    private static readonly Step IronPlateStep = new(Item: Item.IronPlate, Machine: Machine.Constructor, MachineCount: 2, Input: Item.IronIngot, InputPerMinute: 45, OutputPerMinute: 30);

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

//This test is used to test the step header for 30 Iron Plates per minute.
    // From Spec example 4: 2 Constructors, the number inside RoundUP is 1.5.
    // The expected result is "Iron Plate", "30/min", "2", "Constructor" and "(1.5)".
    [Fact]
    public void Header_ShowsItemRateMachineCountAndExactCount()
    {
        // Arrange and Act: draw the step in the middle of the flow
        var component = RenderStep(IronPlateStep, isFirst: false, isLast: false);

        // Assert: what must come out
        var header = component.Find(".step-header").TextContent;
        Assert.Contains("Iron Plate", header);
        Assert.Contains("30/min", header);
        Assert.Contains("2", header);
        Assert.Contains("Constructor", header);
        Assert.Contains("(1.5)", header);
    }
//End of Header Test

//This test is used to test that a whole number exact count has no decimals, 120 Iron Ingots per minute.
    // From Spec example 1: 4 Smelters, the number inside RoundUP is 4. The expected result is "(4)".
    [Fact]
    public void Header_WholeExactCount_HasNoDecimals()
    {
        // Arrange and Act: draw the Smelter step
        var step = new Step(Item: Item.IronIngot, Machine: Machine.Smelter, MachineCount: 4, Input: Item.IronOre, InputPerMinute: 120, OutputPerMinute: 120);
        var component = RenderStep(step, isFirst: false, isLast: true);

        // Assert: what must come out
        var header = component.Find(".step-header").TextContent;
        Assert.Contains("(4)", header);
        Assert.DoesNotContain("(4.0", header);
    }
//End of Whole Exact Count Test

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
        Assert.Equal(Item.IronIngot, tiles[0].Instance.Input);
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
        var step = new Step(Item: Item.IronOre, Machine: Machine.Miner, MachineCount: 2, Input: null, InputPerMinute: 0, OutputPerMinute: 45);
        var component = RenderStep(step, isFirst: true, isLast: false);

        // Assert: what must come out
        Assert.Empty(component.FindAll(".belt-split"));
        Assert.NotEmpty(component.FindAll(".belt-merge"));
    }
//End of First Step Belts Test

//This test is used to test the last step (the item the user asked for).
    // The expected result is a splitter above, no merger below, and the header is highlighted.
    [Fact]
    public void LastStep_HasNoMergerAndIsHighlighted()
    {
        // Arrange and Act: draw the step as the last step
        var component = RenderStep(IronPlateStep, isFirst: false, isLast: true);

        // Assert: what must come out
        Assert.NotEmpty(component.FindAll(".belt-split"));
        Assert.Empty(component.FindAll(".belt-merge"));
        Assert.True(component.Find(".step-header").ClassList.Contains("step-header--final"));
    }
//End of Last Step Test

//This test is used to test that a step that is not last is not highlighted.
    // The expected result is no .step-header--final class.
    [Fact]
    public void MiddleStep_IsNotHighlighted()
    {
        // Arrange and Act: draw the step in the middle
        var component = RenderStep(IronPlateStep, isFirst: false, isLast: false);

        // Assert: what must come out
        Assert.False(component.Find(".step-header").ClassList.Contains("step-header--final"));
    }
//End of Not Highlighted Test
}
