using CommonUtility;
using Serilog;
using StockManagementSystem.DBConnect;
using StockManagementSystem.Filter;
using StockManagementSystem.Repository;

var builder = WebApplication.CreateBuilder(args);

#region Serilog
StockManagementSystemLogger logger = new StockManagementSystemLogger();
logger.BuildConfigure();
Log.Information("Stock Management System Application Started...");
#endregion

// Add services to the container.

#region Inject Service
builder.Services.AddScoped<ISQLConnect, SQLConnect>();
builder.Services.AddScoped<IRoleClaimRepository, RoleClaimRepository>();
builder.Services.AddScoped<IStockRepository, StockRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ILoginRepository, LoginRepository>();


#endregion

#region session
builder.Services.AddSession();
#endregion

builder.Services.AddHttpContextAccessor();
//builder.Services.AddControllersWithViews();
builder.Services.AddControllersWithViews(options =>              //Add AdminAuthenticationFilter Globally
{
    options.Filters.Add(typeof(AdminAuthenticationFilter));
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/DashBoard/Error");
}

app.UseStaticFiles();
app.UseSession();
app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Login}/{action=Index}/{id?}");
//app.UseEndpoints(endpoints =>
//{
//    endpoints.MapControllerRoute(
//        name: "default",
//        pattern: "{controller=Login}/{action=Index}/{id?}");
//});
app.Run();
