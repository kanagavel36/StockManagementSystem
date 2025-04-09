using StockManagementSystem.Models;
using System.Collections.Generic;

namespace StockManagementSystem.Repository
{
    public interface IRoleClaimRepository
    {
        public List<Claim> GetAllClaims();
        public void SetClaimStatus(int ClaimId,string LastUpdatedBy);
        public int AddClaim(Claim claim);
        public Claim GetClaimById(int claimId);
        public List<Role> GetAllRoles();
        public void SetRoleStatus(int roleId, bool isActive);
        public int EditClaim(Claim claim);
        public Role GetRoleById(int roleId);
        public int AddRole(Role role,string claimIds); // Modified
       public  bool EditRole(int id, string name, string description, bool isActive, string claimIds); // Modified
        List<int> GetClaimIdsForRole(int roleId);
    }
}

