namespace FactoryCalculator.Core.RecipeData;
using FactoryCalculator.Core.Enums;

public static class ItemGroups
{
    // The dropdown groups: Iron, Copper, Caterium, Limestone, Quartz, Coal, SAM, each with its items from ore to last product.
    public static Dictionary<string, List<Item>> All => new( )
    {
        [""] = [Item.None],
        ["Iron"] = [Item.IronOre, Item.IronIngot, Item.IronPlate, Item.IronRod, Item.Screw, Item.IronRebar, Item.Rotor, Item.ReinforcedIronPlate, Item.ModularFrame, Item.SmartPlating],
        ["Copper"] = [Item.CopperOre, Item.CopperIngot, Item.Wire, Item.Cable, Item.CopperSheet, Item.CopperPowder],
        ["Caterium"] = [Item.CateriumOre, Item.CateriumIngot, Item.Quickwire],
        ["Limestone"] = [Item.Limestone, Item.Concrete],
        ["Quartz"] = [Item.RawQuartz, Item.QuartzCrystal, Item.Silica],
        ["Coal"] = [Item.Coal, Item.Diamonds, Item.TimeCrystal],
        ["Sulfur"] = [Item.Sulfur],
        ["SAM"] = [Item.Sam, Item.ReanimatedSam, Item.DarkMatterResidue],
        ["Steel"] = [Item.SteelIngot, Item.SteelBeam, Item.SteelPipe],
        ["MixedInput"] = [Item.AILimiter, Item.BlackPowder, Item.EncasedIndustrialBeam, Item.Stator, Item.Motor, Item.AutomatedWiring, Item.VersatileFramework, Item.ElectromagneticControlRod, Item.MagneticFieldGenerator]
    };
}
