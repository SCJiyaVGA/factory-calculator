namespace FactoryCalculator.Core.Enums;

// Week 7 (#33, added by Claude, shape only): the level of all belts of one calculation.
// Spec.md: the user picks the belt level and the pipe level apart (both go together in LineLevels).
// Mk1 is first, so default(BeltLevel) is Mk1 (the page starts on Mk.1).
public enum BeltLevel
{
    Mk1,
    Mk2,
    Mk3,
    Mk4,
    Mk5,
    Mk6
}
