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
          var UserId = context.HttpContext.Session.GetString("UserId");

          if (context.Controller is LoginController && context.ActionDescriptor.RouteValues["controller"]?.ToLower() == "login" && context.ActionDescriptor.RouteValues["action"]?.ToLower() == "index")
            {
                if (UserId == null)
                {
                    return;
                }
                else
                {
                    context.Result = new RedirectResult("/");
                }
            }
            else if (context.Controller is DashBoardController && context.ActionDescriptor.RouteValues["controller"]?.ToLower() == "dashboard" && context.ActionDescriptor.RouteValues["action"]?.ToLower() == "index")
            {
                if (UserId == null)
                {
                    context.Result = new RedirectResult("/Login");
                }
                else
                {
                    return;
                }
            }
            else {
                if (UserId == null)
                {
                    context.Result = new RedirectResult("/Login");
                }
                else
                {
                    return;
                }
            }
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            // This method is optional and can be used for post-processing tasks after the action method is executed.
        }
    }
}
