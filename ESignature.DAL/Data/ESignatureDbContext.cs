using System;
using System.Collections.Generic;
using System.Text;
using ESignature.DAL.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ESignature.DAL.Context
{
    public class ESignatureDbContext : IdentityDbContext<AppUser, AppRole, int>
    {
        public ESignatureDbContext(DbContextOptions<ESignatureDbContext> options)
            : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ESignatureDbContext).Assembly);
        }
        public DbSet<FizikiPerson> FizikiPersons { get; set; }
        public DbSet<HuquqiPerson> HuquqiPersons { get; set; }
        public DbSet<Template> Templates { get; set; }
        public DbSet<Contract> Contracts { get; set; }
        public DbSet<ContractParty> ContractParties { get; set; }
        public DbSet<Signature> Signatures { get; set; }
        public DbSet<Document> Documents { get; set; }
    }
}
