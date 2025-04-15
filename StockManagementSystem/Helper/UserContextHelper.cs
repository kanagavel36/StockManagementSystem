using StockManagementSystem.Controllers;
using StockManagementSystem.Models;
using StockManagementSystem.Repository;

namespace StockManagementSystem.Helper
{
    public class UserContextHelper : IUserContextHelper
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserRepository _userRepository;
        private UserDetails _currentUserDetails = new UserDetails();

        public UserContextHelper(IUserRepository userRepository, IHttpContextAccessor httpContextAccessor)
        {
            _userRepository = userRepository;
            _httpContextAccessor = httpContextAccessor;
        }
        public UserDetails GetCurrentUser()
        {
            return new BaseController(_userRepository, _httpContextAccessor).CurrentUserDetails;
        }
        public bool HasClaim(string claimToCheck)
        {
            UserDetails currentUser = GetCurrentUser();
            HashSet<string> claimsSet = new HashSet<string>(currentUser?.ClaimNames?.Split(',') ?? Enumerable.Empty<string>(), StringComparer.OrdinalIgnoreCase);
            return claimsSet.Contains(claimToCheck);
            //return true;
        }
    }
}
