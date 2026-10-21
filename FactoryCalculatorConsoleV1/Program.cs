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
double Constructor = Math.Ceiling(itemsPerMinute / 20.0);
double IronIngots = itemsPerMinute * (30.0/20.0);
double Smelter = Math.Ceiling(IronIngots / 30.0);
double IronOre = IronIngots * (30.0/30.0);
double Miner = Math.Ceiling(IronOre / 30.0);
Console.WriteLine($"for: {itemsPerMinute} iron plates per minute you will need:");
Console.WriteLine($"{Constructor} constructors will produce {itemsPerMinute} iron plates per minute");
Console.WriteLine($"{Constructor} constructors will need {IronIngots:0.##} iron ingots per minute");
Console.WriteLine($"{Smelter} smelters will produce {IronIngots:0.##} iron ingots per minute");
Console.WriteLine($"{Smelter} smelters will need {IronOre:0.##} iron ore per minute");
Console.WriteLine($"{Miner} miners will produce {IronOre:0.##} iron ore per minute");
Console.WriteLine($"Machines Needed:");
Console.WriteLine($"Constructors: {Constructor}");
Console.WriteLine($"Smelters: {Smelter}");
Console.WriteLine($"Miners: {Miner}");
Console.WriteLine($"Raw Resources Needed:");
Console.WriteLine($"Iron Ore: {IronOre:0.##}");