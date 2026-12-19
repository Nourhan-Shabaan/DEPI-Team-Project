using BusinessLogic.Services.Classes;
using BusinessLogic.Services.Interfaces;
using BusinessLogic.Storage;
using DataAccess.Contexts;
using DataAccess.Repositories.Classes;
using DataAccess.Repositories.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using UserAdministration.BusinessLogic.Services;
using UserAdministration.DataAccess.Models;
using WarrantyOS.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnectionString")));

builder.Services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
{
    options.User.RequireUniqueEmail = true;
    options.Password.RequiredLength = 8;
    options.Password.RequireDigit = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
})
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.SlidingExpiration = true;
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
});

builder.Services.Configure<SecurityStampValidatorOptions>(options =>
    options.ValidationInterval = TimeSpan.FromMinutes(1));

// UserAdministration Services
builder.Services.AddScoped<IUserAdministrationService, UserAdministrationService>();

// Domain Modules Services (Brands, ProductModels, Warranties, Products, Documents)
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IBrandService, BrandService>();
builder.Services.AddScoped<IProductModelService, ProductModelService>();
builder.Services.AddScoped<IWarrantyService, WarrantyService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IDocumentService, DocumentService>();
builder.Services.AddSingleton<IFileStorageService>(_ =>
    new LocalFileStorageService(Path.Combine(builder.Environment.ContentRootPath, "PrivateUploads")));
builder.Services.AddScoped<IServiceCenterRepository, ServiceCenterRepository>();
builder.Services.AddScoped<IRepairRepository, RepairRepository>();
builder.Services.AddScoped<IServiceCenterService, ServiceCenterService>();
builder.Services.AddScoped<IRepairService, RepairService>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUser, CurrentUser>();
builder.Services.AddScoped<IClaimService, ClaimService>();
var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Account/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

await SeedRolesAsync(app);
await SeedInitialAdminAsync(app);

app.Run();

static async Task SeedRolesAsync(WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<ApplicationRole>>();
    foreach (var (name, description) in new[]
    {
        ("Admin", "Full user and role administration"),
        ("Customer", "Standard WarrantyOS access"),
        ("Technician", "Manages maintenance requests, repair logs, service centers, and spare parts")
    })
    {
        if (!await roleManager.RoleExistsAsync(name))
        {
            var result = await roleManager.CreateAsync(new ApplicationRole { Name = name, Description = description });
            if (!result.Succeeded)
                throw new InvalidOperationException($"Could not provision the {name} role: " + string.Join("; ", result.Errors.Select(error => error.Description)));
        }
    }
}

static async Task SeedInitialAdminAsync(WebApplication app)
{
    var email = app.Configuration["InitialAdmin:Email"];
    var password = app.Configuration["InitialAdmin:Password"];
    if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password)) return;
    using var scope = app.Services.CreateScope();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    var user = await userManager.FindByEmailAsync(email);
    if (user is null)
    {
        user = new ApplicationUser
        {
            Email = email.Trim(),
            UserName = email.Trim(),
            FullName = app.Configuration["InitialAdmin:FullName"] ?? "WarrantyOS Administrator",
            EmailConfirmed = true,
            IsActive = true
        };
        var created = await userManager.CreateAsync(user, password);
        if (!created.Succeeded)
            throw new InvalidOperationException("Could not create the initial administrator: " + string.Join("; ", created.Errors.Select(error => error.Description)));
    }
    if (!await userManager.IsInRoleAsync(user, "Admin"))
    {
        var assigned = await userManager.AddToRoleAsync(user, "Admin");
        if (!assigned.Succeeded)
            throw new InvalidOperationException("Could not grant the initial administrator role: " + string.Join("; ", assigned.Errors.Select(error => error.Description)));
    }
}
