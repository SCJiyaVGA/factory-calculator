// These tests were written by Claude as the "teammate", before the code exists.
// Jiya writes DisplayName to make them pass:
// a public static class in Core (namespace FactoryCalculator.Core.Display) with
//   string For(Item item)
//   string For(Machine machine)
// It puts a space before every capital letter, except the first one.
using FactoryCalculator.Core.Display;
using FactoryCalculator.Core.Enums;

namespace FactoryCalculator.Tests;

public class DisplayNameTests
{
//This test is used to test that every item gets a nice name for the page.
    // The expected result is the enum name with a space before each new word.
    [Theory]
    [InlineData(Item.IronOre, "Iron Ore")]
    [InlineData(Item.IronIngot, "Iron Ingot")]
    [InlineData(Item.IronPlate, "Iron Plate")]
    [InlineData(Item.CopperOre, "Copper Ore")]
    [InlineData(Item.CopperIngot, "Copper Ingot")]
    [InlineData(Item.Wire, "Wire")]
    [InlineData(Item.Cable, "Cable")]
    [InlineData(Item.CateriumOre, "Caterium Ore")]
    [InlineData(Item.CateriumIngot, "Caterium Ingot")]
    [InlineData(Item.Quickwire, "Quickwire")]
    [InlineData(Item.Limestone, "Limestone")]
    [InlineData(Item.Concrete, "Concrete")]
    [InlineData(Item.IronRod, "Iron Rod")]
    [InlineData(Item.Screw, "Screw")]
    [InlineData(Item.IronRebar, "Iron Rebar")]
    [InlineData(Item.CopperSheet, "Copper Sheet")]
    [InlineData(Item.CopperPowder, "Copper Powder")]
    [InlineData(Item.RawQuartz, "Raw Quartz")]
    [InlineData(Item.QuartzCrystal, "Quartz Crystal")]
    [InlineData(Item.Silica, "Silica")]
    [InlineData(Item.Coal, "Coal")]
    [InlineData(Item.Diamonds, "Diamonds")]
    [InlineData(Item.TimeCrystal, "Time Crystal")]
    [InlineData(Item.Sam, "Sam")]
    [InlineData(Item.ReanimatedSam, "Reanimated Sam")]
    [InlineData(Item.DarkMatterResidue, "Dark Matter Residue")]
    [InlineData(Item.Rotor, "Rotor")]
    // Week 5 (wiki recipes)
    [InlineData(Item.Sulfur, "Sulfur")]
    [InlineData(Item.SteelIngot, "Steel Ingot")]
    [InlineData(Item.SteelBeam, "Steel Beam")]
    [InlineData(Item.SteelPipe, "Steel Pipe")]
    [InlineData(Item.ReinforcedIronPlate, "Reinforced Iron Plate")]
    [InlineData(Item.ModularFrame, "Modular Frame")]
    [InlineData(Item.SmartPlating, "Smart Plating")]
    [InlineData(Item.BlackPowder, "Black Powder")]
    [InlineData(Item.EncasedIndustrialBeam, "Encased Industrial Beam")]
    [InlineData(Item.Stator, "Stator")]
    [InlineData(Item.Motor, "Motor")]
    [InlineData(Item.AutomatedWiring, "Automated Wiring")]
    [InlineData(Item.VersatileFramework, "Versatile Framework")]
    [InlineData(Item.ElectromagneticControlRod, "Electromagnetic Control Rod")]
    [InlineData(Item.MagneticFieldGenerator, "Magnetic Field Generator")]
    // Two capitals in a row belong together (an abbreviation like "AI"), so no space between them.
    [InlineData(Item.AILimiter, "AI Limiter")]
    // Week 6 (two-output recipes): new names with an abbreviation at the start
    [InlineData(Item.SAMFluctuator, "SAM Fluctuator")]
    [InlineData(Item.AIExpansionServer, "AI Expansion Server")]
    [InlineData(Item.NitrogenGas, "Nitrogen Gas")]
    public void For_Item_ReturnsNameWithSpaces(Item item, string expected)
    {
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

//This test is used to test that no item name is forgotten when a new Item is added to the enum.
    // The expected result is that every name is not empty and has no space at the start or the end.
    [Fact]
    public void For_EveryItem_IsNotEmptyAndTrimmed()
    {
        // Arrange: every value of the Item enum
        var allItems = Enum.GetValues<Item>();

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
}
