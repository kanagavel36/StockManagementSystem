using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using StockManagementSystem.Controllers;

namespace StockManagementSystem.Filter
{
    public class AdminAuthenticationFilter : IActionFilter
    {
        //[ExcludeHomeController]-->it is not working
        public void OnActionExecuting(ActionExecutingContext context)
        {
            if (context.Controller is LoginController)  //context.Controller.GetType().Name == "HomeController"
            {
                return;            // Skip the AdminAuthenticationFilter for HomeController and Login Controller
            }

            var UserId = context.HttpContext.Session.GetString("UserId");
           
            if (UserId == null)
            {
                context.Result = new RedirectResult("/");
            }
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            // This method is optional and can be used for post-processing tasks after the action method is executed.
        }
    }
}
