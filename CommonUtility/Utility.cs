namespace CommonUtility
{
    public class Utility
    {
        // Method to check if an object is null or its string representation is empty
        public static bool IsNullOrEmpty(object value)
        {
            if (value == null) return true;
            return string.IsNullOrEmpty(value.ToString());
        }

        // Method to check if an object is null or its string representation is null, empty, or contains only whitespace
        public static bool IsNullOrWhiteSpace(object value)
        {
            if (value == null) return true;
            return string.IsNullOrWhiteSpace(value.ToString());
        }

        // Method to convert object to int, returns 0 if null or can't convert
        public static int NullToInt(object value)
        {
            if (value == null) return 0;

            string stringValue = value.ToString();
            return int.TryParse(stringValue, out var result) ? result : 0;
        }

        // Method to convert object to bool, returns false if null or can't convert
        public static bool NullToBool(object value)
        {
            if (value == null) return false;

            string stringValue = value.ToString();
            return bool.TryParse(stringValue, out var result) ? result : false;
        }

        // Method to convert object to string, returns empty string if null
        public static string NullToString(object value)
        {
            if (value == null) return string.Empty;
            return value.ToString();
        }
        public static DateTime NullToDateTime(object value)
        {
            if (value == null) return DateTime.MinValue;

            string stringValue = value.ToString();
            return DateTime.TryParse(stringValue, out var result) ? result : DateTime.MinValue;
        }
        public static decimal NullToDecimal(object value)
        {
            if (value == null) return 0;

            string stringValue = value.ToString();
            return decimal.TryParse(stringValue, out var result) ? result : 0;
        }
    }
}
