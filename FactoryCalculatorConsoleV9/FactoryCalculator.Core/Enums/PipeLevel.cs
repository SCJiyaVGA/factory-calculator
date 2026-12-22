namespace FactoryCalculator.Core.Enums;

// The pipe levels the game has.
// Spec.md: pipes only have Mk.1 and Mk.2. The page has its own pipe level dropdown,
// both levels go together in LineLevels. Mk1 is first, so default(PipeLevel) is Mk1 (the page starts on Mk.1).
public enum PipeLevel
{
    Mk1,
    Mk2
}
