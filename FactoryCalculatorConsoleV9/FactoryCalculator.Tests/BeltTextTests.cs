// These tests were written by Claude as the "teammate", before the code exists (week 7, #33).
// Jiya writes BeltText.Option and BeltText.Load (Core, namespace FactoryCalculator.Core.Display) to make them pass.
// Spec.md (Week 8, belt and pipe split): a belt option shows the level and the belt speed, like "Mk.1 · 60/min",
// a pipe option shows the level and the pipe speed, like "Mk.1 · 300 m³/min".
// Every step shows its belt load: Output per minute / Line speed, like "45 / 60" or "75 / 300 m³".
// Numbers use "0.##" with CultureInfo.InvariantCulture (like RateText).
// Numbers: the speeds from Spec.md and the examples written in Spec.md (no hand calculation).
using System.Globalization;
using FactoryCalculator.Core.Display;
using FactoryCalculator.Core.Enums;
using FactoryCalculator.Core.Models;

namespace FactoryCalculator.Tests;

public class BeltTextTests
{
//This test is used to test the text of an option in the belt level dropdown.
    // The expected result is the level with a dot and the belt speed, no pipe (the pipe has its own dropdown).
    [Theory]
    [InlineData(BeltLevel.Mk1, "Mk.1 · 60/min")]
    [InlineData(BeltLevel.Mk2, "Mk.2 · 120/min")]
    [InlineData(BeltLevel.Mk3, "Mk.3 · 270/min")]
    [InlineData(BeltLevel.Mk6, "Mk.6 · 1200/min")]
    public void Option_EachBeltLevel_ShowsBeltSpeed(BeltLevel level, string expected)
    {
        // Act: write the option as text
        var result = BeltText.Option(level);

        // Assert: what must come out
        Assert.Equal(expected, result);
    }
//End of Belt Option Test

//This test is used to test the text of an option in the pipe level dropdown.
    // The expected result is the level with a dot and the pipe speed with " m³/min".
    // Option has two versions now (an overload): C# picks this one because level is a PipeLevel.
    [Theory]
    [InlineData(PipeLevel.Mk1, "Mk.1 · 300 m³/min")]
    [InlineData(PipeLevel.Mk2, "Mk.2 · 600 m³/min")]
    public void Option_EachPipeLevel_ShowsPipeSpeed(PipeLevel level, string expected)
    {
        // Act: write the option as text
        var result = BeltText.Option(level);

        // Assert: what must come out
        Assert.Equal(expected, result);
    }
//End of Pipe Option Test

//This test is used to test the belt load of a solid item.
    // The expected result is the number, " / " and the belt speed, with no unit.
    // Week 8 (belt and pipe split): Load gets both levels (LineLevels), a solid uses the belt level.
    [Theory]
    [InlineData(nameof(TestItems.IronIngot), 45, BeltLevel.Mk1, PipeLevel.Mk1, "45 / 60")]
    [InlineData(nameof(TestItems.IronIngot), 37.5, BeltLevel.Mk1, PipeLevel.Mk1, "37.5 / 60")]
    [InlineData(nameof(TestItems.Screw), 100, BeltLevel.Mk3, PipeLevel.Mk2, "100 / 270")]
    public void Load_Solid_ShowsBeltSpeed(string itemName, double perMinute, BeltLevel belt, PipeLevel pipe, string expected)
    {
        // Arrange: the item from its name (an attribute can only hold text) and both levels
        var item = TestItems.Get(itemName);
        var levels = new LineLevels(belt, pipe);

        // Act: write the belt load as text
        var result = BeltText.Load(item, perMinute, levels);

        // Assert: what must come out
        Assert.Equal(expected, result);
    }
//End of Solid Load Test

//This test is used to test the belt load of a fluid item.
    // The expected result is the number, " / ", the speed of the pipe level and " m³", whatever the belt level is.
    // Week 8 (belt and pipe split): Crude Oil on belt Mk.6 with pipe Mk.1 shows 300, not 600.
    [Theory]
    [InlineData(nameof(TestItems.CrudeOil), 75, BeltLevel.Mk1, PipeLevel.Mk1, "75 / 300 m³")]
    [InlineData(nameof(TestItems.Water), 120, BeltLevel.Mk4, PipeLevel.Mk2, "120 / 600 m³")]
    [InlineData(nameof(TestItems.CrudeOil), 75, BeltLevel.Mk6, PipeLevel.Mk1, "75 / 300 m³")]
    public void Load_Fluid_ShowsPipeSpeedInCubicMeters(string itemName, double perMinute, BeltLevel belt, PipeLevel pipe, string expected)
    {
        // Arrange: the item from its name (an attribute can only hold text) and both levels
        var item = TestItems.Get(itemName);
        var levels = new LineLevels(belt, pipe);

        // Act: write the belt load as text
        var result = BeltText.Load(item, perMinute, levels);

        // Assert: what must come out
        Assert.Equal(expected, result);
    }
//End of Fluid Load Test

//This test is used to test that the belt load uses a dot on any computer (like RateText).
    // The expected result is "37.5 / 60" also on a German computer (where 37,5 is normal).
    [Fact]
    public void Load_UsesDot_OnAnyComputer()
    {
        // Arrange: pretend the computer is German
        var oldCulture = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = new CultureInfo("de-DE");
        try
        {
            // Act: write the belt load as text
            var result = BeltText.Load(TestItems.IronIngot, 37.5, TestLevels.BeltMk1PipeMk1);

            // Assert: what must come out
            Assert.Equal("37.5 / 60", result);
        }
        finally
        {
            CultureInfo.CurrentCulture = oldCulture;
        }
    }
//End of Dot Test

    // Week 8 (#38, tests by Claude, Jiya writes BeltText.MainBeltName and BeltText.Splitter):
    // Spec.md (Web Page, Manifold): a main belt is called like "Iron Ore main belt 1", the number counts only the
    // main belts of that ore. Every input has "Splitter 1", "Splitter 2", ..., the last input has "End of belt".
    // The belts here are made by hand (only Ore, Number and Feeds matter for the texts).

    // A main belt with these feeds and no Miners.
    private static MainBelt Belt(Item ore, int number, params BeltFeed[] feeds) => new(ore, number, feeds.Sum(feed => feed.PerMinute), [], [.. feeds]);

//This test is used to test the name of a main belt.
    // The expected result is the ore with spaces, " main belt " and the number.
    [Fact]
    public void MainBeltName_IronOreBelt1_IsIronOreMainBelt1()
    {
        // Arrange: Iron Ore main belt 1 of hand example 13
        var belt = Belt(TestItems.IronOre, 1, new BeltFeed(0, 3, 12.5), new BeltFeed(1, 3, 12.5));

        // Act: write the name
        var result = BeltText.MainBeltName(belt);

        // Assert: what must come out
        Assert.Equal("Iron Ore main belt 1", result);
    }
//End of Main Belt Name Test

//This test is used to test the name of a second main belt of another ore.
    // The expected result is "Coal main belt 2": the number is the belt's own number.
    [Fact]
    public void MainBeltName_CoalBelt2_IsCoalMainBelt2()
    {
        // Arrange: Coal main belt 2
        var belt = Belt(TestItems.Coal, 2, new BeltFeed(1, 2, 30));

        // Act: write the name
        var result = BeltText.MainBeltName(belt);

        // Assert: what must come out
        Assert.Equal("Coal main belt 2", result);
    }
//End of Second Main Belt Name Test

//This test is used to test the splitters of hand example 13: 2 inputs on one main belt.
    // From Spec example 13: Splitter 1 → flow 1, End of belt → flow 2.
    [Fact]
    public void Splitter_HandExample13_Splitter1ThenEndOfBelt()
    {
        // Arrange: Iron Ore main belt 1 of hand example 13
        var belt = Belt(TestItems.IronOre, 1, new BeltFeed(0, 3, 12.5), new BeltFeed(1, 3, 12.5));

        // Act: write the splitter of every feed
        var result = belt.Feeds.Select(feed => BeltText.Splitter(belt, feed)).ToList();

        // Assert: what must come out
        Assert.Equal(["Splitter 1", "End of belt"], result);
    }
//End of Example 13 Splitter Test

//This test is used to test 4 inputs on one main belt (Spec example 10 with the manifold, see ManifoldTests).
    // The expected result is 3 splitters and the end of the belt.
    [Fact]
    public void Splitter_FourInputs_ThreeSplittersThenEndOfBelt()
    {
        // Arrange: the Iron Ore main belt of 2 flows of 2 Rotor (2 inputs per flow)
        var belt = Belt(TestItems.IronOre, 1, new BeltFeed(0, 3, 10), new BeltFeed(0, 7, 12.5), new BeltFeed(1, 3, 10), new BeltFeed(1, 7, 12.5));

        // Act: write the splitter of every feed
        var result = belt.Feeds.Select(feed => BeltText.Splitter(belt, feed)).ToList();

        // Assert: what must come out
        Assert.Equal(["Splitter 1", "Splitter 2", "Splitter 3", "End of belt"], result);
    }
//End of Four Inputs Splitter Test

//This test is used to test a main belt with only one input ("Parallel flows" with 1 flow).
    // The only input is also the last one, so it takes the end of the belt: no splitter at all.
    [Fact]
    public void Splitter_OnlyOneInput_IsEndOfBelt()
    {
        // Arrange: 50 Screw on Mk.1 is 1 flow with 1 input
        var belt = Belt(TestItems.IronOre, 1, new BeltFeed(0, 3, 12.5));

        // Act: write the splitter of the only feed
        var result = BeltText.Splitter(belt, belt.Feeds[0]);

        // Assert: what must come out
        Assert.Equal("End of belt", result);
    }
//End of One Input Splitter Test

//This test is used to test that the feed is found by its values, not by "the same object".
    // A record compares by value: new BeltFeed(1, 3, 12.5) is equal to the one inside the belt.
    // The expected result is "End of belt" for the second feed of hand example 13.
    [Fact]
    public void Splitter_FeedWithTheSameValues_IsFound()
    {
        // Arrange: Iron Ore main belt 1 of hand example 13, and a new feed with the values of the second one
        var belt = Belt(TestItems.IronOre, 1, new BeltFeed(0, 3, 12.5), new BeltFeed(1, 3, 12.5));
        var sameValues = new BeltFeed(1, 3, 12.5);

        // Act: write the splitter of the new feed
        var result = BeltText.Splitter(belt, sameValues);

        // Assert: what must come out
        Assert.Equal("End of belt", result);
    }
//End of Same Values Splitter Test

    // ===== Week 9 (#44, tests by Claude, Jiya writes LineName, Splitter, Merger and OutputWarning) =====
    // Spec.md (Web Page, Manifold for every item): "Iron Rod main belt 1", "Water main pipe 1", "Splitter 1", ...,
    // "End of belt" / "End of pipe" for the last user, "Merger 1", ... (the first maker starts the line: no merger),
    // and the warning of the output box when the output is over its line speed.
    // The lines here are made by hand (only Item, Number, PerMinute, Makers and Users matter for the texts).

    // A main line with these users and these makers.
    private static MainLine Line(Item item, int number, double perMinute, List<LineUser> users, List<LineMaker> makers) => new(item, number, perMinute, makers, users);

    // A maker with only a number (the texts do not need more).
    private static LineMaker Maker(int number) => new(Machine.Constructor, null, new MachineTile(number, 1.0, [], 0));

//This test is used to test the name of a main belt of a solid item.
    // The expected result is the item with spaces, " main belt " and the number.
    [Fact]
    public void LineName_IronRodBelt1_IsIronRodMainBelt1()
    {
        // Arrange: Iron Rod main belt 1
        var line = Line(TestItems.IronRod, 1, 25, [], []);

        // Act: write the name
        var result = BeltText.LineName(line);

        // Assert: what must come out
        Assert.Equal("Iron Rod main belt 1", result);
    }
//End of Line Name Belt Test

//This test is used to test the name of a main pipe of a fluid.
    // Water is a fluid, so it has a main pipe: "Water main pipe 2".
    [Fact]
    public void LineName_WaterPipe2_IsWaterMainPipe2()
    {
        // Arrange: Water main pipe 2
        var line = Line(TestItems.Water, 2, 120, [], []);

        // Act: write the name
        var result = BeltText.LineName(line);

        // Assert: what must come out
        Assert.Equal("Water main pipe 2", result);
    }
//End of Line Name Pipe Test

//This test is used to test the splitters of the 3 Screw Constructors on the Iron Rod belt (Jiya's drawing).
    // The expected result is 2 splitters and the end of the belt.
    [Fact]
    public void Splitter_ThreeUsers_TwoSplittersThenEndOfBelt()
    {
        // Arrange: Iron Rod main belt 1 with 3 Screw Constructors as users
        var line = Line(TestItems.IronRod, 1, 25, [new(TestItems.Screw, 1, 10), new(TestItems.Screw, 2, 10), new(TestItems.Screw, 3, 5)], []);

        // Act: write the splitter of every user
        var result = line.Users.Select(user => BeltText.Splitter(line, user)).ToList();

        // Assert: what must come out
        Assert.Equal(["Splitter 1", "Splitter 2", "End of belt"], result);
    }
//End of Three Users Splitter Test

//This test is used to test the end of a main pipe: a fluid has "End of pipe", not "End of belt".
    [Fact]
    public void Splitter_CrudeOilPipe_EndsWithEndOfPipe()
    {
        // Arrange: Crude Oil main pipe 1 with 2 Refineries as users
        var line = Line(TestItems.CrudeOil, 1, 60, [new(TestItems.Plastic, 1, 30), new(TestItems.Plastic, 2, 30)], []);

        // Act: write the splitter of every user
        var result = line.Users.Select(user => BeltText.Splitter(line, user)).ToList();

        // Assert: what must come out
        Assert.Equal(["Splitter 1", "End of pipe"], result);
    }
//End of End Of Pipe Splitter Test

//This test is used to test the mergers of 3 makers (the 3 Screw Constructors on the output).
    // The first maker starts the line, so it has no merger (null). Then "Merger 1" and "Merger 2".
    [Fact]
    public void Merger_ThreeMakers_NoMergerThenMerger1AndMerger2()
    {
        // Arrange: the Screw output line with 3 makers
        var line = Line(TestItems.Screw, 1, 100, [], [Maker(1), Maker(2), Maker(3)]);

        // Act: write the merger of every maker
        var result = line.Makers.Select(maker => BeltText.Merger(line, maker)).ToList();

        // Assert: what must come out
        Assert.Equal([null, "Merger 1", "Merger 2"], result);
    }
//End of Three Makers Merger Test

//This test is used to test an output that fits on its belt: no warning.
    // Example 14: 60 Iron Plate on Mk.1 is 60 / 60, not more than 60, so null.
    [Fact]
    public void OutputWarning_IronPlate60Mk1_IsNull()
    {
        // Arrange: the output line of example 14
        var output = Line(TestItems.IronPlate, 1, 60, [], []);

        // Act: write the warning
        var result = BeltText.OutputWarning(output, TestLevels.BeltMk1PipeMk1);

        // Assert: what must come out
        Assert.Null(result);
    }
//End of No Warning Test

//This test is used to test the warning of 100 Screw on Mk.1 (Spec.md, Web Page: the example of the warning).
    [Fact]
    public void OutputWarning_Screw100Mk1_SaysWhatOneBeltCarries()
    {
        // Arrange: the output line of 100 Screw
        var output = Line(TestItems.Screw, 1, 100, [], []);

        // Act: write the warning
        var result = BeltText.OutputWarning(output, TestLevels.BeltMk1PipeMk1);

        // Assert: what must come out
        Assert.Equal("Belt or pipe speed is not sufficient for the output: one Mk.1 belt carries 60 Screw per minute instead of 100.", result);
    }
//End of Screw Warning Test

//This test is used to test the warning of a fluid on a pipe (Spec.md, Web Page: the example with a fluid).
    // The line speed of a fluid is the pipe speed, with " m³" after it.
    [Fact]
    public void OutputWarning_Water400PipeMk1_SaysWhatOnePipeCarries()
    {
        // Arrange: the output line of 400 Water
        var output = Line(TestItems.Water, 1, 400, [], []);

        // Act: write the warning
        var result = BeltText.OutputWarning(output, TestLevels.BeltMk1PipeMk1);

        // Assert: what must come out
        Assert.Equal("Belt or pipe speed is not sufficient for the output: one Mk.1 pipe carries 300 m³ Water per minute instead of 400.", result);
    }
//End of Water Warning Test
}
