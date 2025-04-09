using StockManagementSystem.Models;

namespace StockManagementSystem.Helper
{
    public interface IUserContextHelper
    {
        UserDetails GetCurrentUser();
        bool HasClaim(string claimToCheck);
    }
}
