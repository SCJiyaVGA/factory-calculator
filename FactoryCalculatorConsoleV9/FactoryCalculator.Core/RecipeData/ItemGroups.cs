namespace FactoryCalculator.Core.RecipeData;

using FactoryCalculator.Core.Models;

// The groups are in recipes.json (every item has its own Group). This class sorts the items into groups.
// Tests: ItemGroupsTests
public static class ItemGroups
{
    // Give one group per Group name, with its items. Keep the order of the list (the file order):
    // the groups in the order they first show up, and the items inside a group in the list order.
    // No empty "" group any more (the page shows "Please select an item" itself). Tests: ItemGroupsTests
    public static Dictionary<string, List<Item>> From(List<Item> items)
    {
        var grouping = new Dictionary<string, List<Item>>();
        foreach (var item in items)
        {
            if (grouping.ContainsKey(item.Group))
            {
                grouping[item.Group].Add(item);
            }
            else
            {
                grouping[item.Group] = [item];
            }
        }
        return grouping;
    }
}
