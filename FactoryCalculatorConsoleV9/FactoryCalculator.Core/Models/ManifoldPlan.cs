namespace FactoryCalculator.Core.Models;

// Week 9 (#44, shape added by Claude): what Manifold.Plan gives back (Spec.md, Manifold for every item).
// There are no flows any more: the page shows this plan (week 8 had a plan of flows here).
//   Item       the item you asked for.
//   Wanted     how many of it per minute.
//   Output     the one line of the item you asked for: its makers, no users. Its PerMinute is Wanted
//              (it can be over the line speed, then the page shows the warning of BeltText.OutputWarning).
//   MainLines  every main belt and main pipe of the other items, in the order of Manifold.ItemOrder
//              (the first input of the output first, the ores last), and the lines of one item in number order.
//   Totals     every maker counted once, with the raw materials and by-products of the whole wanted amount (Manifold.Totals).
// Example 14 (60 Iron Plate on Mk.1): Output = Iron Plate (3 Constructors), MainLines = Iron Ingot main belt 1 and 2,
// Iron Ore main belt 1 and 2.
// Tests: ManifoldTests (Plan_...)
public record ManifoldPlan(Item Item, double Wanted, MainLine Output, List<MainLine> MainLines, CalculationResult Totals);
