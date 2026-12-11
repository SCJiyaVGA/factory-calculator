namespace FactoryCalculator.Core.Models;

using FactoryCalculator.Core.Enums;

// Week 8 (#38, shape added by Claude): one Miner on a main belt (Spec.md, Manifold).
//   Quality  the node quality of this Miner. Every Miner on a main belt has its own dropdown on the page.
//   Tile     the machine card of this Miner, the same record the other machines use:
//              Number           1 for the first Miner, 2 for the second, ...
//              Use              1.0, only the last Miner can be less
//              Inputs           empty: a Miner needs nothing
//              OutputPerMinute  what this Miner puts on the main belt: Miner Output * Use
// Example 13 (100 Screw on Mk.1): new BeltMiner(NodeQuality.Normal, new MachineTile(1, 25.0 / 60, [], 25)).
// Tests: ManifoldTests
public record BeltMiner(NodeQuality Quality, MachineTile Tile);
