using ECommerceAdminPanel.Business.Services.Abstract;
using ECommerceAdminPanel.Business.Services.Concrete;
using ECommerceAdminPanel.DataAccess;
using ECommerceAdminPanel.DataAccess.Repositories.Abstract;
using ECommerceAdminPanel.DataAccess.Repositories.Concrete;
using Hangfire;
using Hangfire.SqlServer;
using ECommerceAdminPanel.Web.Filters;

var builder = WebApplication.CreateBuilder(args);

// Services
builder.Services.AddControllersWithViews();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// DI
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<StockDbConnection>();
builder.Services.AddScoped<IStockRepository, StockRepository>();
builder.Services.AddScoped<IStockService, StockService>();

// Hangfire
builder.Services.AddHangfire(config =>
    config.SetDataCompatibilityLevel(CompatibilityLevel.Version_170)
          .UseSimpleAssemblyNameTypeSerializer()
          .UseRecommendedSerializerSettings()
          .UseSqlServerStorage(builder.Configuration.GetConnectionString("StockDb"))
);
builder.Services.AddHangfireServer();

var app = builder.Build();

// Middleware sýrasý çok önemli
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthorization();

// Hangfire dashboard - AllowAll
app.UseHangfireDashboard("/hangfire", new DashboardOptions
{
    Authorization = new[] { new MyAuthorizationFilter() }
});

// Recurring job
RecurringJob.AddOrUpdate<IStockService>(
    x => x.UpdateAllStocksAsync(), "*/10 * * * *"
);

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
