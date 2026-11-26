namespace FactoryCalculator.Core.Enums;

public enum Machine
{
    Miner,
    Smelter,
    Constructor,
    Converter,
    ParticleAccelerator,
    Assembler,
    Foundry,
    // Week 6 (#24, added by Claude, data only): Refinery makes Plastic, Oil Extractor makes Crude Oil (needs nothing, like a Miner).
    Refinery,
    OilExtractor,
    // Week 6 (two-output recipes, added by Claude, data only): the machines the new recipes need.
    // Water Extractor and Resource Well Extractor need nothing, like a Miner.
    // The Nuclear Power Plant "recipe" is the fuel rod it burns, and the waste it makes.
    WaterExtractor,
    ResourceWellExtractor,
    Blender,
    Manufacturer,
    QuantumEncoder,
    NuclearPowerPlant
}
