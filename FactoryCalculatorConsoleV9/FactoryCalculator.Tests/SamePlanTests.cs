// The same-plan test: it writes the whole plan of some items as text and compares it with a saved file (SamePlans/<name>.txt).
// The saved files were made from the code BEFORE the refactoring, so this test fails when a refactoring changes a plan,
// a text or an order. When it fails, compare the .txt file with the .actual.txt file next to the test program.
// Drafted by Sol (GPT-6.1), checked by Claude.
using System.Globalization;
using System.Text;
using FactoryCalculator.Core.Calculation;
using FactoryCalculator.Core.Display;
using FactoryCalculator.Core.Enums;
using FactoryCalculator.Core.Models;

namespace FactoryCalculator.Tests;

public class SamePlanTests
{
    public static TheoryData<
        string, Item, double, LineLevels,
        Dictionary<(Item Item, int Number), List<NodeQuality>>,
        NodeQuality> Cases => new()
    {
        // Rotor and Screw share Iron Rod; Mk.1 slows the Rotor Assembler.
        {
            "RotorSharedSlow", TestItems.Rotor, 5,
            new LineLevels(BeltLevel.Mk1, PipeLevel.Mk1),
            [], NodeQuality.Normal
        },
        // Plastic has a fluid by-product and needs a Crude Oil pipe.
        {
            "PlasticByProduct", TestItems.Plastic, 25,
            new LineLevels(BeltLevel.Mk1, PipeLevel.Mk1),
            [], NodeQuality.Normal
        },
        // Nitric Acid uses fluids, Mk.2 pipes and Resource Well Extractors.
        {
            "NitricAcidPipes", TestItems.NitricAcid, 35,
            new LineLevels(BeltLevel.Mk2, PipeLevel.Mk2),
            [], NodeQuality.Normal
        },
        // Iron Ingot and Iron Ore each need more than one main line.
        {
            "IronPlateSeveralLines", TestItems.IronPlate, 60,
            new LineLevels(BeltLevel.Mk1, PipeLevel.Mk1),
            [], NodeQuality.Normal
        },
        // Screw output exceeds the belt speed and partly uses its last maker.
        {
            "ScrewOutputWarning", TestItems.Screw, 100,
            new LineLevels(BeltLevel.Mk1, PipeLevel.Mk1),
            [], NodeQuality.Normal
        },
        // One ore line has different picks, then an unpicked Pure last maker.
        {
            "MixedNodePicks", TestItems.IronPlate, 70,
            new LineLevels(BeltLevel.Mk3, PipeLevel.Mk1),
            new Dictionary<(Item Item, int Number), List<NodeQuality>>
            {
                [(TestItems.IronOre, 1)] =
                    [NodeQuality.Impure, NodeQuality.Normal]
            },
            NodeQuality.Pure
        },
        // Aluminum Ingot has two different by-products in its recipe tree.
        {
            "AluminumByProducts", TestItems.AluminumIngot, 10,
            new LineLevels(BeltLevel.Mk3, PipeLevel.Mk1),
            [], NodeQuality.Normal
        },
        // Computer has a bigger tree, shared materials and repeated by-products.
        {
            "ComputerTree", TestItems.Computer, 2.5,
            new LineLevels(BeltLevel.Mk3, PipeLevel.Mk2),
            [], NodeQuality.Normal
        }
    };

    [Theory]
    [MemberData(nameof(Cases), DisableDiscoveryEnumeration = true)]
    public void PlanAndTextsMatchSavedFile(
        string caseName,
        Item item,
        double wanted,
        LineLevels levels,
        Dictionary<(Item Item, int Number), List<NodeQuality>> picks,
        NodeQuality newQuality)
    {
        var manifold = new Manifold(TestRecipes.Load());
        var plan = manifold.Plan(item, wanted, levels, picks, newQuality);
        var actual = ToText(plan, levels).Replace("\r\n", "\n");

        var folder = Path.Combine(AppContext.BaseDirectory, "SamePlans");
        var expectedPath = Path.Combine(folder, caseName + ".txt");
        var actualPath = Path.Combine(folder, caseName + ".actual.txt");

        if (File.Exists(expectedPath))
        {
            var expected = File.ReadAllText(expectedPath).Replace("\r\n", "\n");
            if (expected == actual)
            {
                return;
            }
        }

        // The test never changes the expected file. If a change is wanted, copy the new text by hand.
        Directory.CreateDirectory(folder);
        File.WriteAllText(actualPath, actual);

        Assert.Fail(
            $"Expected file is missing or different: {expectedPath}\n" +
            $"New text: {actualPath}");
    }

    private static string ToText(ManifoldPlan plan, LineLevels levels)
    {
        var text = new StringBuilder();

        string Number(double value) =>
            value.ToString("0.######", CultureInfo.InvariantCulture);

        string Amount(Item item, double value) =>
            $"{DisplayName.For(item)} | {RateText.For(item, value)}" +
            $" | raw={Number(value)}";

        void WriteLine(MainLine line)
        {
            text.AppendLine($"Line: {BeltText.LineName(line)}");
            text.AppendLine(
                $"  Load: {BeltText.Load(line.Item, line.PerMinute, levels)}" +
                $" | raw={Number(line.PerMinute)}");

            text.AppendLine("  Makers:");
            foreach (var maker in line.Makers)
            {
                var tile = maker.Tile;
                text.AppendLine(
                    $"    Merger: {BeltText.Merger(line, maker) ?? "<none>"}" +
                    $" | machine={DisplayName.For(maker.Machine)}" +
                    $" | quality={maker.Quality?.ToString() ?? "<none>"}" +
                    $" | number={Number(tile.Number)}" +
                    $" | use={Number(tile.Use)}");

                text.AppendLine("      Inputs:");
                foreach (var input in tile.Inputs)
                {
                    text.AppendLine(
                        $"        {Amount(input.Item, input.PerMinute)}");
                }

                text.AppendLine(
                    $"      Output: {Amount(line.Item, tile.OutputPerMinute)}");
            }

            text.AppendLine("  Users:");
            foreach (var user in line.Users)
            {
                text.AppendLine(
                    $"    {BeltText.Splitter(line, user)}" +
                    $" | makes={DisplayName.For(user.Makes)}" +
                    $" | machine number={Number(user.MachineNumber)}" +
                    $" | amount={Amount(line.Item, user.PerMinute)}");
            }

            text.AppendLine("  Line by-products:");
            foreach (var byProduct in line.ByProducts)
            {
                text.AppendLine(
                    $"    {Amount(byProduct.Item, byProduct.PerMinute)}");
            }
        }

        text.AppendLine($"Wanted: {Amount(plan.Item, plan.Wanted)}");
        text.AppendLine($"Belt: {BeltText.Option(levels.Belt)}");
        text.AppendLine($"Pipe: {BeltText.Option(levels.Pipe)}");
        text.AppendLine(
            $"Output warning: {BeltText.OutputWarning(plan.Output, levels) ?? "<none>"}");

        text.AppendLine("Output:");
        WriteLine(plan.Output);

        // Keep every collection in its real order.
        text.AppendLine("Main lines:");
        foreach (var line in plan.MainLines)
        {
            WriteLine(line);
        }

        text.AppendLine("Totals - machines by type:");
        foreach (var pair in MachineTotals.ByType(plan.Totals))
        {
            text.AppendLine(
                $"  {DisplayName.For(pair.Key)} | count={Number(pair.Value)}");
        }

        text.AppendLine("Totals - raw materials:");
        foreach (var material in plan.Totals.RawMaterials)
        {
            text.AppendLine(
                $"  {Amount(material.Item, material.PerMinute)}");
        }

        text.AppendLine("Totals - by-products:");
        foreach (var byProduct in plan.Totals.ByProducts)
        {
            text.AppendLine(
                $"  {Amount(byProduct.Item, byProduct.PerMinute)}");
        }

        return text.ToString();
    }
}
