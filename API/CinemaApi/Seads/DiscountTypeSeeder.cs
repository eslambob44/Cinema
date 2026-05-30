using CinamaDataAccessLayer.Models;

namespace CinemaApi.Seads
{
    public class DiscountTypeSeeder : ISeeder
    {
        public async Task SeedAsync(ApplicationDbContext context, IServiceProvider services)
        {
            if (context.DiscountTypes.Any()) return;
            context.DiscountTypes.Add(new DiscountType { Id = 1, Discount = "Global Discount" });
            context.DiscountTypes.Add(new DiscountType { Id = 2, Discount = "Movie based Discount" });
            context.DiscountTypes.Add(new DiscountType { Id = 3, Discount = "Genra based Discount" });
            context.DiscountTypes.Add(new DiscountType { Id = 4, Discount = "Show time based Discount" });
            await context.SaveChangesAsync();

        }
    }
}
