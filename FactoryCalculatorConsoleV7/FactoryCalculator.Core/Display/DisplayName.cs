namespace FactoryCalculator.Core.Display;

using System.Text;
using FactoryCalculator.Core.Enums;
using FactoryCalculator.Core.Models;

// STUB: written by Claude so the tests compile. Jiya: replace the throws with your code.
// Tests: DisplayNameTests
public static class DisplayName
{
    // TODO (Jiya): #32 use the item's Name (a record's ToString() gives "Item { Name = ... }"), and use the new Item from Models.
    // Item.None is gone, so the "Please select an item" check for it goes away too. Tests: DisplayNameTests
    // Gives the item name with a space before each new word, like "Copper Ingot".
    public static string For(Item item)
    {
        return SplitCamelCase(item.ToString());
    }

    // Gives the machine name, like "Constructor".
    public static string For(Machine machine)
    {
        return SplitCamelCase(machine.ToString());
    }

    //Method to split camel case strings into separate words with spaces
    private static string SplitCamelCase(string input)
    {
        if (string.IsNullOrEmpty(input) || input == Item.None.ToString())
        {
            return "Please select an item";
        }
        var builder = new StringBuilder();
        for (int i = 0; i < input.Length; i++)
        {
            var c = input[i];
            if (char.IsUpper(c) && builder.Length > 0 && i + 1 < input.Length && char.IsLower(input[i + 1]))
            {
                builder.Append(' ');
            }
            builder.Append(c);
        }
        return builder.ToString();
    }
}
