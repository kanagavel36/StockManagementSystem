using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Serilog;
using StockManagementSystem.Models;
using StockManagementSystem.Repository;
using StockManagementSystem.StockException;
using System.Diagnostics;

namespace StockManagementSystem.Controllers
{
    public class DashBoardController : BaseController
    {
        private readonly IWebHostEnvironment _env;
        private readonly IRoleClaimRepository _roleClaimRepository;
        private readonly IUserRepository _userRepository;
        private readonly IStockRepository _stockRepository;
        private readonly IConfiguration _configuration;

        public DashBoardController(IConfiguration configuration,IWebHostEnvironment env,IRoleClaimRepository roleClaimRepository, IUserRepository userRepository, IStockRepository stockRepository, IHttpContextAccessor httpContextAccessor) : base(userRepository, httpContextAccessor)
        {
            _env = env;
            _roleClaimRepository = roleClaimRepository;
            _userRepository = userRepository;
            _stockRepository = stockRepository;
            _configuration = configuration;
        }
        public IActionResult Index()
        {
            try
            {
                Log.Information("DashBoard page triggered");
                return View();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error occured while Home page is triggered");
                #region setValuesToErrorViewModel
                var errorViewModelJsonString = JsonConvert.SerializeObject(SetValuesToErrorViewModel(ex));
                HttpContext.Session.SetString("ErrorViewModel", errorViewModelJsonString);
                #endregion
                return RedirectToAction("ErrorPage", "DashBoard");
            }
        }

        #region AboutPage
        [HttpGet]
        [Route("About")]
        public IActionResult About()
        {
            try
            {
                string viewName = "About";
                string folderName = "DashBoard";

                string viewPath = Path.Combine(_env.ContentRootPath, "Views", folderName, viewName + ".cshtml");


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

        //[HttpGet]
        //public JsonResult GetAllUser()
        //{
        //    try
        //    {
        //        List<User> users = _userRepository.GetAllUser();
        //        return Json(users);
        //    }
        //    catch (Exception ex)
        //    {
        //        // In case of error, return an error message as JSON
        //        return Json(new { message = "Error retrieving users", error = ex.Message });
        //    }
        //}
    }
}
