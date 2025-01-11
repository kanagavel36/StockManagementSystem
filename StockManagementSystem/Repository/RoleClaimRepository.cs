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
            try
            {
                // Execute the stored procedure to get all users
                string procedureName = "GetAllClaims";  // Stored procedure name
                DataTable result = _sqlConnect.ExecuteStoredProcedure(procedureName, null);  // No parameters for this stored procedure

                // Convert the DataTable to a List of User objects
                List<Claim> claims = new List<Claim>();

                foreach (DataRow row in result.Rows)
                {
                    var claim = new Claim
                    {
                        Id = Convert.ToInt32(row["Id"]),  // Assuming Id is the User's primary key
                        Name = row["Name"].ToString(),
                        Description = row["Description"].ToString()
                    };
                    claims.Add(claim);
                }

                return claims;  // Return the list of users
            }
            catch (Exception ex)
            {
                // Handle any exceptions that occur
                throw new Exception("Error retrieving claims", ex);
            }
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
        public void AddClaim(Claim model)
        {
            try
            {
                string procedureName = "AddClaim";
                SqlParameter[] parameters = new SqlParameter[]
               {
                    new SqlParameter("@Name", SqlDbType.NVarChar){Value = model.Name},
                    new SqlParameter("@Description", SqlDbType.NVarChar){Value = model.Description}
                };
                _sqlConnect.ExecuteStoredProcedure(procedureName, parameters);
            }
            catch (Exception ex)
            {
                throw new Exception("Error adding claim", ex);
            }
        }

        public void UpdateClaim(Claim model)
        {
            try
            {
                string procedureName = "UpdateClaim";
                SqlParameter[] parameters = new SqlParameter[]
                 {
                  new SqlParameter("@Id", SqlDbType.Int) { Value = model.Id },
                  new SqlParameter("@Name", SqlDbType.NVarChar){Value = model.Name},
                   new SqlParameter("@Description", SqlDbType.NVarChar){Value = model.Description}
                 };
                _sqlConnect.ExecuteStoredProcedure(procedureName, parameters);
            }
            catch (Exception ex)
            {
                throw new Exception("Error updating claim", ex);
            }
        }
    }
}