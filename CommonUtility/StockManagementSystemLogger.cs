using Microsoft.Extensions.Configuration;
using Serilog;

namespace CommonUtility
{
    public class StockManagementSystemLogger
    {
        private const string Path = "C:\\Users\\HP\\source\\repos\\StockManagementSystem\\StockManagementSystem\\appsettings.json";
        public void BuildConfigure()
        {
            var configuration = new ConfigurationBuilder()
                                .AddJsonFile(Path).Build();     
            Log.Logger = new LoggerConfiguration().
                         ReadFrom.Configuration(configuration)
                         .CreateLogger();
        }
    }
}
