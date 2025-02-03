namespace CommonUtility
{
    public class Utility
    {
        // Method to check if a string is null or empty
        public static bool IsNullOrEmpty(string value)
        {
            return string.IsNullOrEmpty(value);
        }

        // Method to check if a string is null, empty or contains only whitespace
        public static bool IsNullOrWhiteSpace(string value)
        {
            return string.IsNullOrWhiteSpace(value);
        }

        // Method to convert string to int, returns defaultValue if null or empty
        public static int NullToInt(string value)
        {
            return int.TryParse(value, out var result) ? result : 0;
        }

        // Method to convert string to bool, returns defaultValue if null or empty
        public static bool NullToBool(string value)
        {
            return bool.TryParse(value, out var result) ? result : false;
        }

        // Method to convert string to string (handles null), returns defaultValue if null
        public static string NullToString(string value)
        {
            return value ?? string.Empty;
        }
    }

}
