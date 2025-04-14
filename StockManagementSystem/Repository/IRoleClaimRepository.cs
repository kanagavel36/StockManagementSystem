using StockManagementSystem.Models;
using System.Collections.Generic;

namespace StockManagementSystem.Repository
{
    public interface IRoleClaimRepository
    {
        public List<Claim> GetAllClaims(bool excludeInActive);
        public void SetClaimStatus(int ClaimId,string LastUpdatedBy);
        public int AddClaim(Claim claim);
        public Claim GetClaimById(int claimId);
        public List<Role> GetAllRoles(bool excludeInActive);
        public void SetRoleStatus(int roleId, string LastUpdatedBy);
        public int EditClaim(Claim claim);
        public Role GetRoleById(int roleId);
        public int AddRole(Role role); // Modified
       public  int EditRole(Role role); // Modified
        List<Claim> GetClaimIdsForRole(int roleId);
    }
}

