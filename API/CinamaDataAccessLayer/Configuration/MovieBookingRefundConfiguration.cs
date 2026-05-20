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
    internal class MovieBookingRefundConfiguration : IEntityTypeConfiguration<MovieBookingRefund>
    {
        public void Configure(EntityTypeBuilder<MovieBookingRefund> builder)
        {
            builder.ToTable("MovieBookingRefunds");
            builder.HasKey(r => r.Id);
            builder.HasIndex(r => r.BookingId).IsUnique();
            builder.Property(r=>r.Refund).IsRequired();
            builder.HasOne(r => r.Booking).WithOne().HasPrincipalKey<MovieBooking>(b => b.Id)
                .HasForeignKey<MovieBookingRefund>(r => r.BookingId).OnDelete(DeleteBehavior.Restrict);

            
        }
    }
}
