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
    public static double MultiplierOrOne(NodeQuality? quality)
    {
        if (quality is null)
        {
            return 1.0;
        }
        else
        {
            return NodeQualities.Multiplier(quality.Value);
        }
    }

    // Week 9 (#45, stub by Claude): what the "Node quality" dropdown at the top shows (Spec.md: Node quality for all nodes).
    //   qualities  the quality of every node on the page (every Miner, Oil Extractor, Resource Well Extractor)
    //   lastPick   the last pick of the top dropdown (Normal at the start)
    // Gives back:
    //   - lastPick when qualities is empty (the page has no node)
    //   - that quality when every quality in the list is the same
    //   - null when they are different: the top shows "Mixed"
    // Example: [Pure, Pure] -> Pure, [Pure, Impure] -> null, [] with lastPick Normal -> Normal.
    // Tests: NodeQualitiesTests (Common_...)
    public static NodeQuality? Common(List<NodeQuality> qualities, NodeQuality lastPick)
    {
        // TODO (Jiya): write Common (the rules are in the comment above).
        if (qualities.Count == 0)
        {
            return lastPick;
        }
        else if (qualities.All(quality => quality == qualities[0]))
        {
            return qualities[0];
        }
        else
        {
            return null;
        }
    }
}
