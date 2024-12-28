using StockManagementSystem.DBConnect;

namespace StockManagementSystem.Repository
{
    public class StockRepository: IStockRepository
    {
        private readonly ISQLConnect _sqlConnect;
        public StockRepository(ISQLConnect sqlConnect)
        {
            _sqlConnect = sqlConnect;
        }
    }
}
