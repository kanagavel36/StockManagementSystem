using Microsoft.AspNetCore.Mvc;
using StockManagementSystem.Models;
using StockManagementSystem.Repository;
using System.Diagnostics;

namespace StockManagementSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly IRoleClaimRepository _roleClaimRepository;
        private readonly IUserRepository _userRepository;
        private readonly IStockRepository _stockRepository;

        public HomeController(IRoleClaimRepository roleClaimRepository, IUserRepository userRepository, IStockRepository stockRepository)
        {
            _roleClaimRepository = roleClaimRepository;
            _userRepository = userRepository;
            _stockRepository = stockRepository;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public JsonResult GetAllUser()
        {
            try
            {
                List<User> users = _userRepository.GetAllUser();
                return Json(users);
            }
            catch (Exception ex)
            {
                // In case of error, return an error message as JSON
                return Json(new { message = "Error retrieving users", error = ex.Message });
            }
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
