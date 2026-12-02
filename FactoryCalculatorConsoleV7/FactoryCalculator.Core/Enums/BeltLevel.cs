namespace FactoryCalculator.Core.Enums;

// Week 7 (#33, added by Claude, shape only): the level of all belts and pipes of one calculation.
// Spec.md: belts and pipes have the same level, the user picks one level for the whole page.
// Mk1 is first, so default(BeltLevel) is Mk1 (the page starts on Mk.1).
// Pipes only have Mk1 and Mk2 (PipeLevel): on Mk2 to Mk6 pipes use Mk2 (see PipeSpeeds.LevelFor).
public enum BeltLevel
{
    Mk1,
    Mk2,
    Mk3,
    Mk4,
    Mk5,
    Mk6
}
