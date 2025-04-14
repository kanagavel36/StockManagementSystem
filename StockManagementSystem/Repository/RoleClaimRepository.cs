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

        public List<Claim> GetAllClaims(bool excludeInActive)
        {
            SqlParameter[] parameters =
            [
                new SqlParameter("@ExcludeInActive", SqlDbType.Bit) { Value = excludeInActive }
            ];
            DataTable result = _sqlConnect.ExecuteStoredProcedure("GetAllClaims", parameters);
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
            try
            {
                DataTable result = _sqlConnect.ExecuteStoredProcedure("AddClaim", parameters);
                if (result != null && result.Rows.Count > 0 && result.Rows[0] != null)
                {
                    return Utility.NullToInt(result.Rows[0]["ClaimId"]);
                }
                else
                {
                    return 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in AddClaim: {ex.Message}");
                return 0;
            }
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
                return 0;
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

        public List<Role> GetAllRoles(bool excludeInActive)
        {
            SqlParameter[] parameters =
            [
                new SqlParameter("@ExcludeInActive", SqlDbType.Bit) { Value = excludeInActive }
            ];
            DataTable result = _sqlConnect.ExecuteStoredProcedure("GetAllRoles", parameters);
            List<Role> roles = new List<Role>();
            foreach (DataRow row in result.Rows)
            {
                var role = new Role
                {
                    Id = Utility.NullToInt(row["Id"]),
                    Name = Utility.NullToString(row["Name"]),
                    Description = Utility.NullToString(row["Description"]),
                    IsActive = Utility.NullToBool(row["IsActive"]),
                    LastUpdatedBy = Utility.NullToString(row["LastUpdatedBy"]),
                    LastUpdated = Utility.NullToDateTime(row["LastUpdated"])
                   
                };
                roles.Add(role);
            }
            return roles;
        }

        public int AddRole(Role role)
        {
            SqlParameter[] parameters =
            [
                new SqlParameter("@Name", SqlDbType.VarChar) { Value = role.Name ?? (object)DBNull.Value },
                new SqlParameter("@Description", SqlDbType.VarChar) { Value = role.Description ?? (object)DBNull.Value },
                new SqlParameter("@ClaimIds", SqlDbType.VarChar) { Value = role.claimIds ?? (object)DBNull.Value },
                new SqlParameter("@LastUpdatedBy", SqlDbType.VarChar) { Value = role.LastUpdatedBy ?? (object)DBNull.Value }
            ];
            try
            {
                DataTable result = _sqlConnect.ExecuteStoredProcedure("AddRole", parameters);
                if (result != null && result.Rows.Count > 0 && result.Rows[0] != null)
                {
                    return Utility.NullToInt(result.Rows[0]["RoleId"]);
                }
                else
                {
                    return 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in AddRole: {ex.Message}");
                return 0;
            }
        }

        public int EditRole(Role role)
        {
            SqlParameter[] parameters =
            [
                new SqlParameter("@RoleId", SqlDbType.Int) { Value = role.Id },
                new SqlParameter("@RoleName", SqlDbType.VarChar) { Value = role.Name ?? (object)DBNull.Value },
                new SqlParameter("@RoleDescription", SqlDbType.VarChar) { Value = role.Description ?? (object)DBNull.Value },
                new SqlParameter("@IsActive", SqlDbType.Bit) { Value = role.IsActive },
                new SqlParameter("@ClaimIds", SqlDbType.VarChar) { Value = role.claimIds ?? (object)DBNull.Value },
                new SqlParameter("@LastUpdatedBy", SqlDbType.VarChar) { Value = role.LastUpdatedBy ?? (object)DBNull.Value }
            ];

            try
            {
                DataTable result = _sqlConnect.ExecuteStoredProcedure("EditRole", parameters);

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
                Console.WriteLine($"Error in UpdateRole: {ex.Message}");
                return 0;
            }
        }
        public void SetRoleStatus(int roleId, string LastUpdatedBy)
        {
            SqlParameter[] parameters = [
             new SqlParameter("@RoleId", SqlDbType.Int) { Value = Utility.NullToInt(roleId) },
                         new SqlParameter("@LastUpdatedBy", SqlDbType.VarChar) { Value = LastUpdatedBy ?? (object)DBNull.Value }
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

        public List<Claim> GetClaimIdsForRole(int roleId)  //Implement this new method
        {
            try
            {
                SqlParameter[] parameters = new SqlParameter[]
                {
                   new SqlParameter("@RoleId", SqlDbType.Int) { Value = roleId }
                };
                DataTable result = _sqlConnect.ExecuteStoredProcedure("GetClaimsByRoleId", parameters);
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
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetClaimIdsForRole: {ex.Message}");
                return new List<Claim>(); 
            }
        }
    }
}