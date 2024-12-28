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

        // Method to generate a random integer within a given range
        public static int GetRandomInt(int minValue, int maxValue)
        {
            Random random = new Random();
            return random.Next(minValue, maxValue);
        }

        // Method to format a DateTime to a specific string format
        public static string FormatDateTime(DateTime dateTime, string format = "yyyy-MM-dd HH:mm:ss")
        {
            return dateTime.ToString(format);
        }

        // Method to parse a string into DateTime safely
        public static DateTime? ParseDateTime(string value)
        {
            if (DateTime.TryParse(value, out DateTime result))
            {
                return result;
            }
            return null;
        }

        // Method to calculate the factorial of a number
        public static long Factorial(int number)
        {
            if (number < 0)
                throw new ArgumentException("Number must be non-negative.");
            return (number == 0) ? 1 : number * Factorial(number - 1);
        }

        // Method to check if a number is prime
        public static bool IsPrime(int number)
        {
            if (number <= 1) return false;
            for (int i = 2; i <= Math.Sqrt(number); i++)
            {
                if (number % i == 0) return false;
            }
            return true;
        }

        // Method to get the first non-null or empty string from a list of strings
        public static string GetFirstNonNullOrEmpty(IEnumerable<string> values)
        {
            return values.FirstOrDefault(v => !string.IsNullOrEmpty(v));
        }

        // Method to write text to a file
        public static void WriteToFile(string path, string content)
        {
            File.WriteAllText(path, content);
        }

        // Method to read text from a file
        public static string ReadFromFile(string path)
        {
            return File.Exists(path) ? File.ReadAllText(path) : null;
        }

        // Method to append text to a file
        public static void AppendToFile(string path, string content)
        {
            File.AppendAllText(path, content);
        }

        // Method to delete a file
        public static bool DeleteFile(string path)
        {
            if (File.Exists(path))
            {
                File.Delete(path);
                return true;
            }
            return false;
        }

        // Method to check if a file exists
        public static bool FileExists(string path)
        {
            return File.Exists(path);
        }

        // Method to get the current date and time in a formatted string
        public static string GetCurrentDateTimeString(string format = "yyyy-MM-dd HH:mm:ss")
        {
            return DateTime.Now.ToString(format);
        }

        // Method to safely convert a string to a number (int)
        public static int? ParseInt(string value)
        {
            if (int.TryParse(value, out int result))
            {
                return result;
            }
            return null;
        }

        // Method to safely convert a string to a double
        public static double? ParseDouble(string value)
        {
            if (double.TryParse(value, out double result))
            {
                return result;
            }
            return null;
        }

        // Method to count words in a string
        public static int CountWords(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return 0;
            return value.Split(new[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries).Length;
        }

        // Method to capitalize the first letter of each word in a sentence
        public static string CapitalizeWords(string value)
        {
            return string.Join(" ", value.Split(' ').Select(word => char.ToUpper(word[0]) + word.Substring(1).ToLower()));
        }

        // Method to reverse a string
        public static string ReverseString(string value)
        {
            return new string(value.Reverse().ToArray());
        }

        // Method to remove all whitespaces from a string
        public static string RemoveWhitespaces(string value)
        {
            return string.Concat(value.Where(c => !char.IsWhiteSpace(c)));
        }

        // Method to check if a string is a valid email address
        public static bool IsValidEmail(string value)
        {
            try
            {
                var email = new System.Net.Mail.MailAddress(value);
                return email.Address == value;
            }
            catch
            {
                return false;
            }
        }

        // Method to get the file extension from a file path
        public static string GetFileExtension(string filePath)
        {
            return Path.GetExtension(filePath);
        }
    }
}
