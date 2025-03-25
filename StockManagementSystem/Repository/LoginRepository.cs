using CommonUtility;
using Microsoft.Data.SqlClient;
using StockManagementSystem.DBConnect;
using StockManagementSystem.Models;
using System.Data;

namespace StockManagementSystem.Repository
{
    public class LoginRepository:ILoginRepository
    {
        private readonly ISQLConnect _sqlConnect;
        public LoginRepository(ISQLConnect sqlConnect)
        {
            _sqlConnect = sqlConnect;
        }
        public int LoginUser(UserLogin user)
        {
            SqlParameter[] parameters =
            [
     
            new SqlParameter("@Email", SqlDbType.VarChar) { Value = user.Email ?? (object)DBNull.Value },
            new SqlParameter("@Password", SqlDbType.VarChar) { Value = user.Password ?? (object)DBNull.Value },

            ];
            DataTable result = _sqlConnect.ExecuteStoredProcedure("LoginUser", parameters);

            if (result != null && result.Rows.Count > 0)
            {
                // Extract the RoleId from the DataTable
                DataRow row = result.Rows[0];
                int UserId = Utility.NullToInt(row["UserId"]); //
                return UserId;
            }
            else
            {

                return 0; // Or another appropriate error code
            }
        }
    }
}
