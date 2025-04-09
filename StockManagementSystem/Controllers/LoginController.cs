using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Serilog;
using StockManagementSystem.Models;
using StockManagementSystem.Repository;

namespace StockManagementSystem.Controllers
{
    public class LoginController : BaseController
    {

        private readonly ILoginRepository _loginRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;

        private readonly IUserRepository _userRepository;

        public LoginController(ILoginRepository LoginRepository,IUserRepository userRepository, IHttpContextAccessor httpContextAccessor) : base(userRepository, httpContextAccessor)// Add the constructor
        {

            _loginRepository = LoginRepository;
            _httpContextAccessor = httpContextAccessor;
            _userRepository = userRepository;

        }
        #region Login
        //GET: LoginController/Login
       [HttpGet]
        public IActionResult Index()
        {
            try
            {
                Log.Information("Login Page triggered");
                return View();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "An error occured while logging in");
                #region setValuesToErrorViewModel
                var errorViewModelJsonString = JsonConvert.SerializeObject(SetValuesToErrorViewModel(ex));
                HttpContext.Session.SetString("ErrorViewModel", errorViewModelJsonString);
                #endregion
                return RedirectToAction("ErrorPage", "DashBoard");
            }
        }

        //POST: LoginController/Login
       [HttpPost]
       [ValidateAntiForgeryToken]
        public IActionResult Index(UserLogin admin)
        {
            try
            {
                Log.Information("Login form is successfully submitted {0}", admin);
                int userId = _loginRepository.LoginUser(admin);


                if (userId > 0)
                {
                    Log.Information("Login successfull [adminId = {0}]", userId);
                    TempData["Title"] = "Login Successfull!";
                    TempData["SuccessMessage"] = "Login Verified";
                    _httpContextAccessor.HttpContext?.Session.SetString("UserId", userId + "");
                    return RedirectToAction("Index", "Dashboard");

                }
                else
                {
                    Log.Information("Login failed [adminId = {0}]", userId);
                    TempData["Title"] = "Login failed!";
                    TempData["FailureMessage"] = "The credentials you entered are incorrect. Please try again.";
                    _httpContextAccessor.HttpContext?.Session.Remove("UserId");
                    Log.Information("Login is failed [adminId={0}]", userId);
                    return RedirectToAction("Index", "Dashboard");
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "An error occured while logging in {0}", admin);
                #region setValuesToErrorViewModel
                var errorViewModelJsonString = JsonConvert.SerializeObject(SetValuesToErrorViewModel(ex));
                HttpContext.Session.SetString("ErrorViewModel", errorViewModelJsonString);
                #endregion
                return RedirectToAction("ErrorPage", "Home");
            }
        }
        #endregion Login

        #region Logout

        //[HttpPost]
        public IActionResult Logout()
        {
            try
            {
                _httpContextAccessor.HttpContext?.Session.Remove("UserId");
                return RedirectToAction("Index", "Login");
            }
            catch (Exception ex)
            {
                Log.Error(ex, "An error occured");
                #region setValuesToErrorViewModel
                var errorViewModelJsonString = JsonConvert.SerializeObject(SetValuesToErrorViewModel(ex));
                HttpContext.Session.SetString("ErrorViewModel", errorViewModelJsonString);
                #endregion
                return RedirectToAction("ErrorPage", "DashBoard");
            }
        }
        #endregion

        public IActionResult KeepAlive()
        {
            return Ok();
        }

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


    }

}
