// Week 7 (#32): Claude made this file with only the TODOs. Jiya writes the code.
// Tests: ItemTests (IsFluid_Fluid_IsTrue, IsFluid_Solid_IsFalse)
namespace FactoryCalculator.Core.Models;

using FactoryCalculator.Core.Enums;


public record Item(string Name, ItemType Type, string Group)
{
    public bool IsFluid => Type == ItemType.Fluid;
}