using System.Runtime.Serialization;

namespace StockManagementSystem.StockException
{
    public class StockManagementException : Exception
    {
        public StockManagementException()
        {
        }

        public StockManagementException(string? message) : base(message)
        {
        }

        public StockManagementException(string? message, Exception? innerException) : base(message, innerException)
        {
        }

        protected StockManagementException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
    }
}
