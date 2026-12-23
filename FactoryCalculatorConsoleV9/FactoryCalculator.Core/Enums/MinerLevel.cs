namespace FactoryCalculator.Core.Enums;

// The level of all Miners of one calculation (Spec.md, Miner level).
// The user picks one level for every Miner, like the belt level (LineLevels holds all three levels).
// Mk1 is first, so default(MinerLevel) is Mk1 (the page starts on Mk.1).
public enum MinerLevel
{
    Mk1,
    Mk2,
    Mk3
}
