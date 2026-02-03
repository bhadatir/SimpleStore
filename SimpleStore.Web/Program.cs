using Microsoft.EntityFrameworkCore;
using SimpleStore.Data;
using SimpleStore.Services;
using SimpleStore.Web.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Register DB Context
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register Layers for Dependency Injection
builder.Services.AddScoped<ProductRepository>();
builder.Services.AddScoped<ProductService>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

// Request Logger Middleware
app.UseMiddleware<RequestLoggerMiddleware>();

app.UseStaticFiles();
app.UseRouting();
app.MapControllerRoute(name: "default", pattern: "{controller=Product}/{action=Index}/{id?}");

app.Run();
