namespace FactoryCalculator.Core.Enums;

// Week 7 (#33, added by Claude on Jiya's ask, shape only): the pipe levels the game has.
// Spec.md: pipes only have Mk.1 and Mk.2. The page has its own pipe level dropdown (Week 8, Parking lot),
// both levels go together in LineLevels. Mk1 is first, so default(PipeLevel) is Mk1 (the page starts on Mk.1).
public enum PipeLevel
{
    Mk1,
    Mk2
}
