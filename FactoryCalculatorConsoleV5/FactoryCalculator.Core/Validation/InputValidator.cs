namespace FactoryCalculator.Core.Validation;
using FactoryCalculator.Core.Enums;  

public static class InputValidator
{
    //This method is used to test that a number from the user input can be parsed into an integer. 
    // The expected result is the integer value of the input, or null if the input is invalid.
    public static int? ParseAmount(string? input)
    {
        if (int.TryParse(input, out int amount) && amount > 0)
        {
            return amount;
        }
        return null;
    }

    //This method is used to test that a choice from the user input can be parsed into an item from the list. 
    // The expected result is the item at that place in the list, or null if the choice is invalid.
    public static Item? ParseItemChoice(string? input, List<Item> items)
    {
        if (int.TryParse(input, out int choice) && choice > 0 && choice <= items.Count)
        {
            return items[choice - 1];
        }
        return null;
    }
}