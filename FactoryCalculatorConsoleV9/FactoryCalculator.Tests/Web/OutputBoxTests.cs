// These tests were written by Claude (week 9, #44, step 7a). Claude also writes OutputBox.razor (layout).
// Spec.md (Web Page, Manifold for every item): the output is a box at the bottom of the page with the item you asked
// for and its belt load. When the output is over its line speed, the box shows a warning (Jiya's BeltText.OutputWarning),
// so these tests are red until Jiya's step 6c.
// OutputBox is a component in Web (folder Components, namespace FactoryCalculator.Web.Components) with
//   [Parameter] MainLine Output                  the output line (ManifoldPlan.Output): its item and PerMinute (= wanted)
//   [Parameter] LineLevels Levels                for the load and the warning
//   [Parameter] int Color                        the colour of the output (1 to 8, 0 = none)
//   [Parameter] EventCallback<int> OnColorChanged   a pick in the palette of the output
// CSS classes the tests look for:
//   .output-box       the box, with the class palette-N and data-color="N" when it has a colour
//   .output-item      "Screw · 100/min" (DisplayName, RateText)
//   .output-load      "100 / 60" (BeltText.Load)
//   .output-warning   the warning (BeltText.OutputWarning), only when there is one
// Numbers: the 100 Screw plan of issue #44 and hand example 14 (Jiya's).
using Bunit;
using FactoryCalculator.Core.Enums;
using FactoryCalculator.Core.Models;
using FactoryCalculator.Web.Components;

namespace FactoryCalculator.Tests.Web;

public class OutputBoxTests : BunitContext
{
    // 100 Screw on Mk.1: Constructor 1, 2 (40) and 3 (20) on one line of 100, no users.
    private static readonly MainLine ScrewOutput = new(TestItems.Screw, 1, 100,
        [new LineMaker(Machine.Constructor, null, new MachineTile(1, 1.0, [new RecipeInput(TestItems.IronRod, 10)], 40)),
         new LineMaker(Machine.Constructor, null, new MachineTile(2, 1.0, [new RecipeInput(TestItems.IronRod, 10)], 40)),
         new LineMaker(Machine.Constructor, null, new MachineTile(3, 0.5, [new RecipeInput(TestItems.IronRod, 5)], 20))],
        []);

    // Hand example 14: 60 Iron Plate on Mk.1, Constructor 1, 2, 3 (20 each), no users.
    private static readonly MainLine IronPlateOutput = new(TestItems.IronPlate, 1, 60,
        [new LineMaker(Machine.Constructor, null, new MachineTile(1, 1.0, [new RecipeInput(TestItems.IronIngot, 30)], 20)),
         new LineMaker(Machine.Constructor, null, new MachineTile(2, 1.0, [new RecipeInput(TestItems.IronIngot, 30)], 20)),
         new LineMaker(Machine.Constructor, null, new MachineTile(3, 1.0, [new RecipeInput(TestItems.IronIngot, 30)], 20))],
        []);

    // The fluid example of the Spec: 400 Water on a Mk.1 pipe (300). Made up by Claude: 4 Water Extractors (120, 120, 120, 40).
    private static readonly MainLine WaterOutput = new(TestItems.Water, 1, 400,
        [new LineMaker(Machine.WaterExtractor, null, new MachineTile(1, 1.0, [], 120)),
         new LineMaker(Machine.WaterExtractor, null, new MachineTile(2, 1.0, [], 120)),
         new LineMaker(Machine.WaterExtractor, null, new MachineTile(3, 1.0, [], 120)),
         new LineMaker(Machine.WaterExtractor, null, new MachineTile(4, 40.0 / 120, [], 40))],
        []);

    // Draws one output box on Mk.1, with this colour, and keeps every colour pick it sends.
    private IRenderedComponent<OutputBox> RenderBox(MainLine output, int color, List<int> picks)
    {
        return Render<OutputBox>(parameters => parameters
            .Add(p => p.Output, output)
            .Add(p => p.Levels, TestLevels.BeltMk1PipeMk1)
            .Add(p => p.Color, color)
            .Add(p => p.OnColorChanged, (int pick) => picks.Add(pick)));
    }

    // The text of one element with all spaces and line breaks squeezed to one space.
    private static string Squeeze(string text) => string.Join(" ", text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

//This test is used to test the item and the load of the output of 100 Screw on Mk.1.
    // From Spec.md: "Screw · 100/min" and "100 / 60".
    [Fact]
    public void ItemAndLoad_Screw100Mk1_Screw100And100Of60()
    {
        // Arrange and Act: draw the output of 100 Screw
        var component = RenderBox(ScrewOutput, 1, []);

        // Assert: what must come out
        Assert.Equal("Screw · 100/min", Squeeze(component.Find(".output-item").TextContent));
        Assert.Equal("100 / 60", component.Find(".output-load").TextContent.Trim());
    }
//End of Output Item And Load Test

//This test is used to test the warning: 100 Screw is more than one Mk.1 belt (60).
    // From Spec.md: "Belt or pipe speed is not sufficient for the output: one Mk.1 belt carries 60 Screw per minute instead of 100."
    [Fact]
    public void Warning_Screw100Mk1_ShowsTheWarning()
    {
        // Arrange and Act: draw the output of 100 Screw
        var component = RenderBox(ScrewOutput, 1, []);

        // Assert: what must come out
        Assert.Equal("Belt or pipe speed is not sufficient for the output: one Mk.1 belt carries 60 Screw per minute instead of 100.",
            Squeeze(component.Find(".output-warning").TextContent));
    }
//End of Output Warning Test

//This test is used to test an output that fits: 60 Iron Plate on one Mk.1 belt (60).
    // The expected result is "60 / 60" and no warning.
    [Fact]
    public void Warning_IronPlate60Mk1_NoWarning()
    {
        // Arrange and Act: draw the output of example 14
        var component = RenderBox(IronPlateOutput, 1, []);

        // Assert: what must come out
        Assert.Equal("60 / 60", component.Find(".output-load").TextContent.Trim());
        Assert.Empty(component.FindAll(".output-warning"));
    }
//End of No Output Warning Test

//This test is used to test the output of a fluid: 400 Water on a Mk.1 pipe (300).
    // From Spec.md: "... one Mk.1 pipe carries 300 m³ Water per minute instead of 400."
    [Fact]
    public void Warning_Water400PipeMk1_PipeWarning()
    {
        // Arrange and Act: draw the output of 400 Water
        var component = RenderBox(WaterOutput, 1, []);

        // Assert: what must come out
        Assert.Equal("Water · 400 m³/min", Squeeze(component.Find(".output-item").TextContent));
        Assert.Equal("400 / 300 m³", component.Find(".output-load").TextContent.Trim());
        Assert.Equal("Belt or pipe speed is not sufficient for the output: one Mk.1 pipe carries 300 m³ Water per minute instead of 400.",
            Squeeze(component.Find(".output-warning").TextContent));
    }
//End of Fluid Output Warning Test

//This test is used to test the colour of the output: a dot in its colour, and the colour tags on the box.
    // The expected result is a dot with colour 5 ("Colour of the output"), the class palette-5 and data-color "5".
    [Fact]
    public void Color_Color5_DotAndTags()
    {
        // Arrange and Act: draw the output of example 14 with colour 5
        var component = RenderBox(IronPlateOutput, 5, []);

        // Assert: what must come out
        var dot = component.FindComponent<ColorDot>();
        Assert.Equal(5, dot.Instance.Color);
        Assert.Equal("Colour of the output", dot.Instance.Label);
        var box = component.Find(".output-box");
        Assert.True(box.ClassList.Contains("palette-5"));
        Assert.Equal("5", box.GetAttribute("data-color"));
    }
//End of Output Color Test

//This test is used to test an output with no colour (0).
    // The expected result is no dot and no data-color.
    [Fact]
    public void Color_NoColor_NoDotAndNoTag()
    {
        // Arrange and Act: draw the output of example 14 with no colour
        var component = RenderBox(IronPlateOutput, 0, []);

        // Assert: what must come out
        Assert.Empty(component.FindComponents<ColorDot>());
        Assert.Null(component.Find(".output-box").GetAttribute("data-color"));
    }
//End of No Output Color Test

//This test is used to test a pick: the user picks colour 2 in the palette of the output.
    // The expected result is one pick: 2.
    [Fact]
    public void Color_PickColor2_SendsIt()
    {
        // Arrange: draw the output of example 14 with colour 5
        var picks = new List<int>();
        var component = RenderBox(IronPlateOutput, 5, picks);

        // Act: the user opens the palette and clicks colour 2
        component.Find(".color-dot").Click();
        component.FindAll(".color-swatch")[1].Click();

        // Assert: what must come out
        Assert.Equal([2], picks);
    }
//End of Output Color Pick Test
}
