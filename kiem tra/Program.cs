using kiem_tra.Data;
using kiem_tra.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultUI()
    .AddDefaultTokenProviders();

builder.Services.AddAuthentication()
    .AddGoogle(options =>
    {
        IConfigurationSection googleAuthNSection =
            builder.Configuration.GetSection("Authentication:Google");
        options.ClientId = googleAuthNSection["ClientId"] ?? "defaultClientId";
        options.ClientSecret = googleAuthNSection["ClientSecret"] ?? "defaultClientSecret";
    });

var app = builder.Build();

// Seed Default Roles and Admin User
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        context.Database.Migrate();

        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

        // Seed Roles
        string[] roleNames = { "Admin", "STUDENT" };
        foreach (var roleName in roleNames)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
                await roleManager.CreateAsync(new IdentityRole(roleName));
        }

        // Seed Admin User
        var adminEmail = "admin@courseapp.com";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);
        if (adminUser == null)
        {
            adminUser = new ApplicationUser { UserName = "admin", Email = adminEmail };
            var result = await userManager.CreateAsync(adminUser, "Admin@123");
            if (result.Succeeded)
                await userManager.AddToRoleAsync(adminUser, "Admin");
        }

        // Seed Categories & Courses
        if (!context.Categories.Any())
        {
            var categories = new List<Category>
            {
                new Category { Name = "Công nghệ thông tin" },
                new Category { Name = "Kinh tế" },
                new Category { Name = "Ngoại ngữ" },
            };
            context.Categories.AddRange(categories);
            await context.SaveChangesAsync();

            var cat1 = context.Categories.First(c => c.Name == "Công nghệ thông tin");
            var cat2 = context.Categories.First(c => c.Name == "Kinh tế");
            var cat3 = context.Categories.First(c => c.Name == "Ngoại ngữ");

            var courses = new List<Course>
            {
                new Course { Name = "Lập trình C# cơ bản", Credits = 3, Lecturer = "TS. Nguyễn Văn A", CategoryId = cat1.Id, Image = "https://img-c.udemycdn.com/course/480x270/4526642_7a61_2.jpg" },
                new Course { Name = "ASP.NET Core MVC", Credits = 4, Lecturer = "ThS. Trần Thị B", CategoryId = cat1.Id, Image = "https://img-c.udemycdn.com/course/480x270/5264124_1455_3.jpg" },
                new Course { Name = "Cơ sở dữ liệu SQL", Credits = 3, Lecturer = "TS. Lê Văn C", CategoryId = cat1.Id, Image = "https://img-c.udemycdn.com/course/480x270/1187344_6aff_2.jpg" },
                new Course { Name = "Lập trình Web Frontend", Credits = 3, Lecturer = "ThS. Phạm Thị D", CategoryId = cat1.Id, Image = "https://img-c.udemycdn.com/course/480x270/3685442_cd5c.jpg" },
                new Course { Name = "Kinh tế vi mô", Credits = 2, Lecturer = "PGS. Hoàng Văn E", CategoryId = cat2.Id, Image = "https://img-c.udemycdn.com/course/480x270/1362070_b9a1_2.jpg" },
                new Course { Name = "Quản trị kinh doanh", Credits = 3, Lecturer = "TS. Ngô Thị F", CategoryId = cat2.Id, Image = "https://img-c.udemycdn.com/course/480x270/394676_ce3d_5.jpg" },
                new Course { Name = "Tiếng Anh giao tiếp", Credits = 2, Lecturer = "ThS. Smith John", CategoryId = cat3.Id, Image = "https://img-c.udemycdn.com/course/480x270/3616382_e67d_10.jpg" },
                new Course { Name = "Tiếng Nhật N5", Credits = 2, Lecturer = "ThS. Tanaka Yuki", CategoryId = cat3.Id, Image = "https://img-c.udemycdn.com/course/480x270/2216076_a7e1_4.jpg" },
            };
            context.Courses.AddRange(courses);
            await context.SaveChangesAsync();
        }
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while migrating or seeding the database.");
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
else
{
    app.UseMigrationsEndPoint();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapAreaControllerRoute(
    name: "admin",
    areaName: "Admin",
    pattern: "admin/{controller=Dashboard}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

app.Run();
