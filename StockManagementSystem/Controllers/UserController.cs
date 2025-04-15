using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Serilog;
using StockManagementSystem.Models;
using StockManagementSystem.StockException;
using System.Diagnostics;
using Microsoft.AspNetCore.Hosting;
using StockManagementSystem.Repository; // Add this using statement
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Data;
using CommonUtility;


namespace StockManagementSystem.Controllers
{

    public class UserController : BaseController
    {
        private readonly IWebHostEnvironment _env; // Declare the field
        private readonly IUserRepository _userRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UserController(IWebHostEnvironment env, IUserRepository userRepository, IHttpContextAccessor httpContextAccessor) : base(userRepository, httpContextAccessor)// Add the constructor
        {
            _env = env; // Initialize the field
            _userRepository = userRepository;
            _httpContextAccessor = httpContextAccessor;
        }
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        #region AboutPage
        [HttpGet]
        [Route("Admin")]
        public IActionResult Admin()
        {
            try
            {
                string viewName = "Admin";
                string folderName = "User";

                string viewPath = Path.Combine(_env.ContentRootPath,
                    "Views", folderName,
                    viewName + ".cshtml");


                Exception innerException = new Exception("About Page Not found");

                if (!System.IO.File.Exists(viewPath))
                {
                    throw new StockManagementException("About Page Not Found,Please Contact Admin", innerException);
                }

                Log.Information("About page triggered");
                return View();
            }
            catch (StockManagementException ex)
            {
                Log.Error(ex, "Error occured while About page is triggered");
                #region setValuesToErrorViewModel
                var errorViewModelJsonString = JsonConvert.SerializeObject(SetValuesToErrorViewModel(ex));
                HttpContext.Session.SetString("ErrorViewModel", errorViewModelJsonString);
                #endregion
                return RedirectToAction("ErrorPage", "Home");
            }
        }
        #endregion
        #region AboutPage
        [HttpGet]
        [Route("Employee")]
        public IActionResult Employee()
        {
            try
            {
                string viewName = "Employee";
                string folderName = "User";

                string viewPath = Path.Combine(_env.ContentRootPath,
                    "Views", folderName,
                    viewName + ".cshtml");


                Exception innerException = new Exception("About Page Not found");

                if (!System.IO.File.Exists(viewPath))
                {
                    throw new StockManagementException("About Page Not Found,Please Contact Admin", innerException);
                }

                Log.Information("About page triggered");
                return View();
            }
            catch (StockManagementException ex)
            {
                Log.Error(ex, "Error occured while About page is triggered");
                #region setValuesToErrorViewModel
                var errorViewModelJsonString = JsonConvert.SerializeObject(SetValuesToErrorViewModel(ex));
                HttpContext.Session.SetString("ErrorViewModel", errorViewModelJsonString);
                #endregion
                return RedirectToAction("ErrorPage", "Home");
            }
        }
        #endregion
        #region AboutPage
        [HttpGet]
        [Route("Customer")]
        public IActionResult Customer()
        {
            try
            {
                string viewName = "Customer";
                string folderName = "User";

                string viewPath = Path.Combine(_env.ContentRootPath,
                    "Views", folderName,
                    viewName + ".cshtml");


                Exception innerException = new Exception("About Page Not found");

                if (!System.IO.File.Exists(viewPath))
                {
                    throw new StockManagementException("About Page Not Found,Please Contact Admin", innerException);
                }

                Log.Information("About page triggered");
                return View();
            }
            catch (StockManagementException ex)
            {
                Log.Error(ex, "Error occured while About page is triggered");
                #region setValuesToErrorViewModel
                var errorViewModelJsonString = JsonConvert.SerializeObject(SetValuesToErrorViewModel(ex));
                HttpContext.Session.SetString("ErrorViewModel", errorViewModelJsonString);
                #endregion
                return RedirectToAction("ErrorPage", "Home");
            }
        }
        #endregion


        #region custom Error
        [HttpGet]
        public IActionResult ErrorPage()
        {
            ErrorViewModel? errorViewModel = new ErrorViewModel();
            var errorViewModelJsonString = HttpContext.Session.GetString("ErrorViewModel");
            if (errorViewModelJsonString != null)
            {
                errorViewModel = JsonConvert.DeserializeObject<ErrorViewModel>(errorViewModelJsonString);
            }
            Log.Error("Errorpage action triggered");

            if (errorViewModel != null)
            {
                errorViewModel.RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
                errorViewModel.RequestUrl = HttpContext.Request.Path.ToString();
                errorViewModel.IsTransient = true;
                errorViewModel.ErrorTime = DateTime.UtcNow;
                errorViewModel.ServerName = Environment.MachineName;
                errorViewModel.ErrorPath = HttpContext.Request.Path;
                errorViewModel.HttpMethod = HttpContext.Request.Method;
                errorViewModel.RequestUrl = HttpContext.Request.Path;
                errorViewModel.ReferrerUrl = HttpContext.Request.Headers["Referer"];
                errorViewModel.UserAgent = HttpContext.Request.Headers["User-Agent"];
                errorViewModel.UserIpAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
                Log.Error(JsonConvert.SerializeObject(errorViewModel), "ErrorViewModel Message:");
            }
            Log.Error("Error page is display to the user");
            return View(errorViewModel);
        }
        #endregion

        #region default Error
        [Route("_Error")]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            Log.Information("Error page triggered");
            string? message = "";
            string? routeWhereExceptionOccured = "";
            Exception exceptionThatOccured = new Exception();
            var exceptionFailure = HttpContext.Features.Get<IExceptionHandlerFeature>();    //It will be change(depending on frameswork)(remember that)

            if (exceptionFailure != null)
            {
                routeWhereExceptionOccured = exceptionFailure.Path;
                exceptionThatOccured = exceptionFailure.Error;

                message = routeWhereExceptionOccured + "----" + exceptionThatOccured.Message;
                Log.Error(exceptionFailure.ToString(), message);
            }

            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier, ErrorPath = routeWhereExceptionOccured, ErrorMessage = exceptionThatOccured.Message });
        }

        #endregion


        #region ErrorViewModel
        public ErrorViewModel SetValuesToErrorViewModel(Exception ex)
        {
            ErrorViewModel errorViewModel = new ErrorViewModel();
            errorViewModel.ExceptionType = ex.GetType().ToString();
            errorViewModel.TargetSite = ex.TargetSite?.ToString() ?? "Unknown";
            errorViewModel.ErrorMessage = ex.Message;
            errorViewModel.InnerExceptionMessage = ex.InnerException?.Message;
            errorViewModel.StackTrace = ex.StackTrace;
            errorViewModel.Source = ex.Source;
            errorViewModel.TargetSite = ex.TargetSite?.ToString();
            errorViewModel.HelpLink = ex.HelpLink;
            errorViewModel.HResult = ex.HResult;

            return errorViewModel;
        }
        #endregion
        [HttpGet]
        public List<UserDetails> GetAllUser(string type)
        {
            try
            {
                int currentUserTypeId = GetUserTypeIdByName(type);
                _httpContextAccessor.HttpContext?.Session.SetString("CurrentUserTypeId", JsonConvert.SerializeObject(currentUserTypeId) + "");
                var a = _userRepository.GetAllUser(type);
                return a;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error occured in GetAllClaims");
                return new List<UserDetails>();
            }
        }

        [HttpPost]
        public IActionResult SetUserStatus(int UserId,string UpdatedBy)
        {
            try
            {
                _userRepository.SetUserStatus(UserId, CurrentUserDetails?.Email);
                return Ok(new { Message = "User status updated successfully", IsSuccess = true });
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error occured in SetUserStatus");
                return StatusCode(500, new { Message = "Failed to update user status", IsSuccess = false });
            }
        }
        [HttpPost]
        public IActionResult AddUser(User user)
        {
            if (user == null)
            {
                return BadRequest(new { isAdded = false, message = "Request payload is empty." });
            }

            try
            {

                // Handle Profile Image Upload
                if (user.ProfileImage != null && user.ProfileImage.Length > 0)
                {
                    string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");

                    // Create folder if not exists
                    if (!Directory.Exists(uploadsFolder))
                        Directory.CreateDirectory(uploadsFolder);

                    // Unique file name using GUID
                    string uniqueFileName = $"{Guid.NewGuid()}_{user.ProfileImage.FileName}";
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    // Save the file
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        user.ProfileImage.CopyTo(fileStream);
                    }

                    // Save the relative URL to database
                    user.ProfileImageUrl = $"/uploads/{uniqueFileName}";
                }

                user.UpdatedBy = CurrentUserDetails?.Email;
                int userId = _userRepository.AddUser(user);

                return userId switch
                {
                    -1 => Ok(new { IsAdded = false, Message = "User already exists" }),
                    <= 0 => Ok(new { IsAdded = false, Message = "Failed to add user." }),
                    _ => Ok(new { IsAdded = true, Message = "User added successfully" })
                };
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error occured in AddUser");
                return StatusCode(500, new { isAdded = false, message = "Failed to add user." });
            }
        }


        public User GetUserById(int UserId)
        {
            try
            {
                return _userRepository.GetUserById(UserId);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error occured in GetClaimById");
                return new User();
            }
        }


        [HttpGet]
        public ActionResult<IEnumerable<object>> GetStates(int? countryId)
        {
            if (!countryId.HasValue)
            {
                return Ok(new List<object>()); // Return an empty list if countryId is null
            }

            try
            {
                var states = _userRepository.GetStatesByCountryId(countryId.Value)
                    .Select(s => new { text = s.Value, value = s.Key }); // Project to { text, value }

                return Ok(states);
            }
            catch (Exception ex)
            {
                Log.Error(ex, $"Error in GetStates for countryId {countryId}");
                return StatusCode(500, "An error occurred while retrieving states.");
            }
        }

        [HttpGet]
        public ActionResult<IEnumerable<object>> GetCities(int? stateId)
        {
            if (!stateId.HasValue)
            {
                return Ok(new List<object>()); // Return an empty list if stateId is null
            }

            try
            {
                var cities = _userRepository.GetCitiesByStateId(stateId.Value)
                    .Select(c => new { text = c.Value, value = c.Key }); // Project to { text, value }

                return Ok(cities);
            }
            catch (Exception ex)
            {
                Log.Error(ex, $"Error in GetCities for stateId {stateId}");
                return StatusCode(500, "An error occurred while retrieving cities.");
            }
        }
        private int GetUserTypeIdByName(string type)
        {
            var userTypes = _userRepository.GetAllUserTypes();
            var match = userTypes.FirstOrDefault(x => x.Value.Equals(type, StringComparison.OrdinalIgnoreCase));
            return match.Key != 0 ? match.Key : (int)0;
        }
        [HttpGet]
        public IActionResult GetUserTypes(string type = null)
        {
            try
            {
                List<KeyValuePair<int, string>> userTypes = _userRepository.GetAllUserTypes();

                if (!Utility.IsNullOrEmpty(type))
                {
                    userTypes = userTypes
                        .Where(ut => ut.Value.Equals(type, StringComparison.OrdinalIgnoreCase))
                        .ToList();

                    if (!userTypes.Any())
                        return NotFound($"User type '{type}' not found.");
                }

                var result = userTypes.Select(ut => new { text = ut.Value, value = ut.Key.ToString() }).ToList();
                return Ok(result);
            }
            catch (Exception ex)
            {
                // Log the exception properly
                Console.Error.WriteLine($"Error in UserController.GetUserTypes: {ex}");
                return StatusCode(500, "An error occurred while retrieving user types."); // Return a 500 error
            }
        }
        [HttpGet]
        public IActionResult GetCountries()
        {
            try
            {
                List<KeyValuePair<int, string>> countries = _userRepository.GetAllCountries();

                // Convert to a format Kendo UI expects (an array of objects with text/value properties)
                var result = countries.Select(ut => new { text = ut.Value, value = ut.Key }).ToList();


                return Json(result);
            }
            catch (Exception ex)
            {
                // Log the exception properly
                Console.Error.WriteLine($"Error in UserController.GetCountries: {ex}");
                return StatusCode(500, "An error occurred while retrieving user types."); // Return a 500 error
            }
        }
        [HttpPost]
        public IActionResult EditUser(User user)
        {
            if (user == null)
            {
                return BadRequest(new { isUpdated = false, Message = "Request payload is empty." });
            }
            try
            {
                // Handle Profile Image Upload
                if (user.ProfileImage != null && user.ProfileImage.Length > 0)
                {
                    string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");

                    // Create folder if not exists
                    if (!Directory.Exists(uploadsFolder))
                        Directory.CreateDirectory(uploadsFolder);

                    // Unique file name using GUID
                    string uniqueFileName = $"{Guid.NewGuid()}_{user.ProfileImage.FileName}";
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    // Save the file
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        user.ProfileImage.CopyTo(fileStream);
                    }

                    // Save the relative URL to database
                    user.ProfileImageUrl = $"/uploads/{uniqueFileName}";
                }

                user.UpdatedBy = CurrentUserDetails?.Email;
                int result = _userRepository.EditUser(user);

                if (result > 0)
                {
                    return Ok(new { isUpdated = true, message = "User updated successfully", UserId = user.Id }); // Return success.
                }
                else if (result == -1)
                {
                    return NotFound(new { isUpdated = false, message = "User not found", result = -1 });  // Return 404 if not found.
                }
                else if (result == -2)
                {
                    return BadRequest(new { isUpdated = false, message = "The User email you've entered already exists. Please modify it.", result = -2 }); // Return 400 if name exists.
                }
                else
                {
                    return StatusCode(500, new { isUpdated = false, message = "Failed to update user." });  // Return 500 on error.
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error occurred in EditUser");
                return StatusCode(500, new { isUpdated = false, Message = "Failed to update user." });
            }
        }
    }
}