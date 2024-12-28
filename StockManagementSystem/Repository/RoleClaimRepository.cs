using StockManagementSystem.DBConnect;

namespace StockManagementSystem.Repository
{
    public class RoleClaimRepository: IRoleClaimRepository
    {
        private readonly ISQLConnect _sqlConnect;
        public RoleClaimRepository(ISQLConnect sqlConnect)
        {
            _sqlConnect = sqlConnect;
        }
    }
}
