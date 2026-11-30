// These tests were written by Claude as the "teammate", before the code exists.
// Jiya writes ItemGroups to make them pass:
// a public static class in Core (namespace FactoryCalculator.Core.RecipeData) with
//   Dictionary<string, List<Item>> From(List<Item> items)
// Week 7 (#32): the group of an item is now in recipes.json (item.Group). From sorts the items into groups,
// in the order of the list. The tests give it TestItems.All (the same items as recipes.json, RecipesTests checks that).
// The dropdown on the Web page shows one <optgroup> per group, in this order.
using FactoryCalculator.Core.Enums;
using FactoryCalculator.Core.Models;
using FactoryCalculator.Core.RecipeData;

namespace FactoryCalculator.Tests;

public class ItemGroupsTests
{
//This test is used to test that there are 15 groups with the right names, in the order of the design.
    // Week 5 (Jiya's group rules): Sulfur is a new ore, Steel counts as its own base material,
    // and an item made from two or more ore types (Steel counts as one) goes in MixedInput.
    // Week 6 (#24): Oil is a new raw material (Crude Oil, from an Oil Extractor), so it gets its own group after SAM.
    // Week 6 (two-output recipes): four new raw materials get their own group after Steel: Water, Nitrogen, Bauxite, Uranium.
    // Week 7 (#32): no empty "" group any more (it only held Item.None, the page shows "Please select an item" itself).
    // The expected result is the ores first, then Oil, then Steel, then the four new ones, then MixedInput last.
    [Fact]
    public void All_HasFifteenGroupsInDesignOrder()
    {
        // Arrange: the order from the design
        List<string> expected = ["Iron", "Copper", "Caterium", "Limestone", "Quartz", "Coal", "Sulfur", "SAM", "Oil", "Steel", "Water", "Nitrogen", "Bauxite", "Uranium", "MixedInput"];

        // Act: read the group names
        var result = ItemGroups.From(TestItems.All).Keys.ToList();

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
        // Arrange: every item
        var allItems = TestItems.All;

        // Act: put all groups into one long list
        var itemsInGroups = ItemGroups.From(TestItems.All).Values.SelectMany(group => group).ToList();

        // Assert: what must come out
        foreach (var item in allItems)
        {
            Assert.Single(itemsInGroups, groupItem => groupItem == item);
        }
        Assert.Equal(allItems.Count, itemsInGroups.Count);
    }
//End of Every Item Once Test

//This test is used to test that each item is in the right group.
    // The expected result is the group from the design.
    [Theory]
    [InlineData(nameof(TestItems.IronOre), "Iron")]
    [InlineData(nameof(TestItems.IronPlate), "Iron")]
    [InlineData(nameof(TestItems.CopperIngot), "Copper")]
    [InlineData(nameof(TestItems.Wire), "Copper")]
    [InlineData(nameof(TestItems.Cable), "Copper")]
    [InlineData(nameof(TestItems.Quickwire), "Caterium")]
    [InlineData(nameof(TestItems.Concrete), "Limestone")]
    [InlineData(nameof(TestItems.IronRod), "Iron")]
    [InlineData(nameof(TestItems.Screw), "Iron")]
    [InlineData(nameof(TestItems.IronRebar), "Iron")]
    [InlineData(nameof(TestItems.Rotor), "Iron")]
    [InlineData(nameof(TestItems.CopperSheet), "Copper")]
    [InlineData(nameof(TestItems.CopperPowder), "Copper")]
    [InlineData(nameof(TestItems.RawQuartz), "Quartz")]
    [InlineData(nameof(TestItems.QuartzCrystal), "Quartz")]
    [InlineData(nameof(TestItems.Silica), "Quartz")]
    [InlineData(nameof(TestItems.Coal), "Coal")]
    [InlineData(nameof(TestItems.Diamonds), "Coal")]
    [InlineData(nameof(TestItems.TimeCrystal), "Coal")]
    [InlineData(nameof(TestItems.Sam), "SAM")]
    [InlineData(nameof(TestItems.ReanimatedSam), "SAM")]
    [InlineData(nameof(TestItems.DarkMatterResidue), "SAM")]
    // Week 5 (wiki recipes), by Jiya's group rules
    [InlineData(nameof(TestItems.ReinforcedIronPlate), "Iron")]
    [InlineData(nameof(TestItems.ModularFrame), "Iron")]
    [InlineData(nameof(TestItems.SmartPlating), "Iron")]
    [InlineData(nameof(TestItems.Sulfur), "Sulfur")]
    [InlineData(nameof(TestItems.SteelIngot), "Steel")]
    [InlineData(nameof(TestItems.SteelBeam), "Steel")]
    [InlineData(nameof(TestItems.SteelPipe), "Steel")]
    [InlineData(nameof(TestItems.AILimiter), "MixedInput")]
    [InlineData(nameof(TestItems.BlackPowder), "MixedInput")]
    [InlineData(nameof(TestItems.EncasedIndustrialBeam), "MixedInput")]
    [InlineData(nameof(TestItems.Stator), "MixedInput")]
    [InlineData(nameof(TestItems.Motor), "MixedInput")]
    [InlineData(nameof(TestItems.AutomatedWiring), "MixedInput")]
    [InlineData(nameof(TestItems.VersatileFramework), "MixedInput")]
    [InlineData(nameof(TestItems.ElectromagneticControlRod), "MixedInput")]
    [InlineData(nameof(TestItems.MagneticFieldGenerator), "MixedInput")]
    // Week 6 (#24): Crude Oil and the two outputs of the Refinery
    [InlineData(nameof(TestItems.CrudeOil), "Oil")]
    [InlineData(nameof(TestItems.Plastic), "Oil")]
    [InlineData(nameof(TestItems.HeavyOilResidue), "Oil")]
    // Week 6 (two-output recipes): the new raw materials and their families
    [InlineData(nameof(TestItems.Water), "Water")]
    [InlineData(nameof(TestItems.NitrogenGas), "Nitrogen")]
    [InlineData(nameof(TestItems.Bauxite), "Bauxite")]
    [InlineData(nameof(TestItems.AluminaSolution), "Bauxite")]
    [InlineData(nameof(TestItems.AluminumScrap), "Bauxite")]
    [InlineData(nameof(TestItems.AluminumIngot), "Bauxite")]
    [InlineData(nameof(TestItems.AluminumCasing), "Bauxite")]
    [InlineData(nameof(TestItems.AlcladAluminumSheet), "Bauxite")]
    [InlineData(nameof(TestItems.Uranium), "Uranium")]
    [InlineData(nameof(TestItems.EncasedUraniumCell), "Uranium")]
    [InlineData(nameof(TestItems.UraniumFuelRod), "Uranium")]
    [InlineData(nameof(TestItems.UraniumWaste), "Uranium")]
    [InlineData(nameof(TestItems.NonFissileUranium), "Uranium")]
    [InlineData(nameof(TestItems.PlutoniumPellet), "Uranium")]
    [InlineData(nameof(TestItems.EncasedPlutoniumCell), "Uranium")]
    [InlineData(nameof(TestItems.PlutoniumFuelRod), "Uranium")]
    [InlineData(nameof(TestItems.PlutoniumWaste), "Uranium")]
    [InlineData(nameof(TestItems.Ficsonium), "Uranium")]
    [InlineData(nameof(TestItems.FicsoniumFuelRod), "Uranium")]
    [InlineData(nameof(TestItems.Rubber), "Oil")]
    [InlineData(nameof(TestItems.Fuel), "Oil")]
    [InlineData(nameof(TestItems.PolymerResin), "Oil")]
    [InlineData(nameof(TestItems.Turbofuel), "Oil")]
    [InlineData(nameof(TestItems.RocketFuel), "Oil")]
    [InlineData(nameof(TestItems.IonizedFuel), "Oil")]
    [InlineData(nameof(TestItems.ExcitedPhotonicMatter), "SAM")]
    [InlineData(nameof(TestItems.DarkMatterCrystal), "SAM")]
    [InlineData(nameof(TestItems.FicsiteIngot), "SAM")]
    [InlineData(nameof(TestItems.FicsiteTrigon), "SAM")]
    [InlineData(nameof(TestItems.SAMFluctuator), "SAM")]
    [InlineData(nameof(TestItems.SulfuricAcid), "MixedInput")]
    [InlineData(nameof(TestItems.NitricAcid), "MixedInput")]
    [InlineData(nameof(TestItems.CompactedCoal), "MixedInput")]
    [InlineData(nameof(TestItems.Battery), "MixedInput")]
    [InlineData(nameof(TestItems.HeatSink), "MixedInput")]
    [InlineData(nameof(TestItems.CircuitBoard), "MixedInput")]
    [InlineData(nameof(TestItems.Computer), "MixedInput")]
    [InlineData(nameof(TestItems.HighSpeedConnector), "MixedInput")]
    [InlineData(nameof(TestItems.Supercomputer), "MixedInput")]
    [InlineData(nameof(TestItems.CrystalOscillator), "MixedInput")]
    [InlineData(nameof(TestItems.HeavyModularFrame), "MixedInput")]
    [InlineData(nameof(TestItems.FusedModularFrame), "MixedInput")]
    [InlineData(nameof(TestItems.RadioControlUnit), "MixedInput")]
    [InlineData(nameof(TestItems.PressureConversionCube), "MixedInput")]
    [InlineData(nameof(TestItems.NuclearPasta), "MixedInput")]
    [InlineData(nameof(TestItems.SingularityCell), "MixedInput")]
    [InlineData(nameof(TestItems.PowerShard), "MixedInput")]
    [InlineData(nameof(TestItems.SuperpositionOscillator), "MixedInput")]
    [InlineData(nameof(TestItems.NeuralQuantumProcessor), "MixedInput")]
    [InlineData(nameof(TestItems.AIExpansionServer), "MixedInput")]
    [InlineData(nameof(TestItems.AlienPowerMatrix), "MixedInput")]
    public void All_ItemIsInRightGroup(string itemName, string expectedGroup)
    {
        // Arrange: the items from their names (an attribute can only hold text)
        var item = TestItems.Get(itemName);

        // Arrange: what goes in (item and expectedGroup come from InlineData)

        // Act: get the list of that group
        var group = ItemGroups.From(TestItems.All)[expectedGroup];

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
        List<Item> expected = [TestItems.CopperOre, TestItems.CopperIngot, TestItems.Wire, TestItems.Cable, TestItems.CopperSheet, TestItems.CopperPowder];

        // Act: get the Copper group
        var result = ItemGroups.From(TestItems.All)["Copper"];

        // Assert: what must come out
        Assert.Equal(expected, result);
    }
//End of Copper Order Test

//This test is used to test From with a small list, where one group shows up again later (new in week 7, #32).
    // The expected result is the groups in the order they first show up (Iron, then Copper),
    // and the items inside a group in the list order (Iron Ore, then Iron Rod, even with Copper Ore in between).
    [Fact]
    public void From_GroupShowsUpAgain_KeepsFirstOrder()
    {
        // Arrange: three items, Iron comes back after Copper
        List<Item> items = [TestItems.IronOre, TestItems.CopperOre, TestItems.IronRod];

        // Act: sort them into groups
        var result = ItemGroups.From(items);

        // Assert: what must come out
        Assert.Equal(["Iron", "Copper"], result.Keys.ToList());
        Assert.Equal([TestItems.IronOre, TestItems.IronRod], result["Iron"]);
        Assert.Equal([TestItems.CopperOre], result["Copper"]);
    }
//End of Group Again Test
}
