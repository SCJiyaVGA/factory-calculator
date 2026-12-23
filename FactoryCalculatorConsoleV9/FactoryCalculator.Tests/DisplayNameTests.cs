// These tests were written by Claude as the "teammate", before the code exists.
// Jiya writes DisplayName to make them pass:
// a public static class in Core (namespace FactoryCalculator.Core.Display) with
//   string For(Item item)
//   string For(Machine machine)
// It puts a space before every capital letter, except the first one.
// Week 7 (#32): an item is an object now. For(Item item) uses the item's Name (like "CopperIngot").
using FactoryCalculator.Core.Display;
using FactoryCalculator.Core.Enums;
using FactoryCalculator.Core.Models;

namespace FactoryCalculator.Tests;

public class DisplayNameTests
{
//This test is used to test that every item gets a nice name for the page.
    // The expected result is the item's name with a space before each new word.
    [Theory]
    [InlineData(nameof(TestItems.IronOre), "Iron Ore")]
    [InlineData(nameof(TestItems.IronIngot), "Iron Ingot")]
    [InlineData(nameof(TestItems.IronPlate), "Iron Plate")]
    [InlineData(nameof(TestItems.CopperOre), "Copper Ore")]
    [InlineData(nameof(TestItems.CopperIngot), "Copper Ingot")]
    [InlineData(nameof(TestItems.Wire), "Wire")]
    [InlineData(nameof(TestItems.Cable), "Cable")]
    [InlineData(nameof(TestItems.CateriumOre), "Caterium Ore")]
    [InlineData(nameof(TestItems.CateriumIngot), "Caterium Ingot")]
    [InlineData(nameof(TestItems.Quickwire), "Quickwire")]
    [InlineData(nameof(TestItems.Limestone), "Limestone")]
    [InlineData(nameof(TestItems.Concrete), "Concrete")]
    [InlineData(nameof(TestItems.IronRod), "Iron Rod")]
    [InlineData(nameof(TestItems.Screw), "Screw")]
    [InlineData(nameof(TestItems.IronRebar), "Iron Rebar")]
    [InlineData(nameof(TestItems.CopperSheet), "Copper Sheet")]
    [InlineData(nameof(TestItems.CopperPowder), "Copper Powder")]
    [InlineData(nameof(TestItems.RawQuartz), "Raw Quartz")]
    [InlineData(nameof(TestItems.QuartzCrystal), "Quartz Crystal")]
    [InlineData(nameof(TestItems.Silica), "Silica")]
    [InlineData(nameof(TestItems.Coal), "Coal")]
    [InlineData(nameof(TestItems.Diamonds), "Diamonds")]
    [InlineData(nameof(TestItems.TimeCrystal), "Time Crystal")]
    [InlineData(nameof(TestItems.Sam), "Sam")]
    [InlineData(nameof(TestItems.ReanimatedSam), "Reanimated Sam")]
    [InlineData(nameof(TestItems.DarkMatterResidue), "Dark Matter Residue")]
    [InlineData(nameof(TestItems.Rotor), "Rotor")]
    // Week 5 (wiki recipes)
    [InlineData(nameof(TestItems.Sulfur), "Sulfur")]
    [InlineData(nameof(TestItems.SteelIngot), "Steel Ingot")]
    [InlineData(nameof(TestItems.SteelBeam), "Steel Beam")]
    [InlineData(nameof(TestItems.SteelPipe), "Steel Pipe")]
    [InlineData(nameof(TestItems.ReinforcedIronPlate), "Reinforced Iron Plate")]
    [InlineData(nameof(TestItems.ModularFrame), "Modular Frame")]
    [InlineData(nameof(TestItems.SmartPlating), "Smart Plating")]
    [InlineData(nameof(TestItems.BlackPowder), "Black Powder")]
    [InlineData(nameof(TestItems.EncasedIndustrialBeam), "Encased Industrial Beam")]
    [InlineData(nameof(TestItems.Stator), "Stator")]
    [InlineData(nameof(TestItems.Motor), "Motor")]
    [InlineData(nameof(TestItems.AutomatedWiring), "Automated Wiring")]
    [InlineData(nameof(TestItems.VersatileFramework), "Versatile Framework")]
    [InlineData(nameof(TestItems.ElectromagneticControlRod), "Electromagnetic Control Rod")]
    [InlineData(nameof(TestItems.MagneticFieldGenerator), "Magnetic Field Generator")]
    // Two capitals in a row belong together (an abbreviation like "AI"), so no space between them.
    [InlineData(nameof(TestItems.AILimiter), "AI Limiter")]
    // Week 6 (two-output recipes): new names with an abbreviation at the start
    [InlineData(nameof(TestItems.SAMFluctuator), "SAM Fluctuator")]
    [InlineData(nameof(TestItems.AIExpansionServer), "AI Expansion Server")]
    [InlineData(nameof(TestItems.NitrogenGas), "Nitrogen Gas")]
    public void For_Item_ReturnsNameWithSpaces(string itemName, string expected)
    {
        // Arrange: the items from their names (an attribute can only hold text)
        var item = TestItems.Get(itemName);

        // Arrange: what goes in (item and expected come from InlineData)

        // Act: get the name
        var result = DisplayName.For(item);

        // Assert: what must come out
        Assert.Equal(expected, result);
    }
//End of Item Name Test

//This test is used to test that every machine gets a nice name for the page.
    // The expected result is the machine name with a space before each new word, like "Particle Accelerator".
    [Theory]
    [InlineData(Machine.Miner, "Miner")]
    [InlineData(Machine.Smelter, "Smelter")]
    [InlineData(Machine.Constructor, "Constructor")]
    [InlineData(Machine.Converter, "Converter")]
    [InlineData(Machine.ParticleAccelerator, "Particle Accelerator")]
    [InlineData(Machine.Assembler, "Assembler")]
    [InlineData(Machine.Foundry, "Foundry")]
    // Week 6 (two-output recipes): the new machines
    [InlineData(Machine.WaterExtractor, "Water Extractor")]
    [InlineData(Machine.ResourceWellExtractor, "Resource Well Extractor")]
    [InlineData(Machine.Blender, "Blender")]
    [InlineData(Machine.Manufacturer, "Manufacturer")]
    [InlineData(Machine.QuantumEncoder, "Quantum Encoder")]
    [InlineData(Machine.NuclearPowerPlant, "Nuclear Power Plant")]
    public void For_Machine_ReturnsName(Machine machine, string expected)
    {
        // Arrange: what goes in (machine and expected come from InlineData)

        // Act: get the name
        var result = DisplayName.For(machine);

        // Assert: what must come out
        Assert.Equal(expected, result);
    }
//End of Machine Name Test

//This test is used to test that no item name is forgotten when a new item is added to recipes.json.
    // The expected result is that every name is not empty and has no space at the start or the end.
    [Fact]
    public void For_EveryItem_IsNotEmptyAndTrimmed()
    {
        // Arrange: every item
        var allItems = TestItems.All;

        foreach (var item in allItems)
        {
            // Act: get the name
            var result = DisplayName.For(item);

            // Assert: what must come out
            Assert.False(string.IsNullOrWhiteSpace(result));
            Assert.Equal(result.Trim(), result);
        }
    }
//End of Every Item Name Test

    // ===== Miner level (tests drafted by Sol 6.1, placed by Claude) =====

//This test is used to test machine names with a Miner level.
    // The expected result is a level only on the Miner name; other names stay the same.
    [Theory]
    [InlineData(Machine.Miner, MinerLevel.Mk1, "Miner Mk.1")]
    [InlineData(Machine.Miner, MinerLevel.Mk2, "Miner Mk.2")]
    [InlineData(Machine.Miner, MinerLevel.Mk3, "Miner Mk.3")]
    [InlineData(Machine.OilExtractor, MinerLevel.Mk3, "Oil Extractor")]
    [InlineData(Machine.ResourceWellExtractor, MinerLevel.Mk3, "Resource Well Extractor")]
    [InlineData(Machine.WaterExtractor, MinerLevel.Mk3, "Water Extractor")]
    [InlineData(Machine.Smelter, MinerLevel.Mk3, "Smelter")]
    public void For_MachineAndLevel_OnlyMinerGetsLevel(
        Machine machine, MinerLevel level, string expected)
    {
        // Arrange: values come from InlineData

        // Act
        var result = DisplayName.For(machine, level);

        // Assert
        Assert.Equal(expected, result);
    }
//End of Machine And Miner Level Name Test
}
