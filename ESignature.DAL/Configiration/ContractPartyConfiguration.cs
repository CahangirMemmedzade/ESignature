using System;
using System.Collections.Generic;
using System.Text;
using ESignature.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ESignature.DAL.Configurations
{
    public class ContractPartyConfiguration : IEntityTypeConfiguration<ContractParty>
    {
        public void Configure(EntityTypeBuilder<ContractParty> builder)
        {
            builder.Property(x => x.FinOrVoen)
                .IsRequired()
                .HasMaxLength(10);

            builder.Property(x => x.Role)
                .IsRequired()
                .HasMaxLength(50);

            builder.HasOne(x => x.Contract)
                .WithMany(x => x.ContractParties)
                .HasForeignKey(x => x.ContractId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}