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
    internal class MovedMovieBookingConfiguration : IEntityTypeConfiguration<MovedMovieBooking>
    {
        public void Configure(EntityTypeBuilder<MovedMovieBooking> builder)
        {
            builder.HasKey(b => b.ID);
            builder.HasIndex(b => b.PrevBookingID).IsUnique();
            builder.Property(b => b.PrevBookingID).IsRequired();
            builder.HasIndex(b => b.NewBookingID).IsUnique();
            builder.Property(b => b.NewBookingID).IsRequired();
            builder.HasOne(b => b.PrevBooking).WithOne().HasForeignKey<MovedMovieBooking>(b => b.PrevBookingID)
                .HasPrincipalKey<MovieBooking>(b => b.Id).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(b => b.NewBooking).WithOne().HasForeignKey<MovedMovieBooking>(b => b.NewBookingID)
                .HasPrincipalKey<MovieBooking>(b => b.Id).OnDelete(DeleteBehavior.Restrict);

        }
    }
}
