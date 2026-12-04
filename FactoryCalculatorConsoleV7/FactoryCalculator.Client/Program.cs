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
RecipeBook book;
try
{
    book = new Recipes().Parse(baseRecipe);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine(ex.Message);
    return;
}
var calculator = new Calculator(book.Recipes);

List<Item> allItems = book.Items;
for (int i = 0; i < allItems.Count; i++)
{
    Console.WriteLine($"({i + 1}) {DisplayName.For(allItems[i])}");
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

Console.WriteLine($"How many {DisplayName.For(itemSelection)} per minute do you want to produce?");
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

// Week 6 (#27, question by Claude): one node quality for all Miners, Oil Extractors and Resource Well Extractors.
// Jiya's InputValidator.ParseQuality reads the answer: 1, 2, 3, or Enter alone for Impure.
NodeQuality? nodeQuality = null;
Console.WriteLine("Which node quality do the Miners, Oil Extractors and Resource Well Extractors stand on?");
Console.WriteLine("1. Impure  2. Normal  3. Pure  (press Enter for Impure)");
while (true)
{
    string? qualityInput = Console.ReadLine();
    nodeQuality = InputValidator.ParseQuality(qualityInput);
    if (nodeQuality != null)
    {
        break;
    }
    Console.WriteLine("Invalid quality. Please enter 1, 2 or 3, or press Enter for Impure.");
}


Dictionary<int, NodeQuality> quality = new();
var result = calculator.Calculate(itemSelection, amount.Value);
for (int i = 0; i < result.Steps.Count; i++)
{
    if (result.Steps[i].Quality is not null)
    {
        quality[i] = nodeQuality.Value;
    }
}
result = calculator.Calculate(itemSelection, amount.Value, quality);



Console.WriteLine($"To make {amount} {DisplayName.For(itemSelection)} you will need: ");

foreach (var step in result.Steps)
{
    string needsText = "nothing";
    if (step.Inputs.Count != 0)
    {
        var inputTexts = new List<string>();
        foreach (var input in step.Inputs)
        {
            inputTexts.Add($"{input.PerMinute:0.##} {DisplayName.For(input.Item)}");
        }
        needsText = string.Join(" + ", inputTexts);
    }
    Console.WriteLine($"{DisplayName.For(step.Machine)} x {step.MachineCount} makes {step.OutputPerMinute:0.##} {DisplayName.For(step.Item)} needs {needsText}");

}

foreach (var rawMaterial in result.RawMaterials)
{
    Console.WriteLine($"You will need: {DisplayName.For(rawMaterial.Item)} {RateText.For(rawMaterial.Item, rawMaterial.PerMinute)}");
}

foreach (var byProduct in result.ByProducts)
{
    Console.WriteLine($"You will also get: {DisplayName.For(byProduct.Item)} {RateText.For(byProduct.Item, byProduct.PerMinute)}");
}