namespace FactoryCalculator.Core.Calculation;

using FactoryCalculator.Core.Enums;

// Week 6 (#27): the node quality rules from Spec.md, in one place.
// Tests: NodeQualitiesTests

public static class NodeQualities
{
    // How many times the rate in recipes.json a machine makes on this quality.
    // recipes.json has the Impure rate (Miner 30, Oil Extractor 60, Resource Well Extractor 30).
    public static double Multiplier(NodeQuality quality) => quality switch
    {
        NodeQuality.Impure => 1.0,
        NodeQuality.Normal => 2.0,
        NodeQuality.Pure => 4.0,
        _ => throw new ArgumentOutOfRangeException(nameof(quality))
    };
    public static List<Machine> All =>
    [
        Machine.Miner, Machine.OilExtractor, Machine.ResourceWellExtractor
    ];
    // true when this machine stands on a node, so it has a quality.
    // The machine type decides, not "the recipe has no inputs":
    // the Water Extractor and the Converter (Excited Photonic Matter) need nothing too, but have no quality.
    public static bool HasQuality(Machine machine) => All.Contains(machine);

    // The multiplier of one step: 1.0 when the step has no quality (null), else Multiplier(quality).
    // STUB: written by Claude so the tests compile. Calculate and MachineBreakdown both use it.
    // TODO (Jiya): move your Task B rule from CalculateBox here. Tests: MultiplierOrOne_...
    public static double MultiplierOrOne(NodeQuality? quality) => throw new NotImplementedException();
}
