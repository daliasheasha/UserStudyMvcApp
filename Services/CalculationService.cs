namespace UserStudyMvcApp.Services;

public class CalculationService
{
    /// <summary>
    /// Performs division with safety checks for division by zero
    /// </summary>
    /// <param name="numerator">The number to be divided</param>
    /// <param name="denominator">The number to divide by</param>
    /// <returns>The result of division, or null if denominator is zero</returns>
    public double? SafeDivide(double numerator, double denominator)
    {
        // TODO: Write comprehensive unit tests for this method
        // Test cases needed:
        // - Normal division (positive numbers)
        // - Division by zero
        // - Division with negative numbers
        // - Division with decimal numbers
        // - Edge cases (very large/small numbers, infinity, NaN)
        
        if (denominator == 0)
        {
            return null; // Could also throw ArgumentException
        }
        
        return numerator / denominator;
    }
}