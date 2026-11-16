using FactoryCalculator.Core.Enums;
using FactoryCalculator.Core.Validation;
using FactoryCalculator.Core.RecipeData;
using FactoryCalculator.Core.Calculation;

Item? itemSelection = null;
int? amount = null;
var recipes = new Recipes().LoadDefault();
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
    if(itemSelection != null)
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
    if(amount != null)
    {
     break;
    }
    Console.WriteLine("Invalid amount. Please enter a whole number greater than 0");
}

var result = calculator.Calculate(itemSelection.Value, amount.Value);
 Console.WriteLine($"To make {amount} {itemSelection} you will need: ");

foreach (var step in result.Steps)
{
    // STUB (week 5, Claude): step.Input does not exist any more (Step has a list of Inputs now).
    // Jiya: your old two lines are below as a comment. Replace the throw with your new code.
    // string needsText = step.Input == null ? "nothing": $"{step.InputPerMinute:##} {step.Input}";
    // Console.WriteLine($"{step.Machine} x {step.MachineCount} makes {step.OutputPerMinute:##} {step.Item} needs {needsText}");
    throw new NotImplementedException("Week 5: show every input of the step");
}

foreach (var rawMaterial in result.RawMaterials)
{
    Console.WriteLine($"You will need: {rawMaterial.PerMinute:##} {rawMaterial.Item}");
}
