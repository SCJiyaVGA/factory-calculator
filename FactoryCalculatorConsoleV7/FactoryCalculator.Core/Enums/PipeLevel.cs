namespace FactoryCalculator.Core.Enums;

// Week 7 (#33, added by Claude on Jiya's ask, shape only): the pipe levels the game has.
// Spec.md: pipes only have Mk.1 and Mk.2. The page has no pipe dropdown: the pipe level comes from the
// belt level (PipeSpeeds.LevelFor). Mk1 is first, so default(PipeLevel) is Mk1.
public enum PipeLevel
{
    Mk1,
    Mk2
}
