namespace FactoryCalculator.Core.Display;

using System.Text;
using FactoryCalculator.Core.Enums;
using FactoryCalculator.Core.Models;


// Tests: DisplayNameTests
public static class DisplayName
{
    // Gives the item name with a space before each new word, like "Copper Ingot".
    public static string For(Item item)
    {
        return SplitCamelCase(item.Name);
    }

    // Gives the machine name, like "Constructor".
    public static string For(Machine machine)
    {
        return SplitCamelCase(machine.ToString());
    }

    //Method to split camel case strings into separate words with spaces
    private static string SplitCamelCase(string input)
    {
        if (string.IsNullOrEmpty(input))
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
