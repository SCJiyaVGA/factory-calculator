namespace FactoryCalculator.Core.Calculation;

public sealed class PlanTooLargeException : InvalidOperationException
{
    public PlanTooLargeException()
        : base($"This plan is too large to display. Please lower the amount. The limit is {Manifold.MaximumMachines:N0} machines or {Manifold.MaximumLines:N0} main lines.")
    {
    }
}
