namespace FactoryCalculator.Core.Calculation;

using FactoryCalculator.Core.Enums;
using FactoryCalculator.Core.Models;

// The Miner level rules from Spec.md, in one place.
// Tests: MinerLevelsTests
public static class MinerLevels
{
    // How many times the Mk.1 rate a Miner makes on this level.
    public static double Multiplier(MinerLevel level) => level switch
    {
        MinerLevel.Mk1 => 1.0,
        MinerLevel.Mk2 => 2.0,
        MinerLevel.Mk3 => 4.0,
        _ => throw new ArgumentOutOfRangeException(nameof(level))
    };

    // The multiplier of one machine: Multiplier(levels.Miner) for a Miner, 1.0 for every other machine.
    // levels null = no levels, so a Miner is Mk.1.
    public static double MultiplierFor(Machine machine, LineLevels? levels) =>
        machine == Machine.Miner ? Multiplier(levels?.Miner ?? MinerLevel.Mk1) : 1.0;
}
