using CinamaDataAccessLayer.Models;
using CinemaApi.Options;

namespace CinemaApi.Seads
{
    public class AdminSeeder : ISeeder
        
    {

        
        public async Task SeedAsync(ApplicationDbContext context, IServiceProvider services)
        {
            MainAdminOption mainAdmin = services.GetService<MainAdminOption>();
            if (mainAdmin == null) return;

            if (context.Users.Any(u => u.UserId == mainAdmin.MainAdminID)) return;

            context.Users.Add
                (new User
                {
                    Email = "Enter your email here",
                    HashedPassword = Utility.clsCryptography.Hash("Enter your password here"),
                    IsActive = true,
                    RoleId = 1,
                    UserName = "Enter your name here",
                    UserId = (short)mainAdmin.MainAdminID
                });
            await context.SaveChangesAsync();

        }
    }
}
