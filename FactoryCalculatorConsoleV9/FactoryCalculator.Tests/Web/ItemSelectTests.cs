// Tests of ItemSelect.razor (folder Components in Web).
// Gets Items and SelectedId; sends SelectedIdChanged.
// Checks .form-field, .field-label, #item, its first option and its groups.
using Bunit;
using FactoryCalculator.Core.Models;
using FactoryCalculator.Web.Components;

namespace FactoryCalculator.Tests.Web;

public class ItemSelectTests : BunitContext
{
    private readonly List<Item> items =
    [
        TestItems.CopperIngot,
        TestItems.IronOre,
        TestItems.CopperOre
    ];

//This test is used to test the label, first option and item groups.
    [Fact]
    public void Options_PlaceholderThenGroups_InInputOrder()
    {
        // Arrange: Copper appears before Iron and appears again later
        // Act: draw the item select
        var component = Render<ItemSelect>(parameters => parameters
            .Add(p => p.Items, items));

        // Assert: the label belongs to the select
        var field = component.Find("div.form-field");
        var label = field.QuerySelector("label.field-label")!;
        Assert.Equal("item", label.GetAttribute("for"));
        Assert.Equal("Item", label.TextContent.Trim());
        var select = field.QuerySelector("select#item")!;
        Assert.Same(label, select.PreviousElementSibling);

        // Assert: the first option is outside the groups
        var first = select.Children[0];
        Assert.Equal("OPTION", first.TagName);
        Assert.Equal("", first.GetAttribute("value"));
        Assert.Equal("Please select an item", first.TextContent.Trim());
        Assert.Same(select, first.ParentElement);
        Assert.Equal(3, select.Children.Length);
        Assert.Equal(4, select.QuerySelectorAll("option").Length);

        // Assert: groups and their items keep the input order
        var groups = select.QuerySelectorAll("optgroup");
        Assert.Equal(
            ["Copper", "Iron"],
            groups.Select(group => group.GetAttribute("label")));

        var copper = groups[0].QuerySelectorAll("option");
        Assert.Equal(
            [TestItems.CopperIngot.Id.ToString(), TestItems.CopperOre.Id.ToString()],
            copper.Select(option => option.GetAttribute("value")));
        Assert.Equal(
            ["Copper Ingot", "Copper Ore"],
            copper.Select(option => option.TextContent.Trim()));

        var iron = Assert.Single(groups[1].QuerySelectorAll("option"));
        Assert.Equal(TestItems.IronOre.Id.ToString(), iron.GetAttribute("value"));
        Assert.Equal("Iron Ore", iron.TextContent.Trim());
    }
//End of Item Options Test

//This test is used to test an item id, null and the empty selected id.
    [Theory]
    [InlineData("c5171763-8783-41c6-84cb-3d1e461be64c")]
    [InlineData(null)]
    [InlineData("")]
    public void SelectedId_ShowsTheGivenValue(string? selectedId)
    {
        // Arrange: the id belongs to Copper Ingot, or means no item
        // Act: draw the item select
        var component = Render<ItemSelect>(parameters => parameters
            .Add(p => p.Items, items)
            .Add(p => p.SelectedId, selectedId));

        // Assert: use the value attribute
        // A missing value attribute and an empty value both mean no item.
        Assert.Equal(selectedId ?? "",
            component.Find("#item").GetAttribute("value") ?? "");
    }
//End of Selected Id Test

//This test is used to test that an item pick sends its id once.
    [Fact]
    public void PickItem_SendsIdTextOnce()
    {
        // Arrange: no item is selected
        var picks = new List<string?>();
        var component = Render<ItemSelect>(parameters => parameters
            .Add(p => p.Items, items)
            .Add(p => p.SelectedId, (string?)null)
            .Add(p => p.SelectedIdChanged, (string? pick) => picks.Add(pick)));
        Assert.Empty(picks);

        // Act: pick Iron Ore
        component.Find("#item").Change(TestItems.IronOre.Id.ToString());

        // Assert: the callback gets the id text once
        Assert.Equal(TestItems.IronOre.Id.ToString(), Assert.Single(picks));
    }
//End of Item Pick Test

//This test is used to test picking Please select an item again.
    [Fact]
    public void PickPlaceholder_SendsEmptyTextOnce()
    {
        // Arrange: Copper Ingot is selected
        var picks = new List<string?>();
        var component = Render<ItemSelect>(parameters => parameters
            .Add(p => p.Items, items)
            .Add(p => p.SelectedId, TestItems.CopperIngot.Id.ToString())
            .Add(p => p.SelectedIdChanged, (string? pick) => picks.Add(pick)));
        Assert.Empty(picks);

        // Act: pick Please select an item
        component.Find("#item").Change("");

        // Assert: the callback gets empty text once
        Assert.Equal("", Assert.Single(picks));
    }
//End of Placeholder Pick Test
}
