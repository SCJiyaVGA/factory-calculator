// Written by Claude for the tests (week 7, #32: every item is an object).
// Why this file: the old enum Item is gone, so a test can no longer write Item.IronOre.
// TestItems.IronOre is the same item as in recipes.json (name, type and group), made here by hand,
// so the compiler still finds a typo in a test. RecipesTests checks that this list and the file match.
// The items are in the same order as in recipes.json (dropdown order).
using FactoryCalculator.Core.Enums;
using FactoryCalculator.Core.Models;

namespace FactoryCalculator.Tests;

public static class TestItems
{
    // Iron
    public static Item IronOre { get; } = new("IronOre", ItemType.Solid, "Iron");
    public static Item IronIngot { get; } = new("IronIngot", ItemType.Solid, "Iron");
    public static Item IronPlate { get; } = new("IronPlate", ItemType.Solid, "Iron");
    public static Item IronRod { get; } = new("IronRod", ItemType.Solid, "Iron");
    public static Item Screw { get; } = new("Screw", ItemType.Solid, "Iron");
    public static Item IronRebar { get; } = new("IronRebar", ItemType.Solid, "Iron");
    public static Item Rotor { get; } = new("Rotor", ItemType.Solid, "Iron");
    public static Item ReinforcedIronPlate { get; } = new("ReinforcedIronPlate", ItemType.Solid, "Iron");
    public static Item ModularFrame { get; } = new("ModularFrame", ItemType.Solid, "Iron");
    public static Item SmartPlating { get; } = new("SmartPlating", ItemType.Solid, "Iron");
    // Copper
    public static Item CopperOre { get; } = new("CopperOre", ItemType.Solid, "Copper");
    public static Item CopperIngot { get; } = new("CopperIngot", ItemType.Solid, "Copper");
    public static Item Wire { get; } = new("Wire", ItemType.Solid, "Copper");
    public static Item Cable { get; } = new("Cable", ItemType.Solid, "Copper");
    public static Item CopperSheet { get; } = new("CopperSheet", ItemType.Solid, "Copper");
    public static Item CopperPowder { get; } = new("CopperPowder", ItemType.Solid, "Copper");
    // Caterium
    public static Item CateriumOre { get; } = new("CateriumOre", ItemType.Solid, "Caterium");
    public static Item CateriumIngot { get; } = new("CateriumIngot", ItemType.Solid, "Caterium");
    public static Item Quickwire { get; } = new("Quickwire", ItemType.Solid, "Caterium");
    // Limestone
    public static Item Limestone { get; } = new("Limestone", ItemType.Solid, "Limestone");
    public static Item Concrete { get; } = new("Concrete", ItemType.Solid, "Limestone");
    // Quartz
    public static Item RawQuartz { get; } = new("RawQuartz", ItemType.Solid, "Quartz");
    public static Item QuartzCrystal { get; } = new("QuartzCrystal", ItemType.Solid, "Quartz");
    public static Item Silica { get; } = new("Silica", ItemType.Solid, "Quartz");
    // Coal
    public static Item Coal { get; } = new("Coal", ItemType.Solid, "Coal");
    public static Item Diamonds { get; } = new("Diamonds", ItemType.Solid, "Coal");
    public static Item TimeCrystal { get; } = new("TimeCrystal", ItemType.Solid, "Coal");
    // Sulfur
    public static Item Sulfur { get; } = new("Sulfur", ItemType.Solid, "Sulfur");
    // SAM
    public static Item Sam { get; } = new("Sam", ItemType.Solid, "SAM");
    public static Item ReanimatedSam { get; } = new("ReanimatedSam", ItemType.Solid, "SAM");
    public static Item DarkMatterResidue { get; } = new("DarkMatterResidue", ItemType.Fluid, "SAM");
    public static Item ExcitedPhotonicMatter { get; } = new("ExcitedPhotonicMatter", ItemType.Fluid, "SAM");
    public static Item DarkMatterCrystal { get; } = new("DarkMatterCrystal", ItemType.Solid, "SAM");
    public static Item FicsiteIngot { get; } = new("FicsiteIngot", ItemType.Solid, "SAM");
    public static Item FicsiteTrigon { get; } = new("FicsiteTrigon", ItemType.Solid, "SAM");
    public static Item SAMFluctuator { get; } = new("SAMFluctuator", ItemType.Solid, "SAM");
    // Oil
    public static Item CrudeOil { get; } = new("CrudeOil", ItemType.Fluid, "Oil");
    public static Item Plastic { get; } = new("Plastic", ItemType.Solid, "Oil");
    public static Item HeavyOilResidue { get; } = new("HeavyOilResidue", ItemType.Fluid, "Oil");
    public static Item Rubber { get; } = new("Rubber", ItemType.Solid, "Oil");
    public static Item Fuel { get; } = new("Fuel", ItemType.Fluid, "Oil");
    public static Item PolymerResin { get; } = new("PolymerResin", ItemType.Solid, "Oil");
    public static Item Turbofuel { get; } = new("Turbofuel", ItemType.Fluid, "Oil");
    public static Item RocketFuel { get; } = new("RocketFuel", ItemType.Fluid, "Oil");
    public static Item IonizedFuel { get; } = new("IonizedFuel", ItemType.Fluid, "Oil");
    // Steel
    public static Item SteelIngot { get; } = new("SteelIngot", ItemType.Solid, "Steel");
    public static Item SteelBeam { get; } = new("SteelBeam", ItemType.Solid, "Steel");
    public static Item SteelPipe { get; } = new("SteelPipe", ItemType.Solid, "Steel");
    // Water
    public static Item Water { get; } = new("Water", ItemType.Fluid, "Water");
    // Nitrogen
    public static Item NitrogenGas { get; } = new("NitrogenGas", ItemType.Fluid, "Nitrogen");
    // Bauxite
    public static Item Bauxite { get; } = new("Bauxite", ItemType.Solid, "Bauxite");
    public static Item AluminaSolution { get; } = new("AluminaSolution", ItemType.Fluid, "Bauxite");
    public static Item AluminumScrap { get; } = new("AluminumScrap", ItemType.Solid, "Bauxite");
    public static Item AluminumIngot { get; } = new("AluminumIngot", ItemType.Solid, "Bauxite");
    public static Item AluminumCasing { get; } = new("AluminumCasing", ItemType.Solid, "Bauxite");
    public static Item AlcladAluminumSheet { get; } = new("AlcladAluminumSheet", ItemType.Solid, "Bauxite");
    // Uranium
    public static Item Uranium { get; } = new("Uranium", ItemType.Solid, "Uranium");
    public static Item EncasedUraniumCell { get; } = new("EncasedUraniumCell", ItemType.Solid, "Uranium");
    public static Item UraniumFuelRod { get; } = new("UraniumFuelRod", ItemType.Solid, "Uranium");
    public static Item UraniumWaste { get; } = new("UraniumWaste", ItemType.Solid, "Uranium");
    public static Item NonFissileUranium { get; } = new("NonFissileUranium", ItemType.Solid, "Uranium");
    public static Item PlutoniumPellet { get; } = new("PlutoniumPellet", ItemType.Solid, "Uranium");
    public static Item EncasedPlutoniumCell { get; } = new("EncasedPlutoniumCell", ItemType.Solid, "Uranium");
    public static Item PlutoniumFuelRod { get; } = new("PlutoniumFuelRod", ItemType.Solid, "Uranium");
    public static Item PlutoniumWaste { get; } = new("PlutoniumWaste", ItemType.Solid, "Uranium");
    public static Item Ficsonium { get; } = new("Ficsonium", ItemType.Solid, "Uranium");
    public static Item FicsoniumFuelRod { get; } = new("FicsoniumFuelRod", ItemType.Solid, "Uranium");
    // MixedInput
    public static Item AILimiter { get; } = new("AILimiter", ItemType.Solid, "MixedInput");
    public static Item BlackPowder { get; } = new("BlackPowder", ItemType.Solid, "MixedInput");
    public static Item EncasedIndustrialBeam { get; } = new("EncasedIndustrialBeam", ItemType.Solid, "MixedInput");
    public static Item Stator { get; } = new("Stator", ItemType.Solid, "MixedInput");
    public static Item Motor { get; } = new("Motor", ItemType.Solid, "MixedInput");
    public static Item AutomatedWiring { get; } = new("AutomatedWiring", ItemType.Solid, "MixedInput");
    public static Item VersatileFramework { get; } = new("VersatileFramework", ItemType.Solid, "MixedInput");
    public static Item ElectromagneticControlRod { get; } = new("ElectromagneticControlRod", ItemType.Solid, "MixedInput");
    public static Item MagneticFieldGenerator { get; } = new("MagneticFieldGenerator", ItemType.Solid, "MixedInput");
    public static Item SulfuricAcid { get; } = new("SulfuricAcid", ItemType.Fluid, "MixedInput");
    public static Item NitricAcid { get; } = new("NitricAcid", ItemType.Fluid, "MixedInput");
    public static Item CompactedCoal { get; } = new("CompactedCoal", ItemType.Solid, "MixedInput");
    public static Item Battery { get; } = new("Battery", ItemType.Solid, "MixedInput");
    public static Item HeatSink { get; } = new("HeatSink", ItemType.Solid, "MixedInput");
    public static Item CircuitBoard { get; } = new("CircuitBoard", ItemType.Solid, "MixedInput");
    public static Item Computer { get; } = new("Computer", ItemType.Solid, "MixedInput");
    public static Item HighSpeedConnector { get; } = new("HighSpeedConnector", ItemType.Solid, "MixedInput");
    public static Item Supercomputer { get; } = new("Supercomputer", ItemType.Solid, "MixedInput");
    public static Item CrystalOscillator { get; } = new("CrystalOscillator", ItemType.Solid, "MixedInput");
    public static Item HeavyModularFrame { get; } = new("HeavyModularFrame", ItemType.Solid, "MixedInput");
    public static Item FusedModularFrame { get; } = new("FusedModularFrame", ItemType.Solid, "MixedInput");
    public static Item RadioControlUnit { get; } = new("RadioControlUnit", ItemType.Solid, "MixedInput");
    public static Item PressureConversionCube { get; } = new("PressureConversionCube", ItemType.Solid, "MixedInput");
    public static Item NuclearPasta { get; } = new("NuclearPasta", ItemType.Solid, "MixedInput");
    public static Item SingularityCell { get; } = new("SingularityCell", ItemType.Solid, "MixedInput");
    public static Item PowerShard { get; } = new("PowerShard", ItemType.Solid, "MixedInput");
    public static Item SuperpositionOscillator { get; } = new("SuperpositionOscillator", ItemType.Solid, "MixedInput");
    public static Item NeuralQuantumProcessor { get; } = new("NeuralQuantumProcessor", ItemType.Solid, "MixedInput");
    public static Item AIExpansionServer { get; } = new("AIExpansionServer", ItemType.Solid, "MixedInput");
    public static Item AlienPowerMatrix { get; } = new("AlienPowerMatrix", ItemType.Solid, "MixedInput");

    // Every item, in the order of recipes.json.
    public static List<Item> All =>
    [
        IronOre, IronIngot, IronPlate, IronRod, Screw, IronRebar, Rotor, ReinforcedIronPlate,
        ModularFrame, SmartPlating, CopperOre, CopperIngot, Wire, Cable, CopperSheet, CopperPowder,
        CateriumOre, CateriumIngot, Quickwire, Limestone, Concrete, RawQuartz, QuartzCrystal, Silica,
        Coal, Diamonds, TimeCrystal, Sulfur, Sam, ReanimatedSam, DarkMatterResidue, ExcitedPhotonicMatter,
        DarkMatterCrystal, FicsiteIngot, FicsiteTrigon, SAMFluctuator, CrudeOil, Plastic, HeavyOilResidue, Rubber,
        Fuel, PolymerResin, Turbofuel, RocketFuel, IonizedFuel, SteelIngot, SteelBeam, SteelPipe,
        Water, NitrogenGas, Bauxite, AluminaSolution, AluminumScrap, AluminumIngot, AluminumCasing, AlcladAluminumSheet,
        Uranium, EncasedUraniumCell, UraniumFuelRod, UraniumWaste, NonFissileUranium, PlutoniumPellet, EncasedPlutoniumCell, PlutoniumFuelRod,
        PlutoniumWaste, Ficsonium, FicsoniumFuelRod, AILimiter, BlackPowder, EncasedIndustrialBeam, Stator, Motor,
        AutomatedWiring, VersatileFramework, ElectromagneticControlRod, MagneticFieldGenerator, SulfuricAcid, NitricAcid, CompactedCoal, Battery,
        HeatSink, CircuitBoard, Computer, HighSpeedConnector, Supercomputer, CrystalOscillator, HeavyModularFrame, FusedModularFrame,
        RadioControlUnit, PressureConversionCube, NuclearPasta, SingularityCell, PowerShard, SuperpositionOscillator, NeuralQuantumProcessor, AIExpansionServer,
        AlienPowerMatrix
    ];

    // The item with this name, for [InlineData] (an attribute can only hold simple values like text, not an object).
    // Use it with nameof, like [InlineData(nameof(TestItems.IronOre))], so a typo still does not compile.
    public static Item Get(string name) => All.Single(item => item.Name == name);

    // The same, but null stays null (for a step with no input, like an ore).
    public static Item? GetOrNull(string? name) => name is null ? null : Get(name);
}
