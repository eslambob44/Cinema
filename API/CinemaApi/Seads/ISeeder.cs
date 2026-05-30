using CinamaDataAccessLayer.Models;
using System;

namespace CinemaApi.Seads
{
    public interface ISeeder
    {
        Task SeedAsync(ApplicationDbContext context, IServiceProvider services);
    }
}
