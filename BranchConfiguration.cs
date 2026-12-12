using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Assifnment04.EF_Core
{
    internal class BranchConfiguration : IEntityTypeConfiguration<Branch>
    {
        public void Configure(EntityTypeBuilder<Branch> builder)
        {
            builder.HasKey(br => br.Code);
            builder.Property(br => br.Name).IsRequired().HasMaxLength(100);
            builder.Property(br => br.Address).IsRequired().HasMaxLength(200);
            builder.Property(br => br.PhoneNumber).IsRequired().HasMaxLength(20);

            builder.HasOne(o => o.Manager)
                   .WithOne(m => m.Branch)
                   .HasForeignKey<Branch>(o => o.ManagerId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
