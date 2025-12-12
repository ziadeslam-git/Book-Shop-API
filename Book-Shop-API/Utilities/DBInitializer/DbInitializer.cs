using Book_Shop_API.Data;
using Book_Shop_API.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Book_Shop_API.Utilities.DBInitializer
{
    public class DbInitializer : IDbInitializer
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ApplicationDbContext _db;

        public DbInitializer(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            ApplicationDbContext db)
        {
            _roleManager = roleManager;
            _userManager = userManager;
            _db = db;
        }

        public void Initialize()
        {
            // Apply pending migrations
            // Apply pending migrations
            if (_db.Database.GetPendingMigrations().Count() > 0)
            {
                _db.Database.Migrate();
            }

            // Create roles if they don't exist
            if (!_roleManager.RoleExistsAsync(SD.ADMIN_ROLE).GetAwaiter().GetResult())
            {
                _roleManager.CreateAsync(new IdentityRole(SD.ADMIN_ROLE)).GetAwaiter().GetResult();
                _roleManager.CreateAsync(new IdentityRole(SD.CUSTOMER_ROLE)).GetAwaiter().GetResult();

                // Create admin user
                _userManager.CreateAsync(new ApplicationUser
                {
                    UserName = "admin@bookshop.com",
                    Email = "admin@bookshop.com",
                    FullName = "Admin User",
                    PhoneNumber = "1234567890",
                    EmailConfirmed = true
                }, "Admin123*").GetAwaiter().GetResult();

                ApplicationUser? user = _db.ApplicationUsers.FirstOrDefault(u => u.Email == "admin@bookshop.com");
                if (user != null)
                {
                    _userManager.AddToRoleAsync(user, SD.ADMIN_ROLE).GetAwaiter().GetResult();
                }
            }

            // Seed Categories
            if (!_db.Categories.Any())
            {
                var categories = new List<Category>
                {
                     new Category { Name = "Fiction", DisplayOrder = 1 },
                     new Category { Name = "Non-Fiction", DisplayOrder = 2 },
                     new Category { Name = "Science", DisplayOrder = 3 },
                     new Category { Name = "History", DisplayOrder = 4 },
                     new Category { Name = "Technology", DisplayOrder = 5 }
                };
                _db.Categories.AddRange(categories);
                _db.SaveChanges();
            }
        }
    }
}
