using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Preschool.Core.Interfaces;
using Preschool.Infrastructure.Data;
using Preschool.Infrastructure.Identity;
using Preschool.Infrastructure.Repositories;
using Preschool.Application.Common;
using Preschool.Infrastructure.Storage;
using Serilog;
using Preschool.Web.Identity;
using Preschool.Application;

var builder = WebApplication.CreateBuilder(args);

// Serilog
builder.Host.UseSerilog((ctx, cfg) =>
    cfg.ReadFrom.Configuration(ctx.Configuration).WriteTo.Console());

// Database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 8;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = true;
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

builder.Services.AddScoped<IUserClaimsPrincipalFactory<ApplicationUser>, AppUserClaimsPrincipalFactory>();
// Repositories
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

// Infrastructure: file storage
builder.Services.AddSingleton<IDocumentStorage>(sp =>
{
    var env = sp.GetRequiredService<IWebHostEnvironment>();
    var uploadsRoot = Path.Combine(env.WebRootPath, "uploads");
    return new LocalDocumentStorage(uploadsRoot);
});

// Infrastructure: file storage
builder.Services.AddSingleton<IDocumentStorage>(sp =>
{
    var env = sp.GetRequiredService<IWebHostEnvironment>();
    var uploadsRoot = Path.Combine(env.WebRootPath, "uploads");
    return new LocalDocumentStorage(uploadsRoot);
});

// Application services
builder.Services.AddApplicationServices();

// MVC
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Seed roles + default admin (idempotent)
using (var scope = app.Services.CreateScope())
{
    await DatabaseSeeder.SeedAsync(scope.ServiceProvider);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseSerilogRequestLogging();
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();