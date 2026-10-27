namespace FactoryCalculator.Core;

public class Recipes{
    public static List<Recipe> All =
    [
        new Recipe(Item.IronIngot, Machine.Smelter, 30, Item.IronOre, 30),
        new Recipe(Item.IronPlate, Machine.Constructor, 20, Item.IronIngot, 30),
        new Recipe(Item.CopperIngot, Machine.Smelter, 30, Item.CopperOre, 30),
        new Recipe(Item.Wire, Machine.Constructor, 60, Item.CopperIngot, 30),
        new Recipe(Item.Cable, Machine.Constructor, 30, Item.Wire, 60),
        new Recipe(Item.IronOre, Machine.Miner, 30, null, 0),
        new Recipe(Item.CopperOre, Machine.Miner, 30, null, 0)
    ];
}