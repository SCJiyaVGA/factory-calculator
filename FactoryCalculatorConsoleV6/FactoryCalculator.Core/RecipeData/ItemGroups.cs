namespace FactoryCalculator.Core.RecipeData;

using FactoryCalculator.Core.Enums;

public static class ItemGroups
{
    public static Dictionary<string, List<Item>> All => new()
    {
        [""] = [Item.None],
        ["Iron"] = [Item.IronOre, Item.IronIngot, Item.IronPlate, Item.IronRod, Item.Screw, Item.IronRebar, Item.Rotor, Item.ReinforcedIronPlate, Item.ModularFrame, Item.SmartPlating],
        ["Copper"] = [Item.CopperOre, Item.CopperIngot, Item.Wire, Item.Cable, Item.CopperSheet, Item.CopperPowder],
        ["Caterium"] = [Item.CateriumOre, Item.CateriumIngot, Item.Quickwire],
        ["Limestone"] = [Item.Limestone, Item.Concrete],
        ["Quartz"] = [Item.RawQuartz, Item.QuartzCrystal, Item.Silica],
        ["Coal"] = [Item.Coal, Item.Diamonds, Item.TimeCrystal],
        ["Sulfur"] = [Item.Sulfur],
        // Week 6 (two-output recipes, added by Claude, data only): the new items, by the same group rule.
        // New items are added at the END of the old groups, and four new groups come after Steel.
        ["SAM"] = [Item.Sam, Item.ReanimatedSam, Item.DarkMatterResidue, Item.ExcitedPhotonicMatter, Item.DarkMatterCrystal, Item.FicsiteIngot, Item.FicsiteTrigon, Item.SAMFluctuator],
        ["Oil"] = [Item.CrudeOil, Item.Plastic, Item.HeavyOilResidue, Item.Rubber, Item.Fuel, Item.PolymerResin, Item.Turbofuel, Item.RocketFuel, Item.IonizedFuel],
        ["Steel"] = [Item.SteelIngot, Item.SteelBeam, Item.SteelPipe],
        ["Water"] = [Item.Water],
        ["Nitrogen"] = [Item.NitrogenGas],
        ["Bauxite"] = [Item.Bauxite, Item.AluminaSolution, Item.AluminumScrap, Item.AluminumIngot, Item.AluminumCasing, Item.AlcladAluminumSheet],
        ["Uranium"] = [Item.Uranium, Item.EncasedUraniumCell, Item.UraniumFuelRod, Item.UraniumWaste, Item.NonFissileUranium, Item.PlutoniumPellet, Item.EncasedPlutoniumCell, Item.PlutoniumFuelRod, Item.PlutoniumWaste, Item.Ficsonium, Item.FicsoniumFuelRod],
        ["MixedInput"] = [Item.AILimiter, Item.BlackPowder, Item.EncasedIndustrialBeam, Item.Stator, Item.Motor, Item.AutomatedWiring, Item.VersatileFramework, Item.ElectromagneticControlRod, Item.MagneticFieldGenerator,
            Item.SulfuricAcid, Item.NitricAcid, Item.CompactedCoal, Item.Battery, Item.HeatSink, Item.CircuitBoard, Item.Computer, Item.HighSpeedConnector, Item.Supercomputer, Item.CrystalOscillator,
            Item.HeavyModularFrame, Item.FusedModularFrame, Item.RadioControlUnit, Item.PressureConversionCube, Item.NuclearPasta, Item.SingularityCell, Item.PowerShard,
            Item.SuperpositionOscillator, Item.NeuralQuantumProcessor, Item.AIExpansionServer, Item.AlienPowerMatrix]
    };
}
