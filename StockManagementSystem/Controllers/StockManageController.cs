using Microsoft.AspNetCore.Mvc;

namespace StockManagementSystem.Controllers
{
    public class StockManageController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
