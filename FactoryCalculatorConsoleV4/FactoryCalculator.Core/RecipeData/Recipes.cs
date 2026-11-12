namespace FactoryCalculator.Core.RecipeData;
using FactoryCalculator.Core.Models;
using FactoryCalculator.Core.Enums;

public class Recipes{
    public static List<Recipe> All =
    [
        new Recipe(Item.IronOre, Machine.Miner, 30, null, 0),
        new Recipe(Item.IronIngot, Machine.Smelter, 30, Item.IronOre, 30),
        new Recipe(Item.IronPlate, Machine.Constructor, 20, Item.IronIngot, 30),

        new Recipe(Item.CopperOre, Machine.Miner, 30, null, 0),
        new Recipe(Item.CopperIngot, Machine.Smelter, 30, Item.CopperOre, 30),
        new Recipe(Item.Wire, Machine.Constructor, 60, Item.CopperIngot, 30),
        new Recipe(Item.Cable, Machine.Constructor, 30, Item.Wire, 60),

        new Recipe(Item.CateriumOre, Machine.Miner, 30, null, 0),
        new Recipe(Item.CateriumIngot, Machine.Smelter, 30, Item.CateriumOre, 30),
        new Recipe(Item.Quickwire, Machine.Constructor, 150, Item.CateriumIngot, 30),

        new Recipe(Item.Limestone, Machine.Miner, 30, null, 0),
        new Recipe(Item.Concrete, Machine.Constructor, 15, Item.Limestone, 30),
    ];

    public List<Recipe> Parse(string json)
    {
        throw new NotImplementedException();
    }

    public List<Recipe> LoadDefault()
    {
        throw new NotImplementedException();
    }
}