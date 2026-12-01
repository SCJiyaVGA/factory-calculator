// Week 7 (#32): Claude made this file with only the TODOs. Jiya writes the code.
// Tests: ItemTests (IsFluid_Fluid_IsTrue, IsFluid_Solid_IsFalse)
namespace FactoryCalculator.Core.Models;

using FactoryCalculator.Core.Enums;


// Week 7 (#32, shape changed by Claude on Jiya's ask): every item has its own GUID Id from recipes.json (Spec.md).
// Old: public record Item(string Name, ItemType Type, string Group)
public record Item(Guid Id, string Name, ItemType Type, string Group)
{
    public bool IsFluid => Type == ItemType.Fluid;
}