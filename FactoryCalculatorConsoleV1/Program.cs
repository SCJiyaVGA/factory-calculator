Console.WriteLine("How many iron plates you want to create per minute");
string? itemsPerMinuteInput = Console.ReadLine();
int itemsPerMinute = int.TryParse(itemsPerMinuteInput, out int result) ? result : 0;
while (itemsPerMinute < 1)
{
    Console.WriteLine("Please enter a number greater than 0");
    itemsPerMinuteInput = Console.ReadLine();
    itemsPerMinute = int.TryParse(itemsPerMinuteInput, out result) ? result : 0;
}
Console.WriteLine($"iron plates: {itemsPerMinute}");
double constructor = Math.Ceiling(itemsPerMinute / 20.0);
double ironIngots = itemsPerMinute * (30.0/20.0);
double smelter = Math.Ceiling(ironIngots / 30.0);
double ironOre = ironIngots * (30.0/30.0);
double miner = Math.Ceiling(ironOre / 30.0);
Console.WriteLine($"for: {itemsPerMinute} iron plates per minute you will need:");
Console.WriteLine($"{constructor} constructors will produce {itemsPerMinute} iron plates per minute");
Console.WriteLine($"{ironIngots:0.##} constructors will need {ironIngots:0.##} iron ingots per minute");
Console.WriteLine($"{smelter} smelters will produce {ironIngots:0.##} iron ingots per minute");
Console.WriteLine($"{smelter} smelters will need {ironOre:0.##} iron ore per minute");
Console.WriteLine($"{miner} miners will produce {ironOre:0.##} iron ore per minute");
Console.WriteLine($"Machines Needed:");
Console.WriteLine($"Constructors: {constructor}");
Console.WriteLine($"Smelters: {smelter}");
Console.WriteLine($"Miners: {miner}");
Console.WriteLine($"Raw Resources Needed:");
Console.WriteLine($"Iron Ore: {ironOre:0.##}");