namespace FactoryCalculator.Core.Display;

// Week 9 (#44, stub by Claude, the slow colour round): counts how often every palette colour (1 to Palette.Count)
// is used, like a scoreboard. GetPlan in Home.razor adds every colour it keeps or gives, and asks for the least used
// colour for every new splitter. Same rules as Palette.LeastUsed (Spec.md, Colours): the least used colour, and on a tie
// the first one. But LeastUsed here only looks at the 8 counts, so it does not get slower with more splitters.
// Example: Add(1), Add(3) → LeastUsed() is 2 (2 is used 0 times). Add(0) is not counted (0 means "no colour yet").
// Tests: ColorCounterTests
public class ColorCounter
{
    private readonly int[] counts = new int[Palette.Count + 1];

    // Counts one more use of color. 0 (no colour) is not counted.
    // TODO (Jiya): write Add. Tests: ColorCounterTests (Add_..., and every test that adds colours)
    public void Add(int color)
    {
        if (color >= 1 && color <= Palette.Count)
        {
            counts[color]++;
        }
    }

    // The least used colour (1 to Palette.Count); on a tie the first one.
    // TODO (Jiya): write LeastUsed. Tests: ColorCounterTests (LeastUsed_...)
    public int LeastUsed()
    {
        return LeastUsedExcept(0);
    }

    // The same as LeastUsed, but skipped is never given back (Spec.md, Colours: the output never gets red by itself).
    // TODO (Jiya): write LeastUsedExcept. Tests: ColorCounterTests (LeastUsedExcept_..., LeastUsed_AfterEveryColor_SameAsPalette)
    public int LeastUsedExcept(int skipped)
    {
        var best = 0;
        for (var color = 1; color <= Palette.Count; color++)
        {
            if (color == skipped)
            {
                continue;
            }
            if (best == 0 || counts[color] < counts[best])
            {
                best = color;
            }
        }
        return best;
    }
}
