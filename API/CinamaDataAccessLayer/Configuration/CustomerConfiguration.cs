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
    internal class CustomerConfiguration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.HasKey(c => c.CustomerID);
            builder.HasIndex(c => c.UserName).IsUnique();

            builder.HasIndex(c=>c.Email).IsUnique();

            builder.Property(c=>c.UserName).IsRequired();
            builder.Property(c=>c.Email).IsRequired();
            builder.Property(c=>c.EmailConfirmed).HasDefaultValue(false);
            builder.Property(c => c.HashedPassword).IsRequired();
            builder.Property(c=>c.BirthDate ).IsRequired();
            builder.ToTable("Customers");

            builder.HasMany<Movie>(c => c.FavoriteMovies).WithMany(m=>m.FavoriteCustomers)
                .UsingEntity<CustomerFavoriteMovie>
                (
                s => 
                {
                    s.HasOne<Customer>(s => s.Customer).WithMany().HasForeignKey(s => s.CustomerID)
                    .OnDelete(DeleteBehavior.Restrict);
                    s.HasOne<Movie>(s => s.Movie).WithMany().HasForeignKey(s => s.MovieID)
                    .OnDelete(DeleteBehavior.Restrict);
                }
                );
        }
    }
}
