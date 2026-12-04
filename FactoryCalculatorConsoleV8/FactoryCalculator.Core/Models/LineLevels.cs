namespace FactoryCalculator.Core.Models;

using FactoryCalculator.Core.Enums;

// Week 8 (Parking lot: belt and pipe split, shape added by Claude on Jiya's ask): the two levels of one calculation.
// Spec.md: the user picks the belt level and the pipe level apart. Belt is for solids, Pipe is for fluids.
// It is a record like Item, so "LineLevels? levels" can be null and has no .Value (an enum with ? has .Value).
public record LineLevels(BeltLevel Belt, PipeLevel Pipe);
