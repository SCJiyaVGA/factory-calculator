using FactoryCalculator.Core.Display;
using FactoryCalculator.Core.Models;
using Xunit;

namespace FactoryCalculator.Tests;

public class SplitterColorsTests
{
    //This test is used to test that no colour is given at the start.
    [Fact]
    public void Start_OutputAndUnknownKeys_AreZero()
    {
        // Arrange: no plan has been remembered
        var colors = new SplitterColors();

        // Act: read the output and different splitter keys
        var output = colors.Output;
        var ore = colors.Of(TestItems.IronOre, TestItems.IronIngot, 1);
        var ingot = colors.Of(TestItems.IronIngot, TestItems.IronPlate, 5);
        var water = colors.Of(TestItems.Water, TestItems.Plastic, 9);

        // Assert: 0 means no colour yet
        Assert.Equal(0, output);
        Assert.Equal(0, ore);
        Assert.Equal(0, ingot);
        Assert.Equal(0, water);
    }
    //End of Start Test

    //This test is used to test the page order and an output that must skip red.
    [Fact]
    public void Remember_FirstPlan_GivesColorsInPageOrderThenOutput8()
    {
        // Arrange: the groups are mixed and line numbers differ from list order
        var plan = Plan(
            Line(TestItems.IronIngot, 2,
                new LineUser(TestItems.IronPlate, 9, 1),
                new LineUser(TestItems.IronPlate, 2, 1)),
            Line(TestItems.IronOre, 2,
                new LineUser(TestItems.IronIngot, 8, 1),
                new LineUser(TestItems.IronIngot, 3, 1)),
            Line(TestItems.IronIngot, 1,
                new LineUser(TestItems.IronPlate, 4, 1)),
            Line(TestItems.IronOre, 1,
                new LineUser(TestItems.IronIngot, 5, 1)));
        var colors = new SplitterColors();

        // Act: remember the first plan
        colors.Remember(plan);

        // Assert: ore group first, then lines and users in their list order
        Assert.Equal(1, colors.Of(TestItems.IronOre, TestItems.IronIngot, 8));
        Assert.Equal(2, colors.Of(TestItems.IronOre, TestItems.IronIngot, 3));
        Assert.Equal(3, colors.Of(TestItems.IronOre, TestItems.IronIngot, 5));
        Assert.Equal(4, colors.Of(TestItems.IronIngot, TestItems.IronPlate, 9));
        Assert.Equal(5, colors.Of(TestItems.IronIngot, TestItems.IronPlate, 2));
        Assert.Equal(6, colors.Of(TestItems.IronIngot, TestItems.IronPlate, 4));
        Assert.Equal(8, colors.Output);
    }
    //End of Page Order Test

    //This test is used to test moving, keeping, adding and removing splitters.
    [Fact]
    public void Remember_SecondPlan_KeepsMovedKeysAndForgetsGoneKeys()
    {
        // Arrange: colours 1, 2 and 3, with output colour 4
        var colors = new SplitterColors();
        colors.Remember(Plan(
            Line(TestItems.IronOre, 1,
                new LineUser(TestItems.IronIngot, 1, 1),
                new LineUser(TestItems.IronIngot, 2, 1),
                new LineUser(TestItems.IronIngot, 3, 1))));

        // Machine 3 moves to another line and another user position.
        // The new machine comes before the kept machines.
        var nextPlan = Plan(
            Line(TestItems.IronOre, 9,
                new LineUser(TestItems.IronIngot, 4, 1),
                new LineUser(TestItems.IronIngot, 3, 1)),
            Line(TestItems.IronOre, 2,
                new LineUser(TestItems.IronIngot, 1, 1)));

        // Act: remember the changed plan
        colors.Remember(nextPlan);

        // Assert: kept colours 1 and 3 plus output 4 leave colour 2 free
        Assert.Equal(1, colors.Of(TestItems.IronOre, TestItems.IronIngot, 1));
        Assert.Equal(3, colors.Of(TestItems.IronOre, TestItems.IronIngot, 3));
        Assert.Equal(2, colors.Of(TestItems.IronOre, TestItems.IronIngot, 4));
        Assert.Equal(0, colors.Of(TestItems.IronOre, TestItems.IronIngot, 2));
        Assert.Equal(4, colors.Output);
    }
    //End of Changed Plan Test

    //This test is used to test all three parts of a splitter key.
    [Fact]
    public void Remember_SameMachineNumber_DifferentItemsHaveDifferentColors()
    {
        // Arrange: the users share a number but differ in line item or Makes
        var plan = Plan(
            Line(TestItems.IronIngot, 1,
                new LineUser(TestItems.IronPlate, 1, 1)),
            Line(TestItems.IronOre, 1,
                new LineUser(TestItems.IronIngot, 1, 1),
                new LineUser(TestItems.IronPlate, 1, 1)));
        var colors = new SplitterColors();

        // Act: remember the keys
        colors.Remember(plan);

        // Assert: changing either item gives a different key
        Assert.Equal(1, colors.Of(TestItems.IronOre, TestItems.IronIngot, 1));
        Assert.Equal(2, colors.Of(TestItems.IronOre, TestItems.IronPlate, 1));
        Assert.Equal(3, colors.Of(TestItems.IronIngot, TestItems.IronPlate, 1));
        Assert.Equal(0, colors.Of(TestItems.IronIngot, TestItems.IronIngot, 1));
        Assert.Equal(0, colors.Of(TestItems.IronOre, TestItems.IronIngot, 2));
    }
    //End of Splitter Key Test

    //This test is used to test that an existing output colour is not given again.
    [Fact]
    public void Remember_SecondPlanWithNoSplitters_KeepsOutputColor()
    {
        // Arrange: two splitters give the output colour 3
        var colors = new SplitterColors();
        colors.Remember(Plan(
            Line(TestItems.IronOre, 1,
                new LineUser(TestItems.IronIngot, 1, 1),
                new LineUser(TestItems.IronIngot, 2, 1))));
        Assert.Equal(3, colors.Output);
        var nextPlan = Plan();

        // Act: remember a plan without splitters
        colors.Remember(nextPlan);

        // Assert: giving the output a new colour would give 1, but it keeps 3
        Assert.Equal(3, colors.Output);
        Assert.Equal(0, colors.Of(TestItems.IronOre, TestItems.IronIngot, 1));
        Assert.Equal(0, colors.Of(TestItems.IronOre, TestItems.IronIngot, 2));
    }
    //End of Keep Output Test

    //This test is used to test that a picked splitter colour stays and is counted.
    [Fact]
    public void Set_ThenRemember_KeepsPickAndUsesItForNewColors()
    {
        // Arrange: splitters have colours 1 and 2, and the output has 3
        var colors = new SplitterColors();
        colors.Remember(Plan(
            Line(TestItems.IronOre, 1,
                new LineUser(TestItems.IronIngot, 1, 1),
                new LineUser(TestItems.IronIngot, 2, 1))));
        var nextPlan = Plan(
            Line(TestItems.IronOre, 1,
                new LineUser(TestItems.IronIngot, 3, 1),
                new LineUser(TestItems.IronIngot, 1, 1),
                new LineUser(TestItems.IronIngot, 2, 1)));

        // Act: give the first splitter colour 2, then remember the next plan
        colors.Set(new LineColorPick(
            TestItems.IronOre, TestItems.IronIngot, 1, 2));
        Assert.Equal(2, colors.Of(TestItems.IronOre, TestItems.IronIngot, 1));
        colors.Remember(nextPlan);

        // Assert: both old splitters use 2, so the new splitter gets free colour 1
        Assert.Equal(2, colors.Of(TestItems.IronOre, TestItems.IronIngot, 1));
        Assert.Equal(2, colors.Of(TestItems.IronOre, TestItems.IronIngot, 2));
        Assert.Equal(1, colors.Of(TestItems.IronOre, TestItems.IronIngot, 3));
        Assert.Equal(3, colors.Output);
    }
    //End of Remember Splitter Pick Test

    //This test is used to test keeping and counting an output pick, including red.
    [Theory]
    [InlineData(1, 2)]
    [InlineData(7, 1)]
    public void SetOutput_ThenRemember_KeepsPick(
        int pickedColor, int expectedSplitterColor)
    {
        // Arrange: a plan with one splitter
        var colors = new SplitterColors();
        colors.Remember(Plan(
            Line(TestItems.IronOre, 1,
                new LineUser(TestItems.IronIngot, 1, 1))));
        var nextPlan = Plan(
            Line(TestItems.IronOre, 1,
                new LineUser(TestItems.IronIngot, 2, 1)));

        // Act: pick the output colour, then replace the splitter
        colors.SetOutput(pickedColor);
        Assert.Equal(pickedColor, colors.Output);
        colors.Remember(nextPlan);

        // Assert: the output keeps even red, and counts before the new splitter
        Assert.Equal(pickedColor, colors.Output);
        Assert.Equal(expectedSplitterColor,
            colors.Of(TestItems.IronOre, TestItems.IronIngot, 2));
        Assert.Equal(0, colors.Of(TestItems.IronOre, TestItems.IronIngot, 1));
    }
    //End of Remember Output Pick Test

    //This test is used to test clearing all colours and starting again.
    [Fact]
    public void Clear_RemovesColorsAndNextRememberStartsAt1()
    {
        // Arrange: remember a plan and change splitter and output colours
        var plan = Plan(
            Line(TestItems.IronOre, 1,
                new LineUser(TestItems.IronIngot, 1, 1),
                new LineUser(TestItems.IronIngot, 2, 1)));
        var colors = new SplitterColors();
        colors.Remember(plan);
        colors.Set(new LineColorPick(
            TestItems.IronOre, TestItems.IronIngot, 1, 8));
        colors.SetOutput(7);

        // Act: clear all remembered colours
        colors.Clear();

        // Assert: the output and both splitters have no colour
        Assert.Equal(0, colors.Output);
        Assert.Equal(0, colors.Of(TestItems.IronOre, TestItems.IronIngot, 1));
        Assert.Equal(0, colors.Of(TestItems.IronOre, TestItems.IronIngot, 2));

        // Act: remember the same plan again
        colors.Remember(plan);

        // Assert: start again with the first palette colour
        Assert.Equal(1, colors.Of(TestItems.IronOre, TestItems.IronIngot, 1));
        Assert.Equal(2, colors.Of(TestItems.IronOre, TestItems.IronIngot, 2));
        Assert.Equal(3, colors.Output);
    }
    //End of Clear Test

    //This test is used to test one shared colour for a key on two lines.
    [Fact]
    public void Remember_DuplicateNewKey_GetsOneColor()
    {
        // Arrange: the same machine takes the same item from two lines
        var plan = Plan(
            Line(TestItems.IronOre, 1,
                new LineUser(TestItems.IronIngot, 1, 1)),
            Line(TestItems.IronOre, 2,
                new LineUser(TestItems.IronIngot, 1, 1),
                new LineUser(TestItems.IronIngot, 2, 1)));
        var colors = new SplitterColors();

        // Act: remember the first plan
        colors.Remember(plan);

        // Assert: both occurrences share 1; the duplicate does not use colour 2
        Assert.Equal(1, colors.Of(TestItems.IronOre, TestItems.IronIngot, 1));
        Assert.Equal(2, colors.Of(TestItems.IronOre, TestItems.IronIngot, 2));
        Assert.Equal(3, colors.Output);
    }
    //End of Duplicate New Key Test

    //This test is used to test that a kept duplicate is counted for each user.
    [Fact]
    public void Remember_DuplicateKeptKey_CountsBothOccurrences()
    {
        // Arrange: the duplicate key has colour 1, the other key has 2, output 3
        var colors = new SplitterColors();
        colors.Remember(Plan(
            Line(TestItems.IronOre, 1,
                new LineUser(TestItems.IronIngot, 1, 1)),
            Line(TestItems.IronOre, 2,
                new LineUser(TestItems.IronIngot, 1, 1),
                new LineUser(TestItems.IronIngot, 2, 1))));
        var nextPlan = Plan(
            Line(TestItems.IronOre, 1,
                new LineUser(TestItems.IronIngot, 1, 1)),
            Line(TestItems.IronOre, 2,
                new LineUser(TestItems.IronIngot, 1, 1),
                new LineUser(TestItems.IronIngot, 2, 1),
                new LineUser(TestItems.IronIngot, 3, 1),
                new LineUser(TestItems.IronIngot, 4, 1),
                new LineUser(TestItems.IronIngot, 5, 1),
                new LineUser(TestItems.IronIngot, 6, 1),
                new LineUser(TestItems.IronIngot, 7, 1),
                new LineUser(TestItems.IronIngot, 8, 1),
                new LineUser(TestItems.IronIngot, 9, 1)));

        // Act: keep the duplicate and give colours to seven new keys
        colors.Remember(nextPlan);
        var result = nextPlan.MainLines[1].Users
            .Select(user => colors.Of(
                TestItems.IronOre, user.Makes, user.MachineNumber))
            .ToArray();

        // Assert: colour 1 was counted twice, so the new colours return to 2
        Assert.Equal(new[] { 1, 2, 4, 5, 6, 7, 8, 2, 3 }, result);
        Assert.Equal(1, colors.Of(TestItems.IronOre, TestItems.IronIngot, 1));
        Assert.Equal(3, colors.Output);
    }
    //End of Duplicate Kept Key Test

    // Helper: make a line with users in the given order, without calculations.
    private static MainLine Line(
        Item item, int number, params LineUser[] users)
    {
        return new MainLine(item, number, users.Length, [], users.ToList());
    }

    // Helper: make a plan with an output without users and empty totals.
    private static ManifoldPlan Plan(params MainLine[] lines)
    {
        var output = new MainLine(TestItems.Screw, 1, 1, [], []);
        return new ManifoldPlan(
            output.Item, 1, output, lines.ToList(),
            new CalculationResult([], []));
    }
}
