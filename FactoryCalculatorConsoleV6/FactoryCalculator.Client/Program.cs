using FactoryCalculator.Core.Enums;
using FactoryCalculator.Core.Validation;
using FactoryCalculator.Core.RecipeData;
using FactoryCalculator.Core.Calculation;
using FactoryCalculator.Core.Models;
using FactoryCalculator.Core.Display;

Item? itemSelection = null;
int? amount = null;
string folder = AppContext.BaseDirectory;
string path = Path.Combine(folder, "recipes.json");
if (!File.Exists(path))
{
    Console.WriteLine($"Could not find recipes.json in {AppContext.BaseDirectory}");
    return;
}
string baseRecipe = File.ReadAllText(path);
List<Recipe> recipes;
try
{
    recipes = new Recipes().Parse(baseRecipe);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine(ex.Message);
    return;
}
var calculator = new Calculator(recipes);

List<Item> allItems = Enum.GetValues(typeof(Item)).Cast<Item>().ToList();
foreach (var item in allItems)
{
    Console.WriteLine($"{allItems.IndexOf(item) + 1}. {item}");
}
Console.WriteLine("Which item you want to produce:");

while (true)
{
    string? itemSelectionInput = Console.ReadLine();
    itemSelection = InputValidator.ParseItemChoice(itemSelectionInput, allItems);
    if (itemSelection != null)
    {
        break;
    }
    Console.WriteLine("Invalid selection. Please enter a number corresponding to the item you want to produce.");
}

Console.WriteLine($"How many {itemSelection} per minute do you want to produce?");
while (true)
{
    string? amountInput = Console.ReadLine();
    amount = InputValidator.ParseAmount(amountInput);
    if (amount != null)
    {
        break;
    }
    Console.WriteLine("Invalid amount. Please enter a whole number greater than 0");
}

var result = calculator.Calculate(itemSelection.Value, amount.Value);
Console.WriteLine($"To make {amount} {itemSelection} you will need: ");

foreach (var step in result.Steps)
{
    string needsText = "nothing";
    if (step.Inputs.Count != 0)
    {
        var inputTexts = new List<string>();
        foreach (var input in step.Inputs)
        {
            inputTexts.Add($"{input.PerMinute:0.##} {input.Item}");
        }
        needsText = string.Join(" + ", inputTexts);
    }
    Console.WriteLine($"{step.Machine} x {step.MachineCount} makes {step.OutputPerMinute:0.##} {step.Item} needs {needsText}");

}

foreach (var rawMaterial in result.RawMaterials)
{
    Console.WriteLine($"You will need: {DisplayName.For(rawMaterial.Item)} {RateText.For(rawMaterial.Item, rawMaterial.PerMinute)}");
}

foreach (var byProduct in result.ByProducts)
{
    Console.WriteLine($"You will also get: {DisplayName.For(byProduct.Item)} {RateText.For(byProduct.Item, byProduct.PerMinute)}");
}