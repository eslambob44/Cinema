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
    internal class PaymentConfiguration : IEntityTypeConfiguration<Payment>
    {
        public void Configure(EntityTypeBuilder<Payment> builder)
        {
            builder.ToTable(tb=>tb.UseSqlOutputClause(false));
            builder.HasKey(p=>new {p.OrderID,p.PaymentGateway});
            builder.HasIndex(p=>p.CheckoutID).IsUnique();
            builder.HasOne(p => p.MovieBooking).WithOne().HasPrincipalKey<MovieBooking>(b => b.Id)
                .HasForeignKey<Payment>(p => p.BookingID).OnDelete(DeleteBehavior.Restrict);
            builder.Property(p => p.CheckoutID).IsRequired(false);
            builder.Property(p=>p.Amount).IsRequired(false);
            builder.Property(p=>p.PaymentGateway).IsRequired();
            builder.HasIndex(p => p.BookingID).IsUnique(false);
            builder.Property(p=>p.RefundAmount).IsRequired(false);
        }
    }
}
