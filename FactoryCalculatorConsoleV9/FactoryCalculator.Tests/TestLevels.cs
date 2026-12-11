// Written by Claude for the tests (Week 8, Parking lot: belt and pipe split).
// Why this file: before, one BeltLevel also gave the pipe level (belt Mk.1 → pipe Mk.1, belt Mk.2 to Mk.6 → pipe Mk.2).
// Now the tests give both levels in one LineLevels. These are the same pairs as before, so all old numbers stay.
// An attribute like [InlineData] can not hold a LineLevels (only simple values), so Theory tests take
// a BeltLevel and a PipeLevel and make the LineLevels inside the test.
using FactoryCalculator.Core.Enums;
using FactoryCalculator.Core.Models;

namespace FactoryCalculator.Tests;

public static class TestLevels
{
    public static LineLevels BeltMk1PipeMk1 { get; } = new(BeltLevel.Mk1, PipeLevel.Mk1);
    public static LineLevels BeltMk2PipeMk2 { get; } = new(BeltLevel.Mk2, PipeLevel.Mk2);
    public static LineLevels BeltMk6PipeMk2 { get; } = new(BeltLevel.Mk6, PipeLevel.Mk2);
}
