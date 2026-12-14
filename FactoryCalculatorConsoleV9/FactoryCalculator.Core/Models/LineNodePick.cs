namespace FactoryCalculator.Core.Models;

using FactoryCalculator.Core.Enums;

// Week 9 (#44, shape added by Claude for the page): the user picked a node quality in the dropdown of one maker
// on a main line (a Miner, an Oil Extractor or a Resource Well Extractor). MainLineCard sends it up to the page,
// like MinerPick does for the old main belt card.
//   Item and Number  which line: Iron Ore main belt 2 = (ironOre, 2)
//   Place            which maker on that line: 1 for the first maker, 2 for the second, ...
//                    Not the machine number: machine numbers count over all lines of one item (Miner 3 can be the
//                    first maker of belt 2), and the Spec keeps a pick for "the same item, the same main belt number,
//                    the same place on that belt".
//   Quality          the new pick
// Example: new LineNodePick(ironOre, 2, 1, NodeQuality.Pure) = the first Miner of Iron Ore main belt 2 is now Pure.
// Tests: MainLineCardTests (Node_...)
public record LineNodePick(Item Item, int Number, int Place, NodeQuality Quality);
