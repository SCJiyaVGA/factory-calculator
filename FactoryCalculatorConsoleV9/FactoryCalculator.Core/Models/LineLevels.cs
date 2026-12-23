namespace FactoryCalculator.Core.Models;

using FactoryCalculator.Core.Enums;

// The three levels of one calculation.
// Spec.md: the user picks the belt level and the pipe level apart. Belt is for solids, Pipe is for fluids.
// Miner is the level of every Miner. It is optional: new LineLevels(belt, pipe) means Miner Mk.1.
// It is a record like Item, so "LineLevels? levels" can be null and has no .Value (an enum with ? has .Value).
public record LineLevels(BeltLevel Belt, PipeLevel Pipe, MinerLevel Miner = MinerLevel.Mk1);
