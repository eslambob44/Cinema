using CinamaDataAccessLayer.Models;

namespace CinemaApi.Seads
{
    public class RoleSeeder : ISeeder
    {
        public async Task SeedAsync(ApplicationDbContext context, IServiceProvider services)
        {
            if (context.Roles.Any()) return;

            context.Roles.Add(new Role { RoleId = 1, Role1 = "Admin" });
            context.Roles.Add(new Role { RoleId = 2, Role1 = "Staff" });
            context.Roles.Add(new Role { RoleId = 3, Role1 = "Customer" });
            await context.SaveChangesAsync();
        }
    }
}
