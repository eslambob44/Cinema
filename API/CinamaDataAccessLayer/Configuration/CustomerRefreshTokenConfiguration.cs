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
    public class CustomerRefreshTokenConfiguration : IEntityTypeConfiguration<CustomerRefreshToken>
    {
        public void Configure(EntityTypeBuilder<CustomerRefreshToken> builder)
        {
           builder.HasKey(c=>c.Id).IsClustered();
            builder.HasIndex(c => c.CustomerID).IsUnique();
            builder.HasOne(c => c.Customer).WithOne().HasForeignKey<CustomerRefreshToken>(c => c.CustomerID).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(c=>c.Token).WithOne().HasForeignKey<CustomerRefreshToken>(c=>c.TokenId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
