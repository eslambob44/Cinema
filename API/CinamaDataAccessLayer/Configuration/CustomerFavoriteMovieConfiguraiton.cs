using CinamaDataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinamaDataAccessLayer.Configuration
{
    internal class CustomerFavoriteMovieConfiguraiton : IEntityTypeConfiguration<CustomerFavoriteMovie>
    {
        public void Configure(EntityTypeBuilder<CustomerFavoriteMovie> builder)
        {
            builder.HasKey(c=>c.Id).IsClustered(true);
            builder.HasIndex(c=>new {CustomerID =  c.CustomerID , MovieID = c.MovieID})
                .IsUnique(true);

            builder.Property(c => c.CustomerID).IsRequired(true);
            builder.Property(c=>c.MovieID).IsRequired(true);

            builder.HasIndex(c => c.CustomerID);


            builder.ToTable("CustomerFavoriteMovies");

        }
    }
}
