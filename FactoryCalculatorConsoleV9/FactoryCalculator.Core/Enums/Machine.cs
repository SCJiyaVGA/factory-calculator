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
    // Refinery makes Plastic, Oil Extractor makes Crude Oil (needs nothing, like a Miner).
    Refinery,
    OilExtractor,
    // Water Extractor and Resource Well Extractor need nothing, like a Miner.
    // The Nuclear Power Plant "recipe" is the fuel rod it burns, and the waste it makes.
    WaterExtractor,
    ResourceWellExtractor,
    Blender,
    Manufacturer,
    QuantumEncoder,
    NuclearPowerPlant
}
