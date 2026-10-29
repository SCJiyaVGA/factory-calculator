using FactoryCalculator.Core;
using FactoryCalculator.Client;

Item? itemSelection = null;
int? amount = null;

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





