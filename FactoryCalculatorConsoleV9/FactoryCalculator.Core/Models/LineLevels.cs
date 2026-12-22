namespace FactoryCalculator.Core.Models;

using FactoryCalculator.Core.Enums;

// The two levels of one calculation.
// Spec.md: the user picks the belt level and the pipe level apart. Belt is for solids, Pipe is for fluids.
// It is a record like Item, so "LineLevels? levels" can be null and has no .Value (an enum with ? has .Value).
public record LineLevels(BeltLevel Belt, PipeLevel Pipe);
