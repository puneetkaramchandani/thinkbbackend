using Microsoft.EntityFrameworkCore;
using System;
using ThinkB.Invoice.Models;

namespace ThinkB.Invoice.Database
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
        {
        }

        public DbSet<ThinkB.Invoice.Models.Invoice> Invoices { get; set; }
        public DbSet<InvoiceItem> InvoiceItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ThinkB.Invoice.Models.Invoice>()
                .HasKey(i => i.InvoiceID);

            modelBuilder.Entity<InvoiceItem>()
                .HasKey(ii => ii.ItemID);

            modelBuilder.Entity<InvoiceItem>()
                .HasOne(ii => ii.Invoice)
                .WithMany(i => i.Items)
                .HasForeignKey(ii => ii.InvoiceID)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
