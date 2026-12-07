namespace FactoryCalculator.Core.Models;

// Week 8 (#38, shape added by Claude): one main belt of one ore (Spec.md, Manifold).
//   Ore        the item on this belt: everything a Miner makes, also Limestone and Coal.
//   Number     counts only the main belts of this ore: Iron Ore main belt 1, Iron Ore main belt 2, Coal main belt 1.
//   PerMinute  the Main belt load: the PerMinute of all its Feeds added up.
//   Miners     the Miners at the start of the belt, in order.
//   Feeds      the inputs this belt feeds, in belt order (Splitter 1 first, the last one takes the end of the belt).
// Example 13 (100 Screw on Mk.1): Iron Ore main belt 1, PerMinute 25, 1 Miner, 2 Feeds.
// Tests: ManifoldTests
public record MainBelt(Item Ore, int Number, double PerMinute, List<BeltMiner> Miners, List<BeltFeed> Feeds);
