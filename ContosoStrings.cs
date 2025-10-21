// This is a mock implementation of Contoso.Strings v1.0.0
// In a real scenario, this would be an actual NuGet package

namespace Contoso.Strings
{
    public static class StringExtensions
    {
        /// <summary>
        /// Converts string to title case (v1.0.0 implementation)
        /// NOTE: In v2.0.0, this will move to Contoso.Text namespace 
        /// and change to ToTitleCase(string input, CultureInfo culture)
        /// </summary>
        public static string ToTitle(string input)
        {
            if (string.IsNullOrEmpty(input))
                return input;
                
            return char.ToUpper(input[0]) + input.Substring(1).ToLower();
        }
    }
}