using System;
using System.Collections.Generic;
using System.Text;
using ESignature.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ESignature.DAL.Configurations
{
    public class SignatureConfiguration : IEntityTypeConfiguration<Signature>
    {
        public void Configure(EntityTypeBuilder<Signature> builder)
        {
            builder.Property(x => x.SignatureType)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(x => x.IpAddress)
                .HasMaxLength(50);

            builder.HasOne(x => x.Contract)
                .WithMany(x => x.Signatures)
                .HasForeignKey(x => x.ContractId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}