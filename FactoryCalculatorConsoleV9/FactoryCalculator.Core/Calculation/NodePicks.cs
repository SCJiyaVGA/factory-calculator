namespace FactoryCalculator.Core.Calculation;

using FactoryCalculator.Core.Enums;
using FactoryCalculator.Core.Models;

// The node picks of the page (Spec.md: Node quality, Node quality for all nodes): one quality for every maker with a
// node (a Miner, an Oil Extractor or a Resource Well Extractor), per main line. The page keeps one NodePicks, gives
// ByLine to Manifold.Plan, and after every new plan calls Remember, so the next plan keeps the picks.
// Tests: NodePicksTests
public class NodePicks
{
    private Dictionary<(Item Item, int Number), List<NodeQuality>> byLine = new();

    // The picks of every line, key (line item, line number): one pick per maker with a node, in maker order
    // ([0] is the first maker with a node on that line). It is the picks parameter of Manifold.Plan.
    public Dictionary<(Item Item, int Number), List<NodeQuality>> ByLine => byLine;

    // The qualities of the makers of one line that have a quality (Quality is not null), in maker order.
    // Example: makers Miner Pure, Miner Normal → [Pure, Normal]. A line of Smelters → [].
    public static List<NodeQuality> Of(MainLine line)
    {
        return line.Makers.Where(maker => maker.Quality != null).Select(maker => maker.Quality!.Value).ToList();
    }

    // All qualities of a plan: first the output line, then every main line in order (uses Of(line)).
    // The page gives this list to NodeQualities.Common for the top dropdown.
    public static List<NodeQuality> Of(ManifoldPlan plan)
    {
        var qualities = Of(plan.Output);
        foreach (var line in plan.MainLines)
        {
            qualities.AddRange(Of(line));
        }
        return qualities;
    }

    // Keeps the picks of this plan for the next plan: ByLine gets one entry for the output line and one for every
    // main line, key (line.Item, line.Number), value Of(line). Lines that are not in plan are gone afterwards.
    public void Remember(ManifoldPlan plan)
    {
        var newPicks = new Dictionary<(Item item, int Number), List<NodeQuality>>();
        newPicks[(plan.Output.Item, plan.Output.Number)] = Of(plan.Output);
        foreach (var line in plan.MainLines)
        {
            newPicks[(line.Item, line.Number)] = Of(line);
        }
        byLine = newPicks;
    }

    // A pick in the node dropdown of one maker. pick.Place starts at 1, a List at 0.
    public void Set(LineNodePick pick)
    {
        byLine[(pick.Item, pick.Number)][pick.Place - 1] = pick.Quality;
    }

    // A pick in the top dropdown: every pick of every line becomes quality.
    public void SetAll(NodeQuality quality)
    {
        foreach (var picks in byLine.Values)
        {
            for (var i = 0; i < picks.Count; i++)
            {
                picks[i] = quality;
            }
        }
    }

    // A new item: no picks at all.
    public void Clear()
    {
        byLine.Clear();
    }
}
