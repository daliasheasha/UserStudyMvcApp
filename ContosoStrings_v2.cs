// This represents Contoso.Strings v2.0.0 (the "upgraded" version)
// This file shows what the package would look like after upgrade
// Users will need to replace ContosoStrings.cs with this content to simulate the upgrade

using System.Globalization;

namespace Contoso.Text  // Changed namespace from Contoso.Strings
{
    public static class TextExtensions  // Changed class name from StringExtensions
    {
        /// <summary>
        /// Converts string to title case with culture support (v2.0.0)
        /// Breaking changes from v1.0.0:
        /// - Namespace changed from Contoso.Strings to Contoso.Text
        /// - Method signature now requires CultureInfo parameter
        /// - Class renamed from StringExtensions to TextExtensions
        /// </summary>
        public static string ToTitleCase(string input, CultureInfo culture)  // Changed method name and signature
        {
            if (string.IsNullOrEmpty(input))
                return input;
                
            return culture.TextInfo.ToTitleCase(input.ToLower());
        }
    }
}