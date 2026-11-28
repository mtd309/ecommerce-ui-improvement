
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using _31241021982_MaiThiThuyDuyen.Data;
using _31241021982_MaiThiThuyDuyen.Services;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Connection string 'DefaultConnection' was not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddDefaultIdentity<IdentityUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequiredLength = 6;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(100);
});

// DANG KY DICH VU GUI EMAIL BLACKCAT
builder.Services.AddScoped<EmailServiceNew>();

var app = builder.Build();

// ======================================
// PHAN QUYEN ADMIN BLACKCAT
// ======================================
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider
        .GetRequiredService<RoleManager<IdentityRole>>();

    var userManager = scope.ServiceProvider
        .GetRequiredService<UserManager<IdentityUser>>();

    const string adminEmail = "banhtrang7nu@gmail.com";

    // Tao role Admin neu chua ton tai
    if (!await roleManager.RoleExistsAsync("Admin"))
    {
        await roleManager.CreateAsync(new IdentityRole("Admin"));
    }

    // Tim tai khoan Admin
    var adminUser = await userManager.FindByEmailAsync(adminEmail);

    // Thu hoi quyen Admin cua cac tai khoan khac
    var currentAdmins = await userManager.GetUsersInRoleAsync("Admin");

    foreach (var user in currentAdmins)
    {
        if (!string.Equals(
            user.Email,
            adminEmail,
            StringComparison.OrdinalIgnoreCase))
        {
            await userManager.RemoveFromRoleAsync(user, "Admin");
        }
    }

    // Chi cap quyen Admin cho email duoc chi dinh
    if (adminUser != null &&
        !await userManager.IsInRoleAsync(adminUser, "Admin"))
    {
        await userManager.AddToRoleAsync(adminUser, "Admin");
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Movies}/{action=Index}/{id?}");

app.MapRazorPages();

app.Run();
