// Tests of NodeQualitySelect.razor (folder Components in Web).
// Gets nullable Shown; sends OnPicked with a NodeQuality.
// Checks .form-field, .field-label, #node-quality and its options.
using Bunit;
using FactoryCalculator.Core.Enums;
using FactoryCalculator.Web.Components;

namespace FactoryCalculator.Tests.Web;

public class NodeQualitySelectTests : BunitContext
{
//This test is used to test each shown quality and the label.
    [Theory]
    [InlineData(NodeQuality.Impure)]
    [InlineData(NodeQuality.Normal)]
    [InlineData(NodeQuality.Pure)]
    public void ShownQuality_ThreeOptionsWithoutMixed(NodeQuality quality)
    {
        // Arrange: one quality is shown
        // Act: draw the node quality select
        var component = Render<NodeQualitySelect>(parameters => parameters
            .Add(p => p.Shown, (NodeQuality?)quality));

        // Assert: the label belongs to this select
        var field = component.Find("div.form-field");
        var label = field.QuerySelector("label.field-label")!;
        Assert.Equal("node-quality", label.GetAttribute("for"));
        Assert.Equal("Node quality", label.TextContent.Trim());
        var select = field.QuerySelector("select#node-quality")!;
        Assert.Same(label, select.PreviousElementSibling);

        // Assert: the three options keep their values, text and order
        Assert.Equal(quality.ToString(), select.GetAttribute("value"));
        var options = select.QuerySelectorAll("option");
        Assert.Equal(3, options.Length);
        Assert.Equal(
            ["Impure", "Normal", "Pure"],
            options.Select(option => option.GetAttribute("value")));
        Assert.Equal(
            ["Impure", "Normal", "Pure"],
            options.Select(option => option.TextContent.Trim()));
        Assert.All(options, option => Assert.False(option.HasAttribute("disabled")));
        Assert.Empty(component.FindAll("#node-quality option[value='Mixed']"));
    }
//End of Shown Quality Test

//This test is used to test that null shows a disabled Mixed option last.
    [Fact]
    public void ShownNull_FourOptionsWithDisabledMixedLast()
    {
        // Arrange: the nodes have different qualities
        // Act: draw the node quality select
        var component = Render<NodeQualitySelect>(parameters => parameters
            .Add(p => p.Shown, (NodeQuality?)null));

        // Assert: Mixed is the shown value and the last option is disabled
        Assert.Equal("Mixed", component.Find("#node-quality").GetAttribute("value"));
        var options = component.FindAll("#node-quality option");
        Assert.Equal(4, options.Count);
        Assert.Equal(
            ["Impure", "Normal", "Pure", "Mixed"],
            options.Select(option => option.GetAttribute("value")));
        Assert.Equal(
            ["Impure", "Normal", "Pure", "Mixed"],
            options.Select(option => option.TextContent.Trim()));
        Assert.True(options[3].HasAttribute("disabled"));
        Assert.All(options.Take(3),
            option => Assert.False(option.HasAttribute("disabled")));
    }
//End of Mixed Quality Test

//This test is used to test that each pick sends the right enum once.
    [Theory]
    [InlineData(NodeQuality.Impure)]
    [InlineData(NodeQuality.Normal)]
    [InlineData(NodeQuality.Pure)]
    public void PickQuality_SendsEnumOnce(NodeQuality quality)
    {
        // Arrange: start with different qualities and keep every callback
        var picks = new List<NodeQuality>();
        var component = Render<NodeQualitySelect>(parameters => parameters
            .Add(p => p.Shown, (NodeQuality?)null)
            .Add(p => p.OnPicked, (NodeQuality pick) => picks.Add(pick)));
        Assert.Empty(picks);

        // Act: pick this quality as select text
        component.Find("#node-quality").Change(quality.ToString());

        // Assert: the callback gets the enum once
        Assert.Equal(quality, Assert.Single(picks));
    }
//End of Quality Pick Test

//This test is used to test that a new shown quality removes Mixed.
    [Fact]
    public void NewShownQuality_RemovesMixedOnNextRender()
    {
        // Arrange: Mixed is shown first
        var picks = new List<NodeQuality>();
        var component = Render<NodeQualitySelect>(parameters => parameters
            .Add(p => p.Shown, (NodeQuality?)null)
            .Add(p => p.OnPicked, (NodeQuality pick) => picks.Add(pick)));
        Assert.Single(component.FindAll("#node-quality option[value='Mixed']"));

        // Act: the parent supplies one quality on the next render
        component.Render(parameters => parameters
            .Add(p => p.Shown, (NodeQuality?)NodeQuality.Normal));

        // Assert: the shown value changes and Mixed is gone
        Assert.Equal("Normal", component.Find("#node-quality").GetAttribute("value"));
        Assert.Equal(3, component.FindAll("#node-quality option").Count);
        Assert.Empty(component.FindAll("#node-quality option[value='Mixed']"));
        Assert.Empty(picks);
    }
//End of New Shown Quality Test
}
