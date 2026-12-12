using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Assifnment04.EF_Core
{
    internal class CustomerConfiguration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.HasKey(c => c.Id);
            builder.Property(c => c.FullName).IsRequired().HasMaxLength(100);
            builder.Property(c => c.NationalId).IsRequired().HasMaxLength(14);
            builder.HasIndex(c => c.NationalId).IsUnique();
            builder.Property(c => c.DateOfBirth).HasColumnType("Date");
            builder.Property(c => c.Email).IsRequired().HasMaxLength(150);
            builder.Property(c => c.PhoneNumber).IsRequired().HasMaxLength(20);
            builder.Property(c => c.Address).IsRequired().HasMaxLength(200);
            builder.Property(c => c.CustomerType).HasConversion<string>().HasMaxLength(20);

            builder.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Customers_PhoneNumber",
                    "[PhoneNumber] LIKE '01_________'");

                t.HasCheckConstraint("CK_Customers_Email",
                    "[Email] LIKE '_%@_%._%' ");
            });
        }
    }
}
