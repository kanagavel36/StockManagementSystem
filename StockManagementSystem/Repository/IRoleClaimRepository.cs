using StockManagementSystem.Models;

namespace StockManagementSystem.Repository
{
    public interface IRoleClaimRepository
    {
        public List<Claim> GetAllClaims();
        public void SetClaimStatus(int ClaimId);
        public int AddClaim(Claim claim);
        public Claim GetClaimById(int claimId);
    }
}