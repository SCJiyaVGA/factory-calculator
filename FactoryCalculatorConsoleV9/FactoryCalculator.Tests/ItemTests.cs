// These tests were written by Claude as the "teammate", before the code exists (week 7, #32).
// Jiya writes the new item type to make them pass:
//   - enum ItemType { Solid, Fluid }          in Core, namespace FactoryCalculator.Core.Enums
//   - record Item(Id, Name, Type, Group)       in Core, namespace FactoryCalculator.Core.Models
//     with IsFluid (true when the Type is Fluid)
// and deletes the old enum Item (Core/Enums/Item.cs).
// Spec.md: every item is an object. An item has its own id (a GUID), name, type (Solid or Fluid) and group.
// Week 7 (#32, after the meeting with Patrizio): the Id was added. These ids are only for these tests,
// they are not the ids in recipes.json (TestItems has those).
using FactoryCalculator.Core.Enums;
using FactoryCalculator.Core.Models;

namespace FactoryCalculator.Tests;

public class ItemTests
{
    private static readonly Guid FirstId = new("00000000-0000-0000-0000-000000000001");
    private static readonly Guid SecondId = new("00000000-0000-0000-0000-000000000002");

//This test is used to test that a new item keeps what it was given.
    // The expected result is the same id, name, type and group back.
    [Fact]
    public void New_KeepsIdNameTypeAndGroup()
    {
        // Act: make an item
        var item = new Item(FirstId, "IronOre", ItemType.Solid, "Iron");

        // Assert: what must come out
        Assert.Equal(FirstId, item.Id);
        Assert.Equal("IronOre", item.Name);
        Assert.Equal(ItemType.Solid, item.Type);
        Assert.Equal("Iron", item.Group);
    }
//End of New Item Test

//This test is used to test items that are fluids (Spec: fluids are shown with m³).
    // The expected result is true.
    [Theory]
    [InlineData("Water", "Water")]
    [InlineData("CrudeOil", "Oil")]
    [InlineData("NitrogenGas", "Nitrogen")]
    public void IsFluid_Fluid_IsTrue(string name, string group)
    {
        // Arrange: a fluid item
        var item = new Item(FirstId, name, ItemType.Fluid, group);

        // Act: ask if the item is a fluid
        var result = item.IsFluid;

        // Assert: what must come out
        Assert.True(result);
    }
//End of Fluid Test

//This test is used to test items that are NOT fluids: an ore, and Plastic (made from a fluid, but a normal item).
    // The expected result is false.
    [Theory]
    [InlineData("IronOre", "Iron")]
    [InlineData("Plastic", "Oil")]
    public void IsFluid_Solid_IsFalse(string name, string group)
    {
        // Arrange: a solid item
        var item = new Item(FirstId, name, ItemType.Solid, group);

        // Act: ask if the item is a fluid
        var result = item.IsFluid;

        // Assert: what must come out
        Assert.False(result);
    }
//End of Not Fluid Test

//This test is used to test that two items with the same id, name, type and group are the same item.
    // The Calculator compares items (==) and adds them up in a Dictionary, so this must work.
    // The expected result is equal, even though they are two different objects.
    [Fact]
    public void Equal_SameValues_AreEqual()
    {
        // Arrange: two separate objects with the same values
        var first = new Item(FirstId, "Water", ItemType.Fluid, "Water");
        var second = new Item(FirstId, "Water", ItemType.Fluid, "Water");

        // Assert: what must come out
        Assert.Equal(first, second);
        Assert.True(first == second);
    }
//End of Same Item Test

//This test is used to test that two items with different names are not the same item.
    // The expected result is not equal.
    [Fact]
    public void Equal_DifferentName_AreNotEqual()
    {
        // Arrange: two items with different names
        var ironOre = new Item(FirstId, "IronOre", ItemType.Solid, "Iron");
        var ironIngot = new Item(FirstId, "IronIngot", ItemType.Solid, "Iron");

        // Assert: what must come out
        Assert.NotEqual(ironOre, ironIngot);
    }
//End of Different Item Test

//This test is used to test that two items with different ids are not the same item, even with the same name (new after the meeting).
    // The expected result is not equal: the id is part of what an item is.
    [Fact]
    public void Equal_DifferentId_AreNotEqual()
    {
        // Arrange: two items that only differ in the id
        var first = new Item(FirstId, "IronOre", ItemType.Solid, "Iron");
        var second = new Item(SecondId, "IronOre", ItemType.Solid, "Iron");

        // Assert: what must come out
        Assert.NotEqual(first, second);
    }
//End of Different Id Test

//This test is used to test an item as a Dictionary key, like the raw material totals in the Calculator.
    // The expected result is that a second object with the same values finds the same total.
    [Fact]
    public void Dictionary_SameValues_FindsSameKey()
    {
        // Arrange: a total saved with one object
        var totals = new Dictionary<Item, double>
        {
            [new Item(FirstId, "IronOre", ItemType.Solid, "Iron")] = 30
        };

        // Act: read it with another object with the same values
        var result = totals[new Item(FirstId, "IronOre", ItemType.Solid, "Iron")];

        // Assert: what must come out
        Assert.Equal(30, result);
    }
//End of Dictionary Key Test
}
