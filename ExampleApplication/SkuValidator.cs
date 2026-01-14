using System.Text.RegularExpressions;

namespace ExampleApplication
{
    public static class SkuValidator
    {
        // Rule: "AAA-1234" (3 uppercase letters, hyphen, 4 digits)
        private static readonly Regex Pattern = new(@"^[A-Z]{3}-\d{4}$", RegexOptions.Compiled);

        public static bool IsValid(string sku)
        {
            sku = sku.Trim();

            return Pattern.IsMatch(sku);
        }
    }
}