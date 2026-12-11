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
// Week 6 (#24, Claude writes the Container layout, Jiya writes the text inside):
//   .step-container        only when Step.ByProducts is not empty, the last part of .flow-step
//     .container-label     the text "Container"
//     .container-item      one per by-product: the name and the rate with RateText, like "Heavy Oil Residue 25 m³/min"
//   .step-output           a fluid is shown with m³ (RateText), like "Crude Oil 75 m³/min"
// Week 6 (belt fix, Claude writes the markup and CSS, Jiya writes TileGrid.Columns):
//   .flow-step             has style="--columns: N" with N from TileGrid.Columns (max 4 cards in a row),
//                          so the card grid AND the belts above and below it know the columns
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
    private static readonly Step IronPlateStep = new(Item: TestItems.IronPlate, Machine: Machine.Constructor, MachineCount: 2, Inputs: [new RecipeInput(TestItems.IronIngot, 45)], OutputPerMinute: 30);

    // Finds the recipe that makes this item, from the recipes in the Spec.
    // Week 6 (#24): the recipe that has this item in its outputs (a recipe has no main output any more).
    private static Recipe RecipeFor(Item item) => TestRecipes.Load().Single(recipe => recipe.Outputs.Any(output => output.Item == item));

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
        List<Item> expectedInputs = [TestItems.IronIngot];
        Assert.Equal(expectedInputs, tiles[0].Instance.Tile.Inputs.Select(tileInput => tileInput.Item));
        Assert.Equal(TestItems.IronPlate, tiles[0].Instance.Output);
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
        var step = new Step(Item: TestItems.IronOre, Machine: Machine.Miner, MachineCount: 2, Inputs: [], OutputPerMinute: 45);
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
        var step = new Step(Item: TestItems.Rotor, Machine: Machine.Assembler, MachineCount: 5, Inputs: [new RecipeInput(TestItems.IronRod, 100), new RecipeInput(TestItems.Screw, 500)], OutputPerMinute: 20);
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

//This test is used to test the Container for the Refinery step of 50 Plastic per minute (Spec example 7, new in week 6, #24).
    // The expected result is a .step-container with the label "Container" and one line: Heavy Oil Residue 25 m³/min.
    [Fact]
    public void Container_PlasticStep_ShowsHeavyOilResidue()
    {
        // Arrange: the Refinery step from CalculatorTests (Jiya's hand numbers)
        var plasticStep = new Step(Item: TestItems.Plastic, Machine: Machine.Refinery, MachineCount: 3, Inputs: [new RecipeInput(TestItems.CrudeOil, 75)], OutputPerMinute: 50)
        {
            ByProducts = [new RecipeOutput(TestItems.HeavyOilResidue, 25)]
        };

        // Act: draw the step as the final item
        var component = RenderStep(plasticStep, isFirst: false, isLast: true);

        // Assert: what must come out
        var container = component.Find(".step-container");
        Assert.Equal("Container", container.QuerySelector(".container-label")!.TextContent.Trim());
        var line = Assert.Single(component.FindAll(".container-item")).TextContent;
        Assert.Contains("Heavy Oil Residue", line);
        Assert.Contains("25 m³/min", line);
    }
//End of Container Test

//This test is used to test a step without by-products, like all steps before week 6 (new in week 6, #24).
    // The expected result is no .step-container, so the old steps look the same.
    [Fact]
    public void Container_StepWithoutByProducts_IsNotThere()
    {
        // Arrange and Act: draw the Iron Plate step
        var component = RenderStep(IronPlateStep, isFirst: false, isLast: false);

        // Assert: what must come out
        Assert.Empty(component.FindAll(".step-container"));
    }
//End of No Container Test

//This test is used to test the step output of a fluid: 75 m³ Crude Oil from the Oil Extractors (Spec example 7, new in week 6, #24).
    // The expected result is "Crude Oil" and "75 m³/min" (RateText).
    [Fact]
    public void Output_Fluid_ShowsCubicMeters()
    {
        // Arrange: the Oil Extractor step from CalculatorTests (Jiya's hand numbers)
        var crudeOilStep = new Step(Item: TestItems.CrudeOil, Machine: Machine.OilExtractor, MachineCount: 2, Inputs: [], OutputPerMinute: 75);

        // Act: draw the step at the top of the flow
        var component = RenderStep(crudeOilStep, isFirst: true, isLast: false);

        // Assert: what must come out
        var output = component.Find(".step-output").TextContent;
        Assert.Contains("Crude Oil", output);
        Assert.Contains("75 m³/min", output);
    }
//End of Fluid Output Test

//This test is used to test the columns of a step with 2 machines (week 6, belt fix).
    // The expected result is --columns: 2 on .flow-step, so the 2 Constructors are side by side.
    [Fact]
    public void Tiles_TwoMachines_TwoColumns()
    {
        // Arrange and Act: draw the Iron Plate step (2 Constructors)
        var component = RenderStep(IronPlateStep, isFirst: false, isLast: false);

        // Assert: what must come out
        var style = component.Find(".flow-step").GetAttribute("style");
        Assert.Equal("--columns: 2", style);
    }
//End of Two Columns Test

//This test is used to test the columns of a step with 7 machines: the Copper Ore of 10 Automated Wiring per minute (week 6, belt fix).
    // The expected result is --columns: 4 (never more than 4 in a row), and still 7 cards.
    [Fact]
    public void Tiles_SevenMachines_FourColumns()
    {
        // Arrange: the Copper Ore step from the page (7 Miners, 200/min)
        var copperOreStep = new Step(Item: TestItems.CopperOre, Machine: Machine.Miner, MachineCount: 7, Inputs: [], OutputPerMinute: 200);

        // Act: draw the step at the top of the flow
        var component = RenderStep(copperOreStep, isFirst: true, isLast: false);

        // Assert: what must come out
        var style = component.Find(".flow-step").GetAttribute("style");
        Assert.Equal("--columns: 4", style);
        Assert.Equal(7, component.FindComponents<MachineTileCard>().Count);
    }
//End of Four Columns Test

    // Week 6 (#27, layout and tests by Claude): the node quality dropdown.
    //   .node-quality          a <label>, only when Step.Quality is not null, the first part of .flow-step
    //     .node-quality-label  the text "Node"
    //     .node-quality-select a <select> with Impure, Normal, Pure; its value is Step.Quality
    //   [Parameter] EventCallback<QualityPick> OnQualityChanged: called with the step and the new quality

    // The Miner step of hand example 1 (120 Iron Ingot): 4 Miners on Impure.
    private static readonly Step ImpureMinerStep = new(Item: TestItems.IronOre, Machine: Machine.Miner, MachineCount: 4, Inputs: [], OutputPerMinute: 120) { Quality = NodeQuality.Impure };

//This test is used to test the dropdown on a Miner step.
    // The expected result is one dropdown with the label "Node", the 3 qualities in order, and the step's quality picked.
    [Fact]
    public void Quality_MinerStep_HasDropdownWithThreeQualities()
    {
        // Arrange and Act: draw the Miner step at the top of the flow
        var component = RenderStep(ImpureMinerStep, isFirst: true, isLast: false);

        // Assert: what must come out
        Assert.Equal("Node", component.Find(".node-quality-label").TextContent.Trim());
        var select = component.Find(".node-quality-select");
        var options = select.QuerySelectorAll("option").Select(option => option.GetAttribute("value")).ToList();
        Assert.Equal(["Impure", "Normal", "Pure"], options);
        Assert.Equal("Impure", select.GetAttribute("value"));
    }
//End of Miner Dropdown Test

//This test is used to test where the dropdown is: above the machine cards.
    // The expected result is node-quality, tiles, merger, output.
    [Fact]
    public void Quality_MinerStep_DropdownIsAboveTheCards()
    {
        // Arrange and Act: draw the Miner step at the top of the flow
        var component = RenderStep(ImpureMinerStep, isFirst: true, isLast: false);

        // Assert: what must come out
        var parts = component.Find(".flow-step").Children.Select(part => part.ClassList[0]).ToList();
        Assert.Equal(["node-quality", "step-tiles", "belt-merge", "step-output"], parts);
    }
//End of Dropdown Place Test

//This test is used to test a step that has no quality (Quality is null), like a Constructor.
    // The expected result is no dropdown, so the other steps look the same as before.
    [Fact]
    public void Quality_StepWithoutQuality_HasNoDropdown()
    {
        // Arrange and Act: draw the Iron Plate step
        var component = RenderStep(IronPlateStep, isFirst: false, isLast: false);

        // Assert: what must come out
        Assert.Empty(component.FindAll(".node-quality"));
    }
//End of No Dropdown Test

//This test is used to test that a pick in the dropdown is sent up with OnQualityChanged.
    // The expected result is one QualityPick with this same step and Pure.
    [Fact]
    public void Quality_PickPure_SendsStepAndPure()
    {
        // Arrange: draw the Miner step and keep every pick it sends
        var picks = new List<QualityPick>();
        var component = Render<FlowStep>(parameters => parameters
            .Add(p => p.Step, ImpureMinerStep)
            .Add(p => p.Recipe, RecipeFor(TestItems.IronOre))
            .Add(p => p.IsFirst, true)
            .Add(p => p.IsLast, false)
            .Add(p => p.OnQualityChanged, (QualityPick pick) => picks.Add(pick)));

        // Act: the user picks Pure
        component.Find(".node-quality-select").Change("Pure");

        // Assert: what must come out
        var pick = Assert.Single(picks);
        Assert.Same(ImpureMinerStep, pick.Step);
        Assert.Equal(NodeQuality.Pure, pick.Quality);
    }
//End of Pick Test

    // Week 7 (#33, tests by Claude, Claude writes the layout, Jiya writes BeltText.Load):
    //   [Parameter] LineLevels? Levels  the belt and pipe level of the page (Week 8), null = no belt load (like before)
    //   .step-belt-load                 inside .step-output, only when Levels is not null, text from BeltText.Load
    // Numbers: the step outputs from the Spec examples and the speeds from Spec.md (no hand calculation).

    // Draws one step in the middle of the flow with a belt level and a pipe level.
    private IRenderedComponent<FlowStep> RenderStepWithLevels(Step step, LineLevels? levels)
    {
        return Render<FlowStep>(parameters => parameters
            .Add(p => p.Step, step)
            .Add(p => p.Recipe, RecipeFor(step.Item))
            .Add(p => p.IsFirst, false)
            .Add(p => p.IsLast, false)
            .Add(p => p.Levels, levels));
    }

//This test is used to test a step with no belt level (the old page, the other tests).
    // The expected result is no belt load.
    [Fact]
    public void BeltLoad_NoLevel_NotShown()
    {
        // Arrange and Act: draw the step with no level
        var component = RenderStepWithLevels(IronPlateStep, null);

        // Assert: what must come out
        Assert.Empty(component.FindAll(".step-belt-load"));
    }
//End of No Belt Load Test

//This test is used to test the belt load of a solid step: 30 Iron Plates per minute on Mk.1 (60/min).
    // The expected result is "30 / 60" inside the step output.
    [Fact]
    public void BeltLoad_SolidOnMk1_ShowsOutputAndBeltSpeed()
    {
        // Arrange and Act: draw the step on Mk.1
        var component = RenderStepWithLevels(IronPlateStep, TestLevels.BeltMk1PipeMk1);

        // Assert: what must come out
        var load = component.Find(".step-output .step-belt-load");
        Assert.Equal("30 / 60", load.TextContent.Trim());
    }
//End of Solid Belt Load Test

//This test is used to test the belt load of a fluid step: 75 m³ Crude Oil per minute (Spec example 7) on Mk.1 (300 m³/min).
    // The expected result is "75 / 300 m³".
    [Fact]
    public void BeltLoad_FluidOnMk1_ShowsPipeSpeed()
    {
        // Arrange: the Oil Extractor step of Spec example 7
        var crudeOilStep = new Step(Item: TestItems.CrudeOil, Machine: Machine.OilExtractor, MachineCount: 2, Inputs: [], OutputPerMinute: 75) { Quality = NodeQuality.Impure };

        // Act: draw the step on Mk.1
        var component = RenderStepWithLevels(crudeOilStep, TestLevels.BeltMk1PipeMk1);

        // Assert: what must come out
        Assert.Equal("75 / 300 m³", component.Find(".step-belt-load").TextContent.Trim());
    }
//End of Fluid Belt Load Test

//This test is used to test that a fluid step uses the pipe level, not the belt level (Week 8, belt and pipe split).
    // 75 m³ Crude Oil per minute (Spec example 7) on belt Mk.1 with pipe Mk.2 (600 m³/min).
    // The expected result is "75 / 600 m³".
    [Fact]
    public void BeltLoad_FluidOnPipeMk2_ShowsPipeMk2Speed()
    {
        // Arrange: the Oil Extractor step of Spec example 7, belt Mk.1 and pipe Mk.2
        var crudeOilStep = new Step(Item: TestItems.CrudeOil, Machine: Machine.OilExtractor, MachineCount: 2, Inputs: [], OutputPerMinute: 75) { Quality = NodeQuality.Impure };
        var levels = new LineLevels(BeltLevel.Mk1, PipeLevel.Mk2);

        // Act: draw the step
        var component = RenderStepWithLevels(crudeOilStep, levels);

        // Assert: what must come out
        Assert.Equal("75 / 600 m³", component.Find(".step-belt-load").TextContent.Trim());
    }
//End of Fluid Pipe Level Load Test

    // Week 8 (#38, tests by Claude, Claude writes the layout):
    //   [Parameter] string? FromBelt   the text of the main belt that feeds this step, null = not fed (like before)
    //   .from-belt                     the small box instead of the dropdown and the machine cards,
    //                                  like "From Iron Ore main belt 1 · Splitter 1 · 12.5/min" (the rate with RateText)
    // Numbers: hand example 13 (Jiya's): one input of a Screw flow takes 12.5 Iron Ore per minute.

    // The Miner step of one flow of hand example 13: 12.5 Iron Ore per minute, on Normal.
    private static readonly Step FedMinerStep = new(Item: TestItems.IronOre, Machine: Machine.Miner, MachineCount: 1, Inputs: [], OutputPerMinute: 12.5) { Quality = NodeQuality.Normal };

    // Draws a Miner step at the top of its branch with the text of the main belt that feeds it, and belt Mk.1.
    private IRenderedComponent<FlowStep> RenderFedStep(string? fromBelt)
    {
        return Render<FlowStep>(parameters => parameters
            .Add(p => p.Step, FedMinerStep)
            .Add(p => p.Recipe, RecipeFor(TestItems.IronOre))
            .Add(p => p.IsFirst, true)
            .Add(p => p.IsLast, false)
            .Add(p => p.Levels, TestLevels.BeltMk1PipeMk1)
            .Add(p => p.FromBelt, fromBelt));
    }

//This test is used to test a Miner step that a main belt feeds (Spec.md, Web Page, Manifold).
    // The expected result is the box "From Iron Ore main belt 1 · Splitter 1 · 12.5/min".
    [Fact]
    public void FromBelt_FedMinerStep_ShowsTheBox()
    {
        // Arrange and Act: draw the Miner step of flow 1 of hand example 13
        var component = RenderFedStep("From Iron Ore main belt 1 · Splitter 1");

        // Assert: what must come out
        var box = component.Find(".from-belt").TextContent;
        Assert.Equal("From Iron Ore main belt 1 · Splitter 1 · 12.5/min", string.Join(" ", box.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)));
    }
//End of From Belt Box Test

//This test is used to test that a fed Miner step has no dropdown and no machine cards: its Miners are on the main belt.
    // The expected result is: box, merger, output (no node-quality and no step-tiles).
    [Fact]
    public void FromBelt_FedMinerStep_BoxInsteadOfDropdownAndCards()
    {
        // Arrange and Act: draw the Miner step of flow 1 of hand example 13
        var component = RenderFedStep("From Iron Ore main belt 1 · Splitter 1");

        // Assert: what must come out
        var parts = component.Find(".flow-step").Children.Select(part => part.ClassList[0]).ToList();
        Assert.Equal(["from-belt", "belt-merge", "step-output"], parts);
        Assert.Empty(component.FindComponents<MachineTileCard>());
    }
//End of Box Instead Of Cards Test

//This test is used to test that a fed Miner step still shows its output and its belt load (12.5 on Mk.1).
    // The expected result is "Iron Ore", "12.5/min" and "12.5 / 60" in the output.
    [Fact]
    public void FromBelt_FedMinerStep_KeepsOutputAndBeltLoad()
    {
        // Arrange and Act: draw the Miner step of flow 1 of hand example 13
        var component = RenderFedStep("From Iron Ore main belt 1 · Splitter 1");

        // Assert: what must come out
        var output = component.Find(".step-output").TextContent;
        Assert.Contains("Iron Ore", output);
        Assert.Contains("12.5/min", output);
        Assert.Equal("12.5 / 60", component.Find(".step-belt-load").TextContent.Trim());
    }
//End of Box Output Test

//This test is used to test that FromBelt null changes nothing: the Miner step looks like before.
    // The expected result is no box, but the dropdown and the machine cards.
    [Fact]
    public void FromBelt_Null_StepLooksLikeBefore()
    {
        // Arrange and Act: draw the same Miner step with no main belt
        var component = RenderFedStep(null);

        // Assert: what must come out
        Assert.Empty(component.FindAll(".from-belt"));
        Assert.Single(component.FindAll(".node-quality-select"));
        Assert.Single(component.FindComponents<MachineTileCard>());
    }
//End of No Box Test

//This test is used to test the data-from tag of the box (week 8, #38, step 8, belt lines).
    // belt-lines.js finds the splitter line of the main belt card with the same data-from and draws a line to this box.
    // The expected result is data-from = the FromBelt text (without the rate).
    [Fact]
    public void FromBelt_BoxHasDataFrom()
    {
        // Arrange and Act: draw the Miner step of flow 1 of hand example 13
        var component = RenderFedStep("From Iron Ore main belt 1 · Splitter 1");

        // Assert: what must come out
        Assert.Equal("From Iron Ore main belt 1 · Splitter 1", component.Find(".from-belt").GetAttribute("data-from"));
    }
//End of Box Data From Test

    // Week 8 (#39, tests by Claude, Claude writes the layout): Spec.md (Web Page, Colours).
    //   [Parameter] int FromBeltColor                    the colour of the splitter that feeds this step (1 to 8, 0 = none)
    //   [Parameter] int OutputColor                      the colour of the flow's output, only used when IsLast (0 = none)
    //   [Parameter] EventCallback<int> OnOutputColorChanged   a pick in the palette of the output
    //   .from-belt                with a colour: the class palette-N (its border and background take the colour)
    //   .step-output--final       with a colour: the class palette-N and a ColorDot before the item name

    // Draws the Miner step of hand example 13 as a fed step with this From colour.
    private IRenderedComponent<FlowStep> RenderFedStepWithColor(int color)
    {
        return Render<FlowStep>(parameters => parameters
            .Add(p => p.Step, FedMinerStep)
            .Add(p => p.Recipe, RecipeFor(TestItems.IronOre))
            .Add(p => p.IsFirst, true)
            .Add(p => p.IsLast, false)
            .Add(p => p.FromBelt, "From Iron Ore main belt 1 · Splitter 1")
            .Add(p => p.FromBeltColor, color));
    }

    // Draws the Iron Plate step with this output colour, and keeps every colour pick it sends.
    private IRenderedComponent<FlowStep> RenderOutputWithColor(bool isLast, int color, List<int> picks)
    {
        return Render<FlowStep>(parameters => parameters
            .Add(p => p.Step, IronPlateStep)
            .Add(p => p.Recipe, RecipeFor(IronPlateStep.Item))
            .Add(p => p.IsFirst, false)
            .Add(p => p.IsLast, isLast)
            .Add(p => p.OutputColor, color)
            .Add(p => p.OnOutputColorChanged, (int pick) => picks.Add(pick)));
    }

//This test is used to test the colour of the "From ..." box: the colour of its splitter, here 2.
    // The expected result is the box has the class palette-2, and its text stays the same.
    [Fact]
    public void FromBeltColor_BoxHasTheColorOfItsSplitter()
    {
        // Arrange and Act: the fed Miner step with colour 2
        var component = RenderFedStepWithColor(2);

        // Assert: what must come out
        var box = component.Find(".from-belt");
        Assert.True(box.ClassList.Contains("palette-2"));
        Assert.Equal("From Iron Ore main belt 1 · Splitter 1 · 12.5/min", string.Join(" ", box.TextContent.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)));
    }
//End of From Box Color Test

//This test is used to test a "From ..." box with no colour (0).
    // The expected result is no palette class on the box (it looks like before).
    [Fact]
    public void FromBeltColor_Zero_NoColorClass()
    {
        // Arrange and Act: the fed Miner step with no colour
        var component = RenderFedStepWithColor(0);

        // Assert: what must come out
        Assert.DoesNotContain(component.Find(".from-belt").ClassList, name => name.StartsWith("palette-"));
    }
//End of From Box No Color Test

//This test is used to test the output of a flow with colour 4: the last step.
    // The expected result is the final output has the class palette-4, and a dot with colour 4 before the item name.
    [Fact]
    public void OutputColor_LastStep_HasTheColorAndADot()
    {
        // Arrange and Act: the Iron Plate step as the last step, colour 4
        var component = RenderOutputWithColor(isLast: true, 4, []);

        // Assert: what must come out
        var output = component.Find(".step-output--final");
        Assert.True(output.ClassList.Contains("palette-4"));
        Assert.Equal(["color-dot-wrap", "step-item"], output.Children.Take(2).Select(part => part.ClassList[0]));
        Assert.Equal(4, component.FindComponent<ColorDot>().Instance.Color);
    }
//End of Output Color Test

//This test is used to test that a step in the middle has no output colour, also when one is given.
    // Only the item the user asked for has an output colour (Spec.md, Colours).
    // The expected result is no dot and no palette class.
    [Fact]
    public void OutputColor_NotTheLastStep_NoDot()
    {
        // Arrange and Act: the Iron Plate step in the middle, colour 4
        var component = RenderOutputWithColor(isLast: false, 4, []);

        // Assert: what must come out
        Assert.Empty(component.FindComponents<ColorDot>());
        Assert.DoesNotContain(component.Find(".step-output").ClassList, name => name.StartsWith("palette-"));
    }
//End of Middle Step No Color Test

//This test is used to test the last step with no colour (0), like the old tests.
    // The expected result is no dot, and the final output looks like before.
    [Fact]
    public void OutputColor_Zero_NoDot()
    {
        // Arrange and Act: the Iron Plate step as the last step, no colour
        var component = RenderOutputWithColor(isLast: true, 0, []);

        // Assert: what must come out
        Assert.Empty(component.FindComponents<ColorDot>());
        Assert.True(component.Find(".step-output").ClassList.Contains("step-output--final"));
    }
//End of Last Step No Color Test

//This test is used to test a pick in the palette of the output: the user clicks colour 7.
    // The expected result is one pick with 7.
    [Fact]
    public void OutputColor_PickColor7_SendsIt()
    {
        // Arrange: the Iron Plate step as the last step, colour 4
        var picks = new List<int>();
        var component = RenderOutputWithColor(isLast: true, 4, picks);

        // Act: the user opens the palette and clicks colour 7
        component.Find(".color-dot").Click();
        component.FindAll(".color-swatch")[6].Click();

        // Assert: what must come out
        Assert.Equal([7], picks);
    }
//End of Output Pick Test

    // Week 8 (#41, layout and tests by Claude): straight lines in a flow.
    // The line of every card column is a real element now (a CSS border), not a background picture,
    // so it sits on the same screen pixels as the grey line in the middle (also a border).
    //   .belt-column     one line per card column (the columns come from TileGrid.Columns, max 4)
    //                    in .belt-split (above the cards), in .belt-merge (under the cards),
    //                    and in .step-tiles (behind the cards, so it shows between two rows of cards and in an empty spot;
    //                    in the last step it also goes from the cards down to the item, there is no .belt-merge)
    // The numbers are the steps of the tests above: 2 Constructors (2 columns), 7 Miners (4 columns), 1 fed Miner (1 column).

//This test is used to test the column lines of a step in the middle of the flow: 2 Constructors.
    // The expected result is 2 lines above the cards, 2 lines behind the cards and 2 lines under the cards.
    [Fact]
    public void BeltColumn_TwoMachines_TwoLinesAboveBehindAndUnder()
    {
        // Arrange and Act: draw the Iron Plate step in the middle of the flow
        var component = RenderStep(IronPlateStep, isFirst: false, isLast: false);

        // Assert: what must come out
        Assert.Equal(2, component.FindAll(".belt-split .belt-column").Count);
        Assert.Equal(2, component.FindAll(".step-tiles .belt-column").Count);
        Assert.Equal(2, component.FindAll(".belt-merge .belt-column").Count);
    }
//End of Two Column Lines Test

//This test is used to test the column lines of a step with 7 machines (4 columns) at the top of the flow.
    // The expected result is 4 lines under the cards, and no splitter belt above them.
    [Fact]
    public void BeltColumn_SevenMachines_FourLinesUnder()
    {
        // Arrange: the Copper Ore step from the page (7 Miners, 200/min)
        var copperOreStep = new Step(Item: TestItems.CopperOre, Machine: Machine.Miner, MachineCount: 7, Inputs: [], OutputPerMinute: 200);

        // Act: draw the step at the top of the flow
        var component = RenderStep(copperOreStep, isFirst: true, isLast: false);

        // Assert: what must come out
        Assert.Empty(component.FindAll(".belt-split"));
        Assert.Equal(4, component.FindAll(".belt-merge .belt-column").Count);
    }
//End of Four Column Lines Test

//This test is used to test the column lines of the last step: it has no merger, so the lines in .step-tiles go on under the cards.
    // The expected result is 2 lines in .step-tiles (the 2 Constructors), and no .belt-merge.
    [Fact]
    public void BeltColumn_LastStep_LinesUnderTheCards()
    {
        // Arrange and Act: draw the Iron Plate step as the last step
        var component = RenderStep(IronPlateStep, isFirst: false, isLast: true);

        // Assert: what must come out
        Assert.Equal(2, component.FindAll(".step-tiles .belt-column").Count);
        Assert.Empty(component.FindAll(".belt-merge"));
    }
//End of Last Step Column Lines Test

//This test is used to test the line under a "From ..." box: a fed Miner step has one column.
    // The expected result is 1 line in .belt-merge.
    [Fact]
    public void BeltColumn_FedMinerStep_OneLineUnderTheBox()
    {
        // Arrange and Act: draw the Miner step of flow 1 of hand example 13
        var component = RenderFedStep("From Iron Ore main belt 1 · Splitter 1");

        // Assert: what must come out
        Assert.Single(component.FindAll(".belt-merge .belt-column"));
    }
//End of One Column Line Test
}
