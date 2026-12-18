namespace FactoryCalculator.Core.Models;

// Week 9 (#44, shape added by Claude): one machine that takes the item off a main line (Spec.md, Manifold for every item).
// There are no flows any more, so a user is a machine (week 8 had a flow and a step here).
//   Makes          the item this user machine makes, for example Iron Plate.
//   MachineNumber  the number of that machine (its Tile.Number), for example 3 for Constructor 3.
//   PerMinute      what this one machine takes off the line: the input on its machine card.
// (Makes, MachineNumber) says which machine it is. With the item of the line it is also the key of a splitter colour.
// Example 14 (60 Iron Plate on Mk.1): new LineUser(ironPlate, 3, 30) = Constructor 3 of Iron Plate takes 30 Iron Ingot.
// Tests: ManifoldTests (Lines_..., Plan_...)
public record LineUser(Item Makes, int MachineNumber, double PerMinute);
