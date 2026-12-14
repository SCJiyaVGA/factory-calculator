namespace FactoryCalculator.Core.Models;

using FactoryCalculator.Core.Enums;

// Week 9 (#44, shape added by Claude): one machine that makes the item of a main line (Spec.md, Manifold for every item).
// It takes the place of BeltMiner (only Miners) and works for every machine.
//   Machine  the machine of the recipe, for example Smelter, Constructor or Miner.
//   Quality  the node quality of a Miner, an Oil Extractor or a Resource Well Extractor; null for every other machine
//            (also for the Water Extractor, it has no quality).
//   Tile     the machine card, the same record the other machine cards use:
//              Number           counts all makers of one item over all its lines (Smelter 3 can be the first on belt 2)
//              Use              1.0, only the last maker of a line can be less
//              Inputs           what this ONE machine needs (each input is a user of a line of that input item)
//              OutputPerMinute  what this machine puts on the line: Machine Output * Use
// Example 14 (60 Iron Plate on Mk.1): new LineMaker(Machine.Miner, NodeQuality.Normal, new MachineTile(2, 0.5, [], 30)).
// Tests: ManifoldTests (Makers_..., Lines_..., Plan_...)
public record LineMaker(Machine Machine, NodeQuality? Quality, MachineTile Tile);
