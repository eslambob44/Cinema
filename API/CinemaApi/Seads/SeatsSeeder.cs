using CinamaDataAccessLayer.Models;
using Microsoft.AspNetCore.Hosting.Server;
using Newtonsoft.Json;

namespace CinemaApi.Seads
{
    public class SeatsSeeder : ISeeder
    {
        public async Task SeedAsync(ApplicationDbContext context, IServiceProvider services)
        {
            if (context.Seats.Any()) return;

            string SeatsFile = File.ReadAllText("\\Seads\\Seats.json");
            if(string.IsNullOrEmpty(SeatsFile)) return;

            List<Seat> Seats = JsonConvert.DeserializeObject<List<Seat>>(SeatsFile);
            if(Seats==null) return;

            context.Seats.AddRange(Seats);
            context.SaveChanges();

        }
    }
}
