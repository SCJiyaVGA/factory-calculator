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
    OilExtractor
}
