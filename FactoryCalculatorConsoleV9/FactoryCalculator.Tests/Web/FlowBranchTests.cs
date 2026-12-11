// These tests were written by Claude (week 5, page layout). Claude also writes FlowBranch.razor (layout, on Jiya's request).
// FlowBranch is a component in Web (folder Components, namespace FactoryCalculator.Web.Components) with
//   [Parameter] FlowNode Node            (one step + the steps that feed it, from FlowTree.Build)
//   [Parameter] List<Recipe> Recipes     (FlowStep needs the recipe of each step)
//   [Parameter] bool IsLast              (true only for the item the user asked for)
// It draws the inputs first (on top), then its own FlowStep (under them). It calls itself for each input.
// CSS classes the tests look for:
//   .flow-branch      the outside of one branch
//   .flow-boxes       the row of group boxes, only when the step has 2 or more inputs
//   .flow-box         one group box (a <fieldset>) per input, side by side, in recipe order
//                     an ore box (its own step is fed by a main belt) also has palette-N, the colour of its splitter (week 8)
//   .flow-box-label   the label on the box border (a <legend>), like "Iron Rod · 100/min"
//   .belt-join        the belts from the boxes down into the machine
// Order inside a .flow-branch with 2 inputs: flow-boxes, belt-join, flow-step.
//
// Numbers: the Steps are Jiya's hand numbers from CalculatorTests (Spec example 3 and 4).
using System.Globalization;
using Bunit;
using FactoryCalculator.Core.Enums;
using FactoryCalculator.Core.Models;
using FactoryCalculator.Core.RecipeData;
using FactoryCalculator.Web.Components;

namespace FactoryCalculator.Tests.Web;

public class FlowBranchTests : BunitContext
{
    private static readonly List<Recipe> AllRecipes = TestRecipes.Load();

    // Makes one tree node. "params" lets the test write the inputs one after the other, without [ ].
    private static FlowNode Node(Step step, params FlowNode[] inputs) => new(step, [.. inputs]);

    // 30 Iron Plates per minute (Spec example 4): one straight chain.
    private static readonly FlowNode IronPlateTree =
        Node(new Step(TestItems.IronPlate, Machine.Constructor, 2, [new RecipeInput(TestItems.IronIngot, 45)], 30),
            Node(new Step(TestItems.IronIngot, Machine.Smelter, 2, [new RecipeInput(TestItems.IronOre, 45)], 45),
                Node(new Step(TestItems.IronOre, Machine.Miner, 2, [], 45))));

    // 20 Rotors per minute (Spec example 3): two flows into the Assembler.
    private static readonly FlowNode RotorTree =
        Node(new Step(TestItems.Rotor, Machine.Assembler, 5, [new RecipeInput(TestItems.IronRod, 100), new RecipeInput(TestItems.Screw, 500)], 20),
            // Iron Rod flow (left)
            Node(new Step(TestItems.IronRod, Machine.Constructor, 7, [new RecipeInput(TestItems.IronIngot, 100)], 100),
                Node(new Step(TestItems.IronIngot, Machine.Smelter, 4, [new RecipeInput(TestItems.IronOre, 100)], 100),
                    Node(new Step(TestItems.IronOre, Machine.Miner, 4, [], 100)))),
            // Screw flow (right)
            Node(new Step(TestItems.Screw, Machine.Constructor, 13, [new RecipeInput(TestItems.IronRod, 125)], 500),
                Node(new Step(TestItems.IronRod, Machine.Constructor, 9, [new RecipeInput(TestItems.IronIngot, 125)], 125),
                    Node(new Step(TestItems.IronIngot, Machine.Smelter, 5, [new RecipeInput(TestItems.IronOre, 125)], 125),
                        Node(new Step(TestItems.IronOre, Machine.Miner, 5, [], 125))))));

    // 45 Steel Ingots per minute (the numbers of CalculatorTests, SteelIngot45PerMinute_...): two ores straight into the Foundry.
    // So both group boxes are ore boxes.
    private static readonly FlowNode SteelIngotTree =
        Node(new Step(TestItems.SteelIngot, Machine.Foundry, 1, [new RecipeInput(TestItems.IronOre, 45), new RecipeInput(TestItems.Coal, 45)], 45),
            Node(new Step(TestItems.IronOre, Machine.Miner, 2, [], 45)),
            Node(new Step(TestItems.Coal, Machine.Miner, 2, [], 45)));

    // Draws a tree as the whole flow (the root is the item the user asked for).
    private IRenderedComponent<FlowBranch> DrawTree(FlowNode tree)
    {
        return Render<FlowBranch>(parameters => parameters
            .Add(p => p.Node, tree)
            .Add(p => p.Recipes, AllRecipes)
            .Add(p => p.IsLast, true));
    }

    // The item names of the .step-output lines inside one element, top to bottom.
    private static List<string> OutputLines(AngleSharp.Dom.IElement element) =>
        element.QuerySelectorAll(".step-output").Select(line => line.TextContent).ToList();

//This test is used to test a straight chain (one input on every step), 30 Iron Plates per minute.
    // The expected result is no group boxes and no join belt: it looks like the page did before.
    [Fact]
    public void OneInputChain_HasNoBoxes()
    {
        // Arrange and Act: draw the Iron Plate tree
        var component = DrawTree(IronPlateTree);

        // Assert: what must come out
        Assert.Empty(component.FindAll(".flow-boxes"));
        Assert.Empty(component.FindAll(".flow-box"));
        Assert.Empty(component.FindAll(".belt-join"));
    }
//End of No Boxes Test

//This test is used to test the order of a straight chain, 30 Iron Plates per minute.
    // The expected result is ore at the top: Iron Ore, Iron Ingot, Iron Plate. Only the ore IsFirst, only the Iron Plate IsLast.
    [Fact]
    public void OneInputChain_DrawsStepsOreFirst()
    {
        // Arrange and Act: draw the Iron Plate tree
        var component = DrawTree(IronPlateTree);

        // Assert: what must come out
        var steps = component.FindComponents<FlowStep>();
        var items = steps.Select(step => step.Instance.Step.Item).ToList();
        Assert.Equal([TestItems.IronOre, TestItems.IronIngot, TestItems.IronPlate], items);
        Assert.Equal([true, false, false], steps.Select(step => step.Instance.IsFirst).ToList());
        Assert.Equal([false, false, true], steps.Select(step => step.Instance.IsLast).ToList());
    }
//End of Chain Order Test

//This test is used to test that a machine with two inputs gets two group boxes next to each other, 20 Rotors per minute.
    // The expected result is one .flow-boxes row with exactly 2 .flow-box children.
    [Fact]
    public void TwoInputs_DrawsTwoBoxesSideBySide()
    {
        // Arrange and Act: draw the Rotor tree
        var component = DrawTree(RotorTree);

        // Assert: what must come out
        var row = Assert.Single(component.FindAll(".flow-boxes"));
        Assert.Equal(2, row.Children.Length);
        Assert.All(row.Children, box => Assert.True(box.ClassList.Contains("flow-box")));
    }
//End of Two Boxes Test

//This test is used to test that each group box is a real group box (fieldset + legend), so the label sits on the border.
    // The expected result is a <fieldset class="flow-box"> with a <legend class="flow-box-label"> as its first child.
    [Fact]
    public void TwoInputs_BoxIsFieldsetWithLegend()
    {
        // Arrange and Act: draw the Rotor tree
        var component = DrawTree(RotorTree);

        // Assert: what must come out
        foreach (var box in component.FindAll(".flow-box"))
        {
            Assert.Equal("FIELDSET", box.TagName);
            var label = box.FirstElementChild!;
            Assert.Equal("LEGEND", label.TagName);
            Assert.True(label.ClassList.Contains("flow-box-label"));
        }
    }
//End of Fieldset Test

//This test is used to test the group box labels, 20 Rotors per minute (your choice: item + rate).
    // From Spec example 3: 100 Iron Rod and 500 Screw. The expected result is the labels in recipe order:
    // "Iron Rod · 100/min" on the left, "Screw · 500/min" on the right.
    [Fact]
    public void TwoInputs_BoxLabelsShowItemAndRateInRecipeOrder()
    {
        // Arrange and Act: draw the Rotor tree
        var component = DrawTree(RotorTree);

        // Assert: what must come out
        var labels = component.FindAll(".flow-box-label").Select(label => label.TextContent.Trim()).ToList();
        Assert.Equal(["Iron Rod · 100/min", "Screw · 500/min"], labels);
    }
//End of Box Labels Test

//This test is used to test that the box label uses a dot for decimals, even on a German computer.
    // 25 Iron Plates per minute need 37.5 Iron Ingot (Spec example 5). Here it is put into a made-up two-input step, only to check the label.
    // The expected result is "37.5/min" in the label (not "37,5/min").
    [Fact]
    public void BoxLabel_UsesDotForDecimals_OnAnyComputer()
    {
        // Arrange: pretend this computer is German, and make a small tree with a 37.5 input
        var oldCulture = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = new CultureInfo("de-DE");
        try
        {
            var tree = Node(new Step(TestItems.Rotor, Machine.Assembler, 2, [new RecipeInput(TestItems.IronIngot, 37.5), new RecipeInput(TestItems.IronOre, 37.5)], 8),
                Node(new Step(TestItems.IronIngot, Machine.Smelter, 2, [new RecipeInput(TestItems.IronOre, 37.5)], 37.5),
                    Node(new Step(TestItems.IronOre, Machine.Miner, 2, [], 37.5))),
                Node(new Step(TestItems.IronOre, Machine.Miner, 2, [], 37.5)));

            // Act: draw it
            var component = DrawTree(tree);

            // Assert: what must come out
            Assert.Contains("37.5/min", component.Find(".flow-box-label").TextContent);
        }
        finally
        {
            // Put the computer language back, so other tests are not changed
            CultureInfo.CurrentCulture = oldCulture;
        }
    }
//End of Box Label Dot Test

//This test is used to test that each group box holds its own whole flow, 20 Rotors per minute.
    // From Spec example 3: the Iron Rod flow has 3 steps, the Screw flow has 4 (it has its own Iron Rod).
    // The expected result is the item lines inside each box, ore at the top.
    [Fact]
    public void TwoInputs_EachBoxHoldsItsOwnFlowOreFirst()
    {
        // Arrange and Act: draw the Rotor tree
        var component = DrawTree(RotorTree);

        // Assert: what must come out
        var boxes = component.FindAll(".flow-box");
        string[] left = ["Iron Ore", "Iron Ingot", "Iron Rod"];
        string[] right = ["Iron Ore", "Iron Ingot", "Iron Rod", "Screw"];
        var leftLines = OutputLines(boxes[0]);
        var rightLines = OutputLines(boxes[1]);
        Assert.Equal(left.Length, leftLines.Count);
        Assert.Equal(right.Length, rightLines.Count);
        for (int i = 0; i < left.Length; i++)
        {
            Assert.Contains(left[i], leftLines[i]);
        }
        for (int i = 0; i < right.Length; i++)
        {
            Assert.Contains(right[i], rightLines[i]);
        }
    }
//End of Own Flow Test

//This test is used to test the order of the parts of the Rotor branch: boxes on top, join belt, then the Assembler step.
    // The expected result is flow-boxes, belt-join, flow-step.
    [Fact]
    public void TwoInputs_BoxesThenJoinBeltThenMachine()
    {
        // Arrange and Act: draw the Rotor tree
        var component = DrawTree(RotorTree);

        // Assert: what must come out (the first .flow-branch is the root, the Rotor)
        var root = component.Find(".flow-branch");
        var parts = root.Children.Select(part => part.ClassList[0]).ToList();
        Assert.Equal(["flow-boxes", "belt-join", "flow-step"], parts);
    }
//End of Join Order Test

//This test is used to test that the Assembler step is outside the boxes and is the last, highlighted step.
    // The expected result is the last FlowStep is Rotor with IsLast, and no .step-output--final inside a box.
    [Fact]
    public void TwoInputs_AssemblerIsTheLastStepUnderTheBoxes()
    {
        // Arrange and Act: draw the Rotor tree
        var component = DrawTree(RotorTree);

        // Assert: what must come out
        var steps = component.FindComponents<FlowStep>();
        Assert.Equal(TestItems.Rotor, steps[^1].Instance.Step.Item);
        Assert.True(steps[^1].Instance.IsLast);
        Assert.Single(steps, step => step.Instance.IsLast);
        Assert.Empty(component.FindAll(".flow-box .step-output--final"));
    }
//End of Assembler Last Test

//This test is used to test which steps are "first" (no splitter belt on top), 20 Rotors per minute.
    // The expected result is only the two Iron Ore steps (the Miners at the top of each box).
    [Fact]
    public void TwoInputs_OnlyTheOresAreFirst()
    {
        // Arrange and Act: draw the Rotor tree
        var component = DrawTree(RotorTree);

        // Assert: what must come out
        var firstSteps = component.FindComponents<FlowStep>().Where(step => step.Instance.IsFirst).ToList();
        Assert.Equal(2, firstSteps.Count);
        Assert.All(firstSteps, step => Assert.Equal(TestItems.IronOre, step.Instance.Step.Item));
    }
//End of Ores First Test

//This test is used to test an item that comes out of MORE THAN ONE recipe in the real file (new in week 6, two-output recipes).
    // Found on the page: Battery crashed with "MoreThanOneMatch", because Water comes out of 4 recipes.
    // The page must give FlowStep the SAME recipe the Calculator used: the FIRST one in the file (like FindRecipe).
    // No hand numbers: the step is ONE machine of that first recipe, with the recipe's own rates.
    // The expected result is no crash, and FlowStep gets exactly that first recipe.
    [Theory]
    [InlineData(nameof(TestItems.Water))]
    [InlineData(nameof(TestItems.Silica))]
    [InlineData(nameof(TestItems.HeavyOilResidue))]
    [InlineData(nameof(TestItems.SulfuricAcid))]
    [InlineData(nameof(TestItems.CompactedCoal))]
    [InlineData(nameof(TestItems.DarkMatterResidue))]
    public void SharedItem_GivesFlowStepTheFirstRecipe(string itemName)
    {
        // Arrange: the items from their names (an attribute can only hold text)
        var item = TestItems.Get(itemName);

        // Arrange: the first recipe that makes the item, and one machine of it as the step
        var expected = AllRecipes.First(recipe => recipe.Outputs.Any(output => output.Item == item));
        var step = new Step(item, expected.Machine, 1, expected.Inputs, expected.PerMinuteOf(item));

        // Act: draw the step as the whole flow
        var component = DrawTree(Node(step));

        // Assert: what must come out
        var flowStep = Assert.Single(component.FindComponents<FlowStep>());
        Assert.Same(expected, flowStep.Instance.Recipe);
    }
//End of Shared Item Recipe Test

//This test is used to test that a node quality pick from a Miner deep in the tree reaches the top (week 6, #27).
    // 30 Iron Plates per minute (Spec example 4), now with the Miner on Impure, like Calculate gives it.
    // Every FlowBranch passes OnQualityChanged on, down to the FlowStep of the Miner.
    // The expected result is one QualityPick with the Miner step and Normal.
    [Fact]
    public void Quality_PickInDeepMiner_ReachesTheTop()
    {
        // Arrange: the Iron Plate chain, the Miner is two branches deep
        var miner = new Step(TestItems.IronOre, Machine.Miner, 2, [], 45) { Quality = NodeQuality.Impure };
        var tree =
            Node(new Step(TestItems.IronPlate, Machine.Constructor, 2, [new RecipeInput(TestItems.IronIngot, 45)], 30),
                Node(new Step(TestItems.IronIngot, Machine.Smelter, 2, [new RecipeInput(TestItems.IronOre, 45)], 45),
                    Node(miner)));
        var picks = new List<QualityPick>();
        var component = Render<FlowBranch>(parameters => parameters
            .Add(p => p.Node, tree)
            .Add(p => p.Recipes, AllRecipes)
            .Add(p => p.IsLast, true)
            .Add(p => p.OnQualityChanged, (QualityPick pick) => picks.Add(pick)));

        // Act: the user picks Normal on the only dropdown (the Miner)
        component.Find(".node-quality-select").Change("Normal");

        // Assert: what must come out
        var pick = Assert.Single(picks);
        Assert.Same(miner, pick.Step);
        Assert.Equal(NodeQuality.Normal, pick.Quality);
    }
//End of Deep Pick Test

//This test is used to test that the levels reach every step of the tree (week 7, #33; week 8: belt and pipe).
    // 20 Rotors per minute (Spec example 3): 8 steps in two boxes, some of them 3 branches deep.
    // Every FlowBranch passes Levels on, down to every FlowStep.
    // The expected result is every FlowStep has belt Mk.2 and pipe Mk.2.
    // Assert.Equal works on a record: two LineLevels with the same Belt and Pipe are equal (value equality).
    [Fact]
    public void Levels_ReachEveryStep()
    {
        // Arrange and Act: draw the Rotor tree with belt Mk.2 and pipe Mk.2
        var component = Render<FlowBranch>(parameters => parameters
            .Add(p => p.Node, RotorTree)
            .Add(p => p.Recipes, AllRecipes)
            .Add(p => p.IsLast, true)
            .Add(p => p.Levels, TestLevels.BeltMk2PipeMk2));

        // Assert: what must come out
        var steps = component.FindComponents<FlowStep>();
        Assert.Equal(8, steps.Count);
        Assert.All(steps, step => Assert.Equal(TestLevels.BeltMk2PipeMk2, step.Instance.Levels));
    }
//End of Levels Tree Test

    // Week 8 (#38, tests by Claude): [Parameter] Func<Step, string?>? FromBelt asks the page "which main belt feeds
    // this step?" for every step. FlowBranch passes it on and gives every FlowStep its own answer (FlowStep.FromBelt).
    // Here the answer is made up by the test: every Miner step is fed, every other step is not.

    // The made-up answer: a text for a Miner step, null for every other step.
    private static string? EveryMinerIsFed(Step step) => step.Machine == Machine.Miner ? $"From Iron Ore main belt 1 · {step.OutputPerMinute}" : null;

//This test is used to test that the answer reaches the Miners deep in the tree: 20 Rotors (Spec example 3).
    // The two Miners are 3 and 4 branches deep, in the two boxes.
    // The expected result is 2 boxes, and every FlowStep has the answer for its own step.
    [Fact]
    public void FromBelt_ReachesEveryStep()
    {
        // Arrange and Act: draw the Rotor tree, every Miner is fed
        var component = Render<FlowBranch>(parameters => parameters
            .Add(p => p.Node, RotorTree)
            .Add(p => p.Recipes, AllRecipes)
            .Add(p => p.IsLast, true)
            .Add(p => p.FromBelt, EveryMinerIsFed));

        // Assert: what must come out
        Assert.Equal(2, component.FindAll(".from-belt").Count);
        var steps = component.FindComponents<FlowStep>();
        Assert.Equal(8, steps.Count);
        Assert.All(steps, step => Assert.Equal(EveryMinerIsFed(step.Instance.Step), step.Instance.FromBelt));
    }
//End of From Belt Tree Test

//This test is used to test a tree with no FromBelt (fluids, or the old tests).
    // The expected result is no box at all, and every FlowStep has FromBelt null.
    [Fact]
    public void FromBelt_NotGiven_NoBoxes()
    {
        // Arrange and Act: draw the Rotor tree without FromBelt
        var component = DrawTree(RotorTree);

        // Assert: what must come out
        Assert.Empty(component.FindAll(".from-belt"));
        Assert.All(component.FindComponents<FlowStep>(), step => Assert.Null(step.Instance.FromBelt));
    }
//End of No From Belt Tree Test

    // Week 8 (#39, tests by Claude): Spec.md (Web Page, Colours).
    //   [Parameter] Func<Step, int>? FromBeltColor   asks the page for the colour of every step's splitter, like FromBelt
    //   [Parameter] int OutputColor                  the colour of the flow's output: only the top step gets it
    //   [Parameter] EventCallback<int> OnOutputColorChanged   a pick in the palette of the output, up to the page
    // Here the From colours are made up by the test: a Miner step gets colour 2 (on the Iron Rod side 3), others 0.

    // The made-up colours: 2 for the Miner with 100 Iron Ore, 3 for the Miner with 125, 0 for every other step.
    private static int MinerColor(Step step) => step.Machine == Machine.Miner ? (step.OutputPerMinute == 100 ? 2 : 3) : 0;

//This test is used to test that the From colour reaches every step of the tree: 20 Rotors (Spec example 3).
    // The expected result is every FlowStep has the colour for its own step: the two Miners 2 and 3, all others 0.
    [Fact]
    public void FromBeltColor_ReachesEveryStep()
    {
        // Arrange and Act: draw the Rotor tree, every Miner is fed and has a colour
        var component = Render<FlowBranch>(parameters => parameters
            .Add(p => p.Node, RotorTree)
            .Add(p => p.Recipes, AllRecipes)
            .Add(p => p.IsLast, true)
            .Add(p => p.FromBelt, EveryMinerIsFed)
            .Add(p => p.FromBeltColor, MinerColor));

        // Assert: what must come out
        var steps = component.FindComponents<FlowStep>();
        Assert.Equal(8, steps.Count);
        Assert.All(steps, step => Assert.Equal(MinerColor(step.Instance.Step), step.Instance.FromBeltColor));
        Assert.Equal(2, component.FindAll(".from-belt[class*='palette-']").Count);
    }
//End of From Color Tree Test

    // Week 8 (ore box and belt colours, tests by Claude): Spec.md (Web Page, Colours), the ore box.
    // The ore box is the group box right around a "From ..." box. It gets the class palette-N of its splitter,
    // and then app.css colours its border and its label. Every other group box has no palette class: it stays grey.

    // The made-up colours for Steel Ingot: 1 for the Iron Ore Miner, 2 for the Coal Miner, 0 for every other step.
    private static int OreColor(Step step) => step.Item == TestItems.IronOre ? 1 : step.Item == TestItems.Coal ? 2 : 0;

//This test is used to test that an ore box gets the colour of its splitter: 45 Steel Ingots, Iron Ore colour 1, Coal colour 2.
    // The expected result is the Iron Ore box has the class palette-1 and the Coal box has palette-2.
    [Fact]
    public void FromBeltColor_OreBoxes_GetTheColor()
    {
        // Arrange and Act: draw the Steel Ingot tree, both Miners are fed and have a colour
        var component = Render<FlowBranch>(parameters => parameters
            .Add(p => p.Node, SteelIngotTree)
            .Add(p => p.Recipes, AllRecipes)
            .Add(p => p.IsLast, true)
            .Add(p => p.FromBelt, EveryMinerIsFed)
            .Add(p => p.FromBeltColor, OreColor));

        // Assert: what must come out
        var boxes = component.FindAll(".flow-box");
        Assert.Equal(2, boxes.Count);
        Assert.Equal(["flow-box", "palette-1"], boxes[0].ClassList);
        Assert.Equal(["flow-box", "palette-2"], boxes[1].ClassList);
    }
//End of Ore Box Color Test

//This test is used to test that a box of any other item gets no colour: 20 Rotors, the boxes are Iron Rod and Screw.
    // Their Miners deep inside have colour 2 and 3, but that colour is only for a box right around a "From ..." box.
    // The expected result is 2 boxes with no palette class.
    [Fact]
    public void FromBeltColor_OtherBoxes_NoColor()
    {
        // Arrange and Act: draw the Rotor tree, every Miner is fed and has a colour
        var component = Render<FlowBranch>(parameters => parameters
            .Add(p => p.Node, RotorTree)
            .Add(p => p.Recipes, AllRecipes)
            .Add(p => p.IsLast, true)
            .Add(p => p.FromBelt, EveryMinerIsFed)
            .Add(p => p.FromBeltColor, MinerColor));

        // Assert: what must come out
        var boxes = component.FindAll(".flow-box");
        Assert.Equal(2, boxes.Count);
        Assert.All(boxes, box => Assert.Equal(["flow-box"], box.ClassList));
    }
//End of Other Box No Color Test

//This test is used to test ore boxes when the page gives no colours: 45 Steel Ingots, no FromBeltColor.
    // The expected result is 2 boxes with no palette class (also not palette-0).
    [Fact]
    public void FromBeltColor_NotGiven_BoxesHaveNoColor()
    {
        // Arrange and Act: draw the Steel Ingot tree without FromBeltColor
        var component = DrawTree(SteelIngotTree);

        // Assert: what must come out
        var boxes = component.FindAll(".flow-box");
        Assert.Equal(2, boxes.Count);
        Assert.All(boxes, box => Assert.Equal(["flow-box"], box.ClassList));
    }
//End of No Color Boxes Test

//This test is used to test that only the item the user asked for gets the output colour: 20 Rotors, colour 5.
    // The expected result is the Rotor step has 5, the 7 steps above it have 0, and there is only one dot.
    [Fact]
    public void OutputColor_OnlyTheTopStep()
    {
        // Arrange and Act: draw the Rotor tree with output colour 5
        var component = Render<FlowBranch>(parameters => parameters
            .Add(p => p.Node, RotorTree)
            .Add(p => p.Recipes, AllRecipes)
            .Add(p => p.IsLast, true)
            .Add(p => p.OutputColor, 5));

        // Assert: what must come out
        var steps = component.FindComponents<FlowStep>();
        Assert.Equal([0, 0, 0, 0, 0, 0, 0, 5], steps.Select(step => step.Instance.OutputColor));
        Assert.Equal(5, Assert.Single(component.FindComponents<ColorDot>()).Instance.Color);
    }
//End of Output Color Top Test

//This test is used to test that a pick in the palette of the output reaches the page: 20 Rotors, colour 5, pick 8.
    // The expected result is one pick with 8.
    [Fact]
    public void OutputColor_PickReachesTheTop()
    {
        // Arrange: draw the Rotor tree with output colour 5, keep every pick
        var picks = new List<int>();
        var component = Render<FlowBranch>(parameters => parameters
            .Add(p => p.Node, RotorTree)
            .Add(p => p.Recipes, AllRecipes)
            .Add(p => p.IsLast, true)
            .Add(p => p.OutputColor, 5)
            .Add(p => p.OnOutputColorChanged, (int pick) => picks.Add(pick)));

        // Act: the user opens the palette of the output and clicks colour 8
        component.Find(".step-output--final .color-dot").Click();
        component.FindAll(".step-output--final .color-swatch")[7].Click();

        // Assert: what must come out
        Assert.Equal([8], picks);
    }
//End of Output Pick Top Test
}
