var itemsPerMinute = 0;
while (true)
{
    Console.WriteLine("How many iron plates you want to create per minute");
    string? itemsPerMinuteInput = Console.ReadLine();
    itemsPerMinute = int.TryParse(itemsPerMinuteInput, out int parsed) ? parsed : 0;
    if (itemsPerMinute >= 1)
    {
        break;
    }
    Console.WriteLine("Please enter a positive whole number greater than 0");
    
}

var constructor = (int)Math.Ceiling(itemsPerMinute / 20.0);
var ironIngots = itemsPerMinute * (30.0/20.0);
var smelter = (int)Math.Ceiling(ironIngots / 30.0);
var ironOre = ironIngots * (30.0/30.0);
var miner = (int)Math.Ceiling(ironOre / 30.0);

Console.WriteLine($"for {itemsPerMinute} iron plates per minute you will need:");
Console.WriteLine($"{constructor} constructors will produce {itemsPerMinute} iron plates per minute");
Console.WriteLine($"{constructor} constructors will need {FormatAmount(ironIngots)} iron ingots per minute");
Console.WriteLine($"{smelter} smelters will produce {FormatAmount(ironIngots)} iron ingots per minute");
Console.WriteLine($"{smelter} smelters will need {FormatAmount(ironOre)} iron ore per minute");
Console.WriteLine($"{miner} miners will produce {FormatAmount(ironOre)} iron ore per minute");
Console.WriteLine("Machines Needed:");
Console.WriteLine($"Constructors: {constructor}");
Console.WriteLine($"Smelters: {smelter}");
Console.WriteLine($"Miners: {miner}");
Console.WriteLine($"Raw Resources Needed:");
Console.WriteLine($"Iron Ore: {FormatAmount(ironOre)}");

static string FormatAmount(double input)
{
    return $"{input:0.##}";
}