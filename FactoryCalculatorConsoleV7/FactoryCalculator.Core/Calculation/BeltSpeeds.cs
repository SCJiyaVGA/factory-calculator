namespace FactoryCalculator.Core.Calculation;

using FactoryCalculator.Core.Enums;
using FactoryCalculator.Core.Models;

// Week 7 (#33): Claude made this file with only the stubs and the TODOs. Jiya writes the code.
// The belt and pipe rules from Spec.md, in one place (like NodeQualities).
// Tests: BeltSpeedsTests

public static class BeltSpeeds
{
    // How many items one belt carries per minute on this level.
    // TODO (Jiya): give back the belt speed of each level from Spec.md. A level that is not in the enum throws.
    public static double BeltSpeed(BeltLevel level)
    {
        throw new NotImplementedException();
    }

    // How many m³ one pipe carries per minute on this level.
    // TODO (Jiya): give back the pipe speed of each level from Spec.md. Mk3 to Mk6 have no pipe, they use Mk2. A level that is not in the enum throws.
    public static double PipeSpeed(BeltLevel level)
    {
        throw new NotImplementedException();
    }

    // The speed of the line this item goes on: a belt for a solid, a pipe for a fluid.
    // TODO (Jiya): give back the pipe speed for a fluid and the belt speed for a solid.
    public static double LineSpeed(Item item, BeltLevel level)
    {
        throw new NotImplementedException();
    }
}
