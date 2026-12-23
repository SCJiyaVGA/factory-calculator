namespace FactoryCalculator.Core.Display;

using FactoryCalculator.Core.Models;

// The colours of the page (Spec.md, Colours): one palette colour (1 to Palette.Count) for every splitter (End of belt
// too) and one for the output box. 0 means "no colour yet". The key of a splitter is the machine it feeds:
// (line item, item the machine makes, machine number), the same three as in LineColorPick, so a colour stays when
// that machine moves to another line. The page keeps one SplitterColors and calls Remember after every new plan.
// Tests: SplitterColorsTests
public class SplitterColors
{
    private Dictionary<(Item Item, Item Makes, int MachineNumber), int> bySplitter = new();
    private int output;

    // The colour of the output box (0 = no colour yet).
    public int Output => output;

    // The colour of the splitter that feeds this machine, 0 when it has none.
    public int Of(Item lineItem, Item makes, int machineNumber)
    {
        return bySplitter.GetValueOrDefault((lineItem, makes, machineNumber));
    }

    // Gives the colours of a new plan, in two rounds with one ColorCounter:
    //   Round 1: every user of every line of plan.MainLines, in order. Its key is (line.Item, user.Makes,
    //            user.MachineNumber). When bySplitter has a colour for this key, it keeps it, and the counter adds it.
    //   Then the counter adds output (0 is not counted).
    //   Round 2: the lines grouped by item (GroupBy(line => line.Item)), the groups in reverse order (the page order:
    //            the ores on top), then every line of a group and every user. A key with no colour from round 1 gets
    //            counter.LeastUsed(), and the counter adds it.
    //   Last: when output is 0, it gets counter.LeastUsedExcept(Palette.Red) (the output never gets red by itself).
    // After it, bySplitter has only the splitters of this plan.
    public void Remember(ManifoldPlan plan)
    {
        var newColors = new Dictionary<(Item Item, Item Makes, int MachineNumber), int>();
        var counter = new ColorCounter();

        foreach (var line in plan.MainLines)
        {
            foreach (var user in line.Users)
            {
                var key = (line.Item, user.Makes, user.MachineNumber);
                if (bySplitter.TryGetValue(key, out var color))
                {
                    newColors[key] = color;
                    counter.Add(color);
                }
            }
        }
        counter.Add(output);
        foreach (var group in plan.MainLines.GroupBy(line => line.Item).Reverse())
        {
            foreach (var line in group)
            {
                foreach (var user in line.Users)
                {
                    var key = (line.Item, user.Makes, user.MachineNumber);
                    if (!newColors.ContainsKey(key))
                    {
                        newColors[key] = counter.LeastUsed();
                        counter.Add(newColors[key]);
                    }
                }
            }
        }
        if (output == 0)
        {
            output = counter.LeastUsedExcept(Palette.Red);
        }
        bySplitter = newColors;
    }

    // A pick in the palette of one splitter.
    public void Set(LineColorPick pick)
    {
        bySplitter[(pick.Item, pick.Makes, pick.MachineNumber)] = pick.Color;
    }

    // A pick in the palette of the output box.
    public void SetOutput(int color)
    {
        output = color;
    }

    // A new item: no colours at all (the output too).
    public void Clear()
    {
        bySplitter.Clear();
        output = 0;
    }
}
