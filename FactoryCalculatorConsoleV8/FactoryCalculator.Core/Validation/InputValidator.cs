namespace FactoryCalculator.Core.Validation;


public static class InputValidator
{
    //This method is used to test that a number from the user input can be parsed into an integer. 
    // The expected result is the integer value of the input, or null if the input is invalid.
    public static int? ParseAmount(string? input)
    {
        if (int.TryParse(input, out int amount) && amount > 0)
        {
            return amount;
        }
        return null;
    }
}