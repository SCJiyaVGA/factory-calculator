// These tests were written by Claude as the "teammate", before the code exists.
// Jiya writes ItemGroups to make them pass:
// a public static class in Core (namespace FactoryCalculator.Core.RecipeData) with
//   Dictionary<string, List<Item>> All
// The dropdown on the Web page shows one <optgroup> per group, in this order.
using FactoryCalculator.Core.Enums;
using FactoryCalculator.Core.RecipeData;

namespace FactoryCalculator.Tests;

public class ItemGroupsTests
{
//This test is used to test that there are 11 groups with the right names, in the order of the design.
    // Week 5 (Jiya's group rules): Sulfur is a new ore, Steel counts as its own base material,
    // and an item made from two or more ore types (Steel counts as one) goes in MixedInput.
    // Week 6 (#24): Oil is a new raw material (Crude Oil, from an Oil Extractor), so it gets its own group after SAM.
    // The expected result is the empty group first, then the ores, then Oil, then Steel, then MixedInput last.
    [Fact]
    public void All_HasElevenGroupsInDesignOrder()
    {
        // Arrange: the order from the design
        List<string> expected = ["", "Iron", "Copper", "Caterium", "Limestone", "Quartz", "Coal", "Sulfur", "SAM", "Oil", "Steel", "MixedInput"];

        // Act: read the group names
        var result = ItemGroups.All.Keys.ToList();

        // Assert: what must come out
        Assert.Equal(expected, result);
    }
//End of Group Names Test

//This test is used to test that every item is in exactly one group, so the dropdown never misses or repeats an item.
    // The expected result is that each Item shows up 1 time over all the groups.
    // Week 6 (#24): also Heavy Oil Residue, it can be picked (the Refinery makes it, Plastic goes into the Container).
    [Fact]
    public void All_EveryItemIsInExactlyOneGroup()
    {
        // Arrange: every value of the Item enum
        var allItems = Enum.GetValues<Item>();

        // Act: put all groups into one long list
        var itemsInGroups = ItemGroups.All.Values.SelectMany(group => group).ToList();

        // Assert: what must come out
        foreach (var item in allItems)
        {
            Assert.Single(itemsInGroups, groupItem => groupItem == item);
        }
        Assert.Equal(allItems.Length, itemsInGroups.Count);
    }
//End of Every Item Once Test

//This test is used to test that each item is in the right group.
    // The expected result is the group from the design.
    [Theory]
    [InlineData(Item.IronOre, "Iron")]
    [InlineData(Item.IronPlate, "Iron")]
    [InlineData(Item.CopperIngot, "Copper")]
    [InlineData(Item.Wire, "Copper")]
    [InlineData(Item.Cable, "Copper")]
    [InlineData(Item.Quickwire, "Caterium")]
    [InlineData(Item.Concrete, "Limestone")]
    [InlineData(Item.IronRod, "Iron")]
    [InlineData(Item.Screw, "Iron")]
    [InlineData(Item.IronRebar, "Iron")]
    [InlineData(Item.Rotor, "Iron")]
    [InlineData(Item.CopperSheet, "Copper")]
    [InlineData(Item.CopperPowder, "Copper")]
    [InlineData(Item.RawQuartz, "Quartz")]
    [InlineData(Item.QuartzCrystal, "Quartz")]
    [InlineData(Item.Silica, "Quartz")]
    [InlineData(Item.Coal, "Coal")]
    [InlineData(Item.Diamonds, "Coal")]
    [InlineData(Item.TimeCrystal, "Coal")]
    [InlineData(Item.Sam, "SAM")]
    [InlineData(Item.ReanimatedSam, "SAM")]
    [InlineData(Item.DarkMatterResidue, "SAM")]
    // Week 5 (wiki recipes), by Jiya's group rules
    [InlineData(Item.ReinforcedIronPlate, "Iron")]
    [InlineData(Item.ModularFrame, "Iron")]
    [InlineData(Item.SmartPlating, "Iron")]
    [InlineData(Item.Sulfur, "Sulfur")]
    [InlineData(Item.SteelIngot, "Steel")]
    [InlineData(Item.SteelBeam, "Steel")]
    [InlineData(Item.SteelPipe, "Steel")]
    [InlineData(Item.AILimiter, "MixedInput")]
    [InlineData(Item.BlackPowder, "MixedInput")]
    [InlineData(Item.EncasedIndustrialBeam, "MixedInput")]
    [InlineData(Item.Stator, "MixedInput")]
    [InlineData(Item.Motor, "MixedInput")]
    [InlineData(Item.AutomatedWiring, "MixedInput")]
    [InlineData(Item.VersatileFramework, "MixedInput")]
    [InlineData(Item.ElectromagneticControlRod, "MixedInput")]
    [InlineData(Item.MagneticFieldGenerator, "MixedInput")]
    // Week 6 (#24): Crude Oil and the two outputs of the Refinery
    [InlineData(Item.CrudeOil, "Oil")]
    [InlineData(Item.Plastic, "Oil")]
    [InlineData(Item.HeavyOilResidue, "Oil")]
    public void All_ItemIsInRightGroup(Item item, string expectedGroup)
    {
        // Arrange: what goes in (item and expectedGroup come from InlineData)

        // Act: get the list of that group
        var group = ItemGroups.All[expectedGroup];

        // Assert: what must come out
        Assert.Contains(item, group);
    }
//End of Right Group Test

//This test is used to test the order inside one group, from ore to the last product.
    // The expected result is Copper Ore, Copper Ingot, Wire, Cable, Copper Sheet, Copper Powder.
    [Fact]
    public void All_CopperGroupIsInChainOrder()
    {
        // Arrange: the order from the design
        List<Item> expected = [Item.CopperOre, Item.CopperIngot, Item.Wire, Item.Cable, Item.CopperSheet, Item.CopperPowder];

        // Act: get the Copper group
        var result = ItemGroups.All["Copper"];

        // Assert: what must come out
        Assert.Equal(expected, result);
    }
//End of Copper Order Test
}
