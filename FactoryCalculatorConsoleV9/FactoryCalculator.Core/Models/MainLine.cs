namespace FactoryCalculator.Core.Models;

// Week 9 (#44, shape added by Claude): one main belt or one main pipe of one item (Spec.md, Manifold for every item).
// "Line" is the Spec word for a belt or a pipe: a solid item has main belts, a fluid has main pipes.
//   Item       the item on this line, for example Iron Ingot or Water.
//   Number     counts only the lines of this item: Iron Ingot main belt 1, Iron Ingot main belt 2, Water main pipe 1.
//   PerMinute  the Main belt load: the PerMinute of all its Users added up (for the output: the wanted amount).
//   Makers     the machines that put the item on this line, in order (the first one starts the line, the others have a merger).
//   Users      the machines that take the item off this line, in order (Splitter 1 first, the last one takes the End of belt).
//              The output (the item you asked for) is a MainLine with no Users.
// Example 14 (60 Iron Plate on Mk.1): Iron Ingot main belt 2 has PerMinute 30, 1 maker (Smelter 3) and 1 user (Constructor 3).
// Tests: ManifoldTests (Lines_..., Plan_...)
public record MainLine(Item Item, int Number, double PerMinute, List<LineMaker> Makers, List<LineUser> Users)
{
    // The by-products of all makers of this line (Spec.md: By-product of a main belt = Main belt load * (By-product Output / Machine Output)).
    // They go in a container next to the makers, not on a main line. Empty when the recipe has no by-product.
    // Jiya fills it in Lines, like Step's ByProducts: new MainLine(...) { ByProducts = ... }
    // Tests: ManifoldTests (Lines_Plastic_..., Plan_Plastic_...)
    public List<RecipeOutput> ByProducts { get; init; } = [];
}
