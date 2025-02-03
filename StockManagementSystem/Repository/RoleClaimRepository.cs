using CommonUtility;
using Microsoft.Data.SqlClient;
using StockManagementSystem.DBConnect;
using StockManagementSystem.Models;
using System.Data;
using System.Security.Claims;
using Claim = StockManagementSystem.Models.Claim;

namespace StockManagementSystem.Repository
{
    public class RoleClaimRepository : IRoleClaimRepository
    {
        private readonly ISQLConnect _sqlConnect;
        public RoleClaimRepository(ISQLConnect sqlConnect)
        {
            _sqlConnect = sqlConnect;
        }

        public List<Claim> GetAllClaims()
        {
            DataTable result = _sqlConnect.ExecuteStoredProcedure("GetAllClaims", null);
            List<Claim> claims = new List<Claim>();
            foreach (DataRow row in result.Rows)
            {
                var claim = new Claim
                {
                    Id = Utility.NullToInt(row["Id"]),
                    Name = Utility.NullToString(row["Name"]),
                    Description = Utility.NullToString(row["Description"]),
                    IsActive = Utility.NullToBool(row["IsActive"]),
                    LastUpdated = Utility.NullToDateTime(row["LastUpdated"])
                };
                claims.Add(claim);
            }
            return claims;
        }
        public void SetClaimStatus(int ClaimId)
        {
            SqlParameter[] parameters = [
                         new SqlParameter("@ClaimId", SqlDbType.VarChar) { Value = Utility.NullToInt(ClaimId) }
                     ];
           _sqlConnect.ExecuteStoredProcedureNonQuery("SetClaimStatus", parameters);
        }
        public int AddClaim(Claim claim)
        {
            SqlParameter[] parameters =
            [
                new SqlParameter("@Name", SqlDbType.VarChar) { Value = claim.Name ?? (object)DBNull.Value },
                new SqlParameter("@Description", SqlDbType.VarChar) { Value = claim.Description ?? (object)DBNull.Value }
            ];
            return _sqlConnect.ExecuteStoredProcedureNonQuery("AddClaim", parameters);
        }
        public Claim GetClaimById(int claimId)
        {
            try
            {
                // Define the stored procedure name
                string procedureName = "GetClaimById";

                // Create a parameter for the stored procedure
                SqlParameter[] parameters = new SqlParameter[]
                {
            new SqlParameter("@ClaimId", SqlDbType.Int) { Value = claimId }
                };

                // Execute the stored procedure
                DataTable result = _sqlConnect.ExecuteStoredProcedure(procedureName, parameters);

                // Assuming there is only one result, as we're fetching a single claim
                if (result.Rows.Count == 1)
                {
                    DataRow row = result.Rows[0];
                    var claim = new Claim
                    {
                        Id = Convert.ToInt32(row["Id"]),
                        Name = row["Name"].ToString(),
                        Description = row["Description"].ToString(),
                        IsActive = Convert.ToBoolean(row["IsActive"]) // Add IsActive if needed
                    };
                    return claim;  // Return the single claim
                }
                else
                {
                    return null;  // Return null if no claim is found with the given ID
                }
            }
            catch (Exception ex)
            {
                // Log or handle the error
                throw new Exception("Error retrieving claim by ID", ex);
            }
        }


    }
}