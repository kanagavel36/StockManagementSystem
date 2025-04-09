using CommonUtility;
using Microsoft.Data.SqlClient;
using StockManagementSystem.DBConnect;
using StockManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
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
                    LastUpdated = Utility.NullToDateTime(row["LastUpdated"]),
                    LastUpdatedBy = Utility.NullToString(row["LastUpdatedBy"])
                };
                claims.Add(claim);
            }
            return claims;
        }

        public void SetClaimStatus(int ClaimId,string LastUpdatedBy)
        {
            SqlParameter[] parameters = [
                         new SqlParameter("@ClaimId", SqlDbType.Int) { Value = Utility.NullToInt(ClaimId) },
                         new SqlParameter("@LastUpdatedBy", SqlDbType.VarChar) { Value = LastUpdatedBy ?? (object)DBNull.Value }
                     ];
            _sqlConnect.ExecuteStoredProcedureNonQuery("SetClaimStatus", parameters);
        }

        public int AddClaim(Claim claim)
        {
            SqlParameter[] parameters =
            [
                new SqlParameter("@Name", SqlDbType.VarChar) { Value = claim.Name ?? (object)DBNull.Value },
                new SqlParameter("@Description", SqlDbType.VarChar) { Value = claim.Description ?? (object)DBNull.Value },
                new SqlParameter("@LastUpdatedBy", SqlDbType.VarChar) { Value = claim.LastUpdatedBy ?? (object)DBNull.Value }
            ];
            return _sqlConnect.ExecuteStoredProcedureNonQuery("AddClaim", parameters);
        }

        public int EditClaim(Claim claim)
        {
            SqlParameter[] parameters =
            [
                new SqlParameter("@Id", SqlDbType.Int) { Value = claim.Id },
                new SqlParameter("@Name", SqlDbType.VarChar) { Value = claim.Name ?? (object)DBNull.Value },
                new SqlParameter("@Description", SqlDbType.VarChar) { Value = claim.Description ?? (object)DBNull.Value },
                new SqlParameter("@IsActive", SqlDbType.Bit) { Value = claim.IsActive },
                new SqlParameter("@LastUpdatedBy", SqlDbType.VarChar) { Value = claim.LastUpdatedBy ?? (object)DBNull.Value }
            ];

            try
            {
                DataTable result = _sqlConnect.ExecuteStoredProcedure("EditClaim", parameters);

                if (result != null && result.Rows.Count > 0)
                {
                    DataRow row = result.Rows[0];
                    return Utility.NullToInt(row["Result"]);
                }
                else
                {
                    return 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in UpdateClaim: {ex.Message}");
                return -99;
            }
        }


        public Claim GetClaimById(int claimId)
        {
            try
            {
                string procedureName = "GetClaimById";

                SqlParameter[] parameters = new SqlParameter[]
                {
            new SqlParameter("@ClaimId", SqlDbType.Int) { Value = claimId }
                };

                DataTable result = _sqlConnect.ExecuteStoredProcedure(procedureName, parameters);

                if (result.Rows.Count == 1)
                {
                    DataRow row = result.Rows[0];
                    var claim = new Claim
                    {
                        Id = Convert.ToInt32(row["Id"]),
                        Name = row["Name"].ToString(),
                        Description = row["Description"].ToString(),
                        IsActive = Convert.ToBoolean(row["IsActive"])
                    };
                    return claim;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving claim by ID", ex);
            }
        }

        public List<Role> GetAllRoles()
        {
            DataTable result = _sqlConnect.ExecuteStoredProcedure("GetAllRoles", null);
            List<Role> roles = new List<Role>();
            foreach (DataRow row in result.Rows)
            {
                var role = new Role
                {
                    Id = Utility.NullToInt(row["Id"]),
                    Name = Utility.NullToString(row["Name"]),
                    Description = Utility.NullToString(row["Description"]),
                    IsActive = Utility.NullToBool(row["IsActive"]),
                    LastUpdated = Utility.NullToDateTime(row["LastUpdated"])
                };
                roles.Add(role);
            }
            return roles;
        }

        public int AddRole(Role role, string claimIds)
        {
            SqlParameter[] parameters =
            [
                new SqlParameter("@Name", SqlDbType.VarChar) { Value = role.Name ?? (object)DBNull.Value },
        new SqlParameter("@Description", SqlDbType.VarChar) { Value = role.Description ?? (object)DBNull.Value },
        new SqlParameter("@ClaimIds", SqlDbType.VarChar) { Value = claimIds ?? (object)DBNull.Value }
            ];

            DataTable result = _sqlConnect.ExecuteStoredProcedure("AddRole", parameters);

            if (result != null && result.Rows.Count > 0)
            {
                // Extract the RoleId from the DataTable
                DataRow row = result.Rows[0];
                int roleId = Utility.NullToInt(row["RoleId"]); // Assuming "RoleId" is the column name

                return roleId;
            }
            else
            {
                // Handle the case where the stored procedure didn't return a result set
                // This could indicate an error in the stored procedure
                return -2; // Or another appropriate error code
            }
        }

        public bool EditRole(int id, string name, string description, bool isActive, string claimIds)
        {
            SqlParameter[] parameters =
            [
                new SqlParameter("@RoleId", SqlDbType.Int) { Value = id },
                new SqlParameter("@RoleName", SqlDbType.VarChar) { Value = name ?? (object)DBNull.Value },
                new SqlParameter("@RoleDescription", SqlDbType.VarChar) { Value = description ?? (object)DBNull.Value },
                new SqlParameter("@IsActive", SqlDbType.Bit) { Value = isActive },
                new SqlParameter("@ClaimIds", SqlDbType.VarChar) { Value = claimIds ?? (object)DBNull.Value }
            ];

            try
            {
                DataTable result = _sqlConnect.ExecuteStoredProcedure("EditRole", parameters);

                if (result != null && result.Rows.Count > 0)
                {
                    DataRow row = result.Rows[0];
                    // Assuming the stored procedure returns a result set with a 'RoleId' column.
                    int roleId = Utility.NullToInt(row["RoleId"]);
                    return roleId > 0;  // Indicate success if RoleId is greater than zero
                }
                else
                {
                    // Handle the case where the stored procedure doesn't return a result set.
                    return false; // Or another appropriate error code
                }
            }
            catch (Exception ex)
            {
                // Log the exception properly
                Console.WriteLine($"Error in UpdateRole: {ex.Message}");
                return false; // Or another appropriate error code for exceptions
            }
        }
        public void SetRoleStatus(int roleId, bool isActive)  // Updated implementation
        {
            SqlParameter[] parameters = [
                new SqlParameter("@RoleId", SqlDbType.Int) { Value = roleId },
                new SqlParameter("@IsActive", SqlDbType.Bit) { Value = isActive }
            ];

            _sqlConnect.ExecuteStoredProcedureNonQuery("SetRoleStatus", parameters);
        }

        public Role GetRoleById(int roleId)
        {
            try
            {
                string procedureName = "GetRoleById";

                SqlParameter[] parameters = new SqlParameter[]
                {
            new SqlParameter("@RoleId", SqlDbType.Int) { Value = roleId }
                };

                DataTable result = _sqlConnect.ExecuteStoredProcedure(procedureName, parameters);

                if (result.Rows.Count == 1)
                {
                    DataRow row = result.Rows[0];
                    var role = new Role
                    {
                        Id = Convert.ToInt32(row["Id"]),
                        Name = row["Name"].ToString(),
                        Description = row["Description"].ToString(),
                        IsActive = Convert.ToBoolean(row["IsActive"])
                    };
                    return role;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving claim by ID", ex);
            }
        }

        public List<int> GetClaimIdsForRole(int roleId)  //Implement this new method
        {
            try
            {
                string procedureName = "GetClaimIdsForRole";

                SqlParameter[] parameters = new SqlParameter[]
                {
            new SqlParameter("@RoleId", SqlDbType.Int) { Value = roleId }
                };

                DataTable result = _sqlConnect.ExecuteStoredProcedure(procedureName, parameters);

                List<int> claimIds = new List<int>();
                foreach (DataRow row in result.Rows)
                {
                    claimIds.Add(Convert.ToInt32(row["ClaimId"]));
                }

                return claimIds;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetClaimIdsForRole: {ex.Message}");
                return new List<int>(); // Return empty list in case of error
            }
        }
    }
}