using System;
using System.Collections.Generic;
using System.Text;
using ESignature.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ESignature.DAL.Configurations
{
    public class DocumentConfiguration : IEntityTypeConfiguration<Document>
    {
        public void Configure(EntityTypeBuilder<Document> builder)
        {
            builder.Property(x => x.FileUrl)
                .IsRequired();

            builder.Property(x => x.Hash)
                .IsRequired();

            builder.HasOne(x => x.Contract)
                .WithOne(x => x.Document)
                .HasForeignKey<Document>(x => x.ContractId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
