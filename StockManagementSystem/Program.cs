using CommonUtility;
using Serilog;
using StockManagementSystem.DBConnect;
using StockManagementSystem.Repository;

var builder = WebApplication.CreateBuilder(args);

#region Serilog
StockManagementSystemLogger logger = new StockManagementSystemLogger();
logger.BuildConfigure();
Log.Information("Stock Management System Application Started...");
#endregion

// Add services to the container.

#region Inject Service
builder.Services.AddScoped<IRoleClaimRepository, RoleClaimRepository>();
builder.Services.AddScoped<IStockRepository, StockRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ISQLConnect, SQLConnect>();
#endregion

builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
