namespace FactoryCalculator.Core.Models;

using FactoryCalculator.Core.Enums;

// Week 8 (#38, shape added by Claude for the page): the user picked a node quality in the dropdown of one Miner
// on a main belt. MainBeltCard sends it up to Home, like QualityPick does for a step.
//   Ore and Number  which main belt: the key (ore, number) of minerPicks on the page
//   MinerNumber     which Miner on that belt: 1 for the first, the same as its Tile.Number
//   Quality         the new pick
// Example: new MinerPick(ironOre, 1, 2, NodeQuality.Pure) = the second Miner of Iron Ore main belt 1 is now Pure.
// Tests: MainBeltCardTests (Quality_...)
public record MinerPick(Item Ore, int Number, int MinerNumber, NodeQuality Quality);
