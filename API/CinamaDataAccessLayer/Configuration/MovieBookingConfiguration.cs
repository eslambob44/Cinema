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
    internal class MovieBookingConfiguration : IEntityTypeConfiguration<MovieBooking>
    {
        public void Configure(EntityTypeBuilder<MovieBooking> builder)
        {
            builder.ToTable("MovieBookings");
            builder.HasKey(b => b.Id);
            builder.Property(b => b.Status).HasDefaultValue(MovieBooking.enStatus.Pending);
            builder.Property(b => b.BookingDate).HasDefaultValueSql("GetDate()");
            builder.HasIndex(b => b.CustomerID);
            builder.HasIndex(b => b.ShowTimeID);

            builder.HasOne(b => b.Customer).WithMany().HasForeignKey(b => b.CustomerID)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(b => b.ShowTime).WithMany().HasForeignKey(b => b.ShowTimeID)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(b => b.Seats).WithMany(s => s.Bookings)
                .UsingEntity<MovieBookingSeats>
                (s =>
                {
                    s.HasOne(s=>s.Seat).WithMany().HasForeignKey(s=>s.SeatID)
                     .HasPrincipalKey(s=>s.SeatId).OnDelete(DeleteBehavior.Restrict);
                    s.HasOne(s => s.MovieBooking).WithMany().HasForeignKey(s => s.MovieBookingID)
                    .HasPrincipalKey(b => b.Id).OnDelete(DeleteBehavior.Restrict);
                    s.HasKey(s=>s.Id);
                    s.HasIndex(s => new { s.SeatID, s.MovieBookingID }).IsUnique();
                }
                );
        }
    }
}
