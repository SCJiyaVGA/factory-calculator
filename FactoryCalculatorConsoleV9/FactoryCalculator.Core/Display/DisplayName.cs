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

    // Gives the machine name for the totals: a Miner has its level, like "Miner Mk.2". Other machines keep their name.
    // Tests: DisplayNameTests (For_MachineAndLevel_...)
    public static string For(Machine machine, MinerLevel level) =>
        machine == Machine.Miner ? $"{For(machine)} {For(level)}" : For(machine);

    // Gives the level name, like "Mk.2". The Miner level dropdown shows it too.
    public static string For(MinerLevel level) => level.ToString().Replace("Mk", "Mk.");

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
