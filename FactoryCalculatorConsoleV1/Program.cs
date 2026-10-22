var itemsPerMinute = 0;
while (true)
{
    Console.WriteLine("How many iron plates do you want to create per minute?");
    string? itemsPerMinuteInput = Console.ReadLine();
    itemsPerMinute = int.TryParse(itemsPerMinuteInput, out int parsed) ? parsed : 0;
    if (itemsPerMinute >= 1)
    {
        break;
    }
    Console.WriteLine("Please enter a whole number greater than 0");
    
}

var constructor = (int)Math.Ceiling(itemsPerMinute / 20.0);
var ironIngots = itemsPerMinute * (30.0/20.0);
var smelter = (int)Math.Ceiling(ironIngots / 30.0);
var ironOre = ironIngots * (30.0/30.0);
var miner = (int)Math.Ceiling(ironOre / 30.0);

Console.WriteLine($"For {itemsPerMinute} iron plates per minute, you will need:");
WriteNeeded(constructor, "Constructor", "produce", itemsPerMinute, "iron plates");
WriteNeeded(constructor, "Constructor", "need", ironIngots, "iron ingots");
WriteNeeded(smelter, "Smelter", "produce", ironIngots, "iron ingots");
WriteNeeded(smelter, "Smelter", "need", ironOre, "iron ore");
WriteNeeded(miner, "Miner", "produce", ironOre, "iron ore");
Console.WriteLine($"Total machine needed: {constructor} {Pluralize(constructor, "Constructor")}, {smelter} {Pluralize(smelter, "Smelter")}, {miner} {Pluralize(miner, "Miner")}");
Console.WriteLine($"Raw ore needed: {ironOre} iron ores");

static void WriteNeeded(int count, string machine, string action, double amount, string item)
{
    machine = count == 1 ? machine : machine + "s";
    Console.WriteLine($"{count} {machine} will {action} {FormatAmount(amount)} {item} per minute");
}

static string Pluralize(int count, string machine)
{
    return machine = count == 1 ? machine : machine + "s";
}

static string FormatAmount(double input)
{
    return $"{input:0.##}";
}


