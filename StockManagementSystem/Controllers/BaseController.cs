using CommonUtility;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Serilog;
using StockManagementSystem.Models;
using StockManagementSystem.Repository;

namespace StockManagementSystem.Controllers
{
    public class BaseController : Controller
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserRepository _userRepository;
        private UserDetails _currentUserDetails=new UserDetails();  // Backing field

        public BaseController(IUserRepository userRepository, IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
            _userRepository = userRepository;

        }

        public  UserDetails CurrentUserDetails
        {
            get
            {
                string userIdString = _httpContextAccessor.HttpContext?.Session.GetString("UserId");
                if (Utility.NullToString(userIdString) != string.Empty)
                {
                    int userId = JsonConvert.DeserializeObject<int>(userIdString);
                    UserDetails userDetails = _userRepository.GetUserByIdOrEmail(userId);
                    string userDetailsString = JsonConvert.SerializeObject(userDetails);
                    _httpContextAccessor.HttpContext?.Session.SetString("CurrentUserDetails", userDetailsString + "");
                    // Load from session only once per request.

                    if (!string.IsNullOrEmpty(userDetailsString))
                    {
                        try
                        {
                            _currentUserDetails = JsonConvert.DeserializeObject<UserDetails>(userDetailsString);
                        }
                        catch (JsonException ex)
                        {
                            // Handle deserialization error.  Important to log this.
                            Log.Error(ex, "Error deserializing CurrentUserDetails from session.");
                            // Consider clearing the session if deserialization fails.
                            _httpContextAccessor.HttpContext?.Session.Remove("CurrentUserDetails");
                            return new UserDetails();  // Or throw an exception, depending on your error handling strategy.
                        }
                    }

                    return _currentUserDetails;
                }
                else { 
                return new UserDetails();
                }
            }
        }
    }
}
