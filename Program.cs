using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ShopXS.Data;
using ShopXS.Models.Entities;
using ShopXS.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Configure SQLite DbContext for development
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=shopxs.db";
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString)
        .ConfigureWarnings(w => w.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning)));

// Add Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

builder.Services.Configure<Microsoft.AspNetCore.Identity.SecurityStampValidatorOptions>(options =>
{
    options.ValidationInterval = TimeSpan.Zero;
});

// Configure cookie settings
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

// Add application services
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<ICartService, CartService>();
builder.Services.AddScoped<IOrderService, OrderService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
// Apply pending migrations and seed database (MySQL expected to be running)
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

    try
    {
        await context.Database.MigrateAsync();
    }
    catch (Exception ex)
    {
        // Fail fast with clear message so user can start the database cleanly
        Console.WriteLine($"Failed to apply migrations: {ex.Message}");
        throw;
    }

    // Create roles
    string[] roles = { "Admin", "Seller", "Customer" };
    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }

    // Create admin user
    var adminEmail = "admin@shopxs.com";
    var adminUser = await userManager.FindByEmailAsync(adminEmail);
    if (adminUser == null)
    {
        adminUser = new ApplicationUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            FirstName = "Admin",
            LastName = "User",
            EmailConfirmed = true
        };
        await userManager.CreateAsync(adminUser, "Admin@123");
        await userManager.AddToRoleAsync(adminUser, "Admin");
    }

    // Create demo seller user
    var sellerEmail = "seller@shopxs.com";
    var sellerUser = await userManager.FindByEmailAsync(sellerEmail);
    if (sellerUser == null)
    {
        sellerUser = new ApplicationUser
        {
            UserName = sellerEmail,
            Email = sellerEmail,
            FirstName = "Demo",
            LastName = "Seller",
            IsSeller = true,
            EmailConfirmed = true
        };
        await userManager.CreateAsync(sellerUser, "Seller@123");
        await userManager.AddToRoleAsync(sellerUser, "Seller");
    }

    // Seed demo products for each category
    if (!await context.Products.AnyAsync())
    {
        var categories = await context.Categories
            .Where(c => c.IsActive)
            .OrderBy(c => c.Id)
            .ToListAsync();

        var products = new List<Product>();
        var baseTime = DateTime.UtcNow;
        var nextProductId = 1;

        foreach (var category in categories)
        {
            var categoryProducts = category.Name switch
            {
                "Electronics" => new (string Title, decimal Price, int Stock, bool Featured)[]
                {
                    ("Wireless Bluetooth Headphones", 89.99m, 50, true),
                    ("Smart Fitness Watch", 149.99m, 35, true),
                    ("Portable Power Bank 20000mAh", 39.99m, 80, false),
                    ("USB-C Fast Charger 65W", 29.99m, 120, false)
                },
                "Books" => new (string Title, decimal Price, int Stock, bool Featured)[]
                {
                    ("C# and .NET Complete Guide", 39.99m, 85, true),
                    ("Modern Web Development Patterns", 34.99m, 70, false),
                    ("Data Structures in Practice", 29.99m, 90, false),
                    ("Clean Architecture Essentials", 36.99m, 75, true)
                },
                "Flowers" => new (string Title, decimal Price, int Stock, bool Featured)[]
                {
                },
                "Clothing" => new (string Title, decimal Price, int Stock, bool Featured)[]
                {
                    ("Premium Cotton T-Shirt", 24.99m, 150, true),
                    ("Slim Fit Denim Jeans", 49.99m, 90, false),
                    ("Unisex Hoodie", 44.99m, 70, true),
                    ("Classic Running Shorts", 19.99m, 110, false)
                },
                "Home & Garden" => new (string Title, decimal Price, int Stock, bool Featured)[]
                {
                    ("Stainless Steel Cookware Set", 129.99m, 25, true),
                    ("Indoor Plant Pot Set", 34.99m, 60, false),
                    ("LED Desk Lamp", 27.99m, 95, false),
                    ("Garden Water Hose 30m", 45.99m, 40, true)
                },
                "Sports" => new (string Title, decimal Price, int Stock, bool Featured)[]
                {
                    ("Professional Yoga Mat", 32.99m, 75, true),
                    ("Adjustable Dumbbell Pair", 179.99m, 20, true),
                    ("Football Training Cones Set", 22.99m, 65, false),
                    ("Insulated Sports Bottle", 18.99m, 130, false)
                },
                _ => new (string Title, decimal Price, int Stock, bool Featured)[]
                {
                    ($"{category.Name} Essentials Kit", 49.99m, 50, false),
                    ($"{category.Name} Pro Pack", 79.99m, 30, false),
                    ($"{category.Name} Starter Bundle", 29.99m, 70, false)
                }
            };

            for (var i = 0; i < categoryProducts.Length; i++)
            {
                var item = categoryProducts[i];
                var sku = $"{category.Name.Replace(" ", "").Replace("&", "")}-{category.Id:D2}-{i + 1:D2}";

                products.Add(new Product
                {
                    Id = nextProductId++,
                    Title = item.Title,
                    Description = $"High-quality {item.Title.ToLower()} for everyday use.",
                    Price = item.Price,
                    DiscountPrice = i % 2 == 0 ? Math.Round(item.Price * 0.9m, 2) : null,
                    Stock = item.Stock,
                    SKU = sku,
                    ImageUrl = $"https://picsum.photos/seed/{Uri.EscapeDataString(sku)}/600/400",
                    CategoryId = category.Id,
                    SellerId = sellerUser.Id,
                    IsApproved = true,
                    IsActive = true,
                    IsFeatured = item.Featured,
                    CreatedAt = baseTime.AddMinutes(-(products.Count + 1))
                });
            }
        }

        context.Products.AddRange(products);
        await context.SaveChangesAsync();
    }
}

app.Run();
