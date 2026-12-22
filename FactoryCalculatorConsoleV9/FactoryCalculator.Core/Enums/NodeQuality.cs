namespace FactoryCalculator.Core.Enums;

// The quality of a resource node.
// Spec.md: a Miner, an Oil Extractor and a Resource Well Extractor make more on a better node.
// Impure is first, so default(NodeQuality) is Impure (the default in Spec.md, the rate in recipes.json).
public enum NodeQuality
{
    Impure,
    Normal,
    Pure
}
