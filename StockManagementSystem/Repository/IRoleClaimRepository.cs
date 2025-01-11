using StockManagementSystem.Models;

namespace StockManagementSystem.Repository
{
    public interface IRoleClaimRepository
    {
        public List<Claim> GetAllClaims();
        public Claim GetClaimById(int claimId);
        public void AddClaim(Claim model);
        public void UpdateClaim(Claim model);
    }
}