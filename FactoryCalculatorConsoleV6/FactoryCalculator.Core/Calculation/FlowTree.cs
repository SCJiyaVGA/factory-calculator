namespace FactoryCalculator.Core.Calculation;

using FactoryCalculator.Core.Models;

// STUB: written by Claude so the tests compile. Jiya: replace the throw with your code.
// Tests: FlowTreeTests
public static class FlowTree
{
    // Turns the flat list from Calculator.Calculate into a tree.
    // The root is the item the user asked for. Each node has one child per recipe input, in recipe order.
    public static FlowNode Build(CalculationResult result)
    {
        var queue = new Queue<Step>(result.Steps);
        return BuildNode(queue);
    }

    private static FlowNode BuildNode(Queue<Step> queue)
    {
        var step = queue.Dequeue();
        var inputs = new List<FlowNode>();
        for (int i = 0; i < step.Inputs.Count; i++)
        {
            inputs.Add(BuildNode(queue));
        }
        return new FlowNode(step, inputs);
    }
}
