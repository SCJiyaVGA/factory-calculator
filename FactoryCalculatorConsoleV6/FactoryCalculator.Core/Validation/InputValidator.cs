namespace FactoryCalculator.Core.Validation;

using System.Xml.Serialization;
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

    // Week 6 (#27): the console question for the node quality (Spec.md).
    // "1" is Impure, "2" is Normal, "3" is Pure, and Enter alone ("") is Impure (the default).
    // Anything else gives null, so the console shows an error and asks again.
    // STUB: written by Claude so the tests compile.
    // TODO (Jiya): replace the throw with your code. Tests: InputValidatorTests (ParseQuality_...)
    public static NodeQuality? ParseQuality(string? input)
    {
        if (input == "")
        {
            return NodeQuality.Impure;
        }
        if (!int.TryParse(input, out int choice))
        {
            return null;
        }
        return choice switch
        {
            1 => NodeQuality.Impure,
            2 => NodeQuality.Normal,
            3 => NodeQuality.Pure,
            _ => (NodeQuality?)null
        };
    }
}