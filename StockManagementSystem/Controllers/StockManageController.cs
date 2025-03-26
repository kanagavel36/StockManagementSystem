using Microsoft.AspNetCore.Mvc;
using StockManagementSystem.Repository;

namespace StockManagementSystem.Controllers
{
    public class StockManageController : BaseController
    {
        public StockManageController(IHttpContextAccessor httpContextAccessor, IUserRepository userRepository) : base(userRepository, httpContextAccessor)
        {
            
        }
        public IActionResult Index()
        {
            return View();
        }
    }
}
