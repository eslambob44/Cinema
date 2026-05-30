using CinamaDataAccessLayer.Models;

namespace CinemaApi.Seads
{
    public class SeatTypeSeeder : ISeeder
    {
        public async Task SeedAsync(ApplicationDbContext context, IServiceProvider services)
        {
            if (context.SeatTypes.Any()) return;

            context.SeatTypes.AddRange(new SeatType { Id = 1, SeatType1 = "Normal", AdditionalCost = 0 },
                new SeatType { Id = 2, SeatType1 = "VIP", AdditionalCost = 10 });
            await context.SaveChangesAsync();

        }
    }
}
