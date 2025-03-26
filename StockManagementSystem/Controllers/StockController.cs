using Microsoft.AspNetCore.Mvc;
using StockManagementSystem.Repository;

namespace StockManagementSystem.Controllers
{
    public class StockController : BaseController
    {
        public StockController(IHttpContextAccessor httpContextAccessor, IUserRepository userRepository) : base(userRepository, httpContextAccessor)
        {
            
        }
        public IActionResult Index()
        {
            return View();
        }
    }
}
