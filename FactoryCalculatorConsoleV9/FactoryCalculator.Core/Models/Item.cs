// Tests: ItemTests (IsFluid_Fluid_IsTrue, IsFluid_Solid_IsFalse)
namespace FactoryCalculator.Core.Models;

using FactoryCalculator.Core.Enums;

// Every item has its own GUID Id from recipes.json (Spec.md).
public record Item(Guid Id, string Name, ItemType Type, string Group)
{
    public bool IsFluid => Type == ItemType.Fluid;
}