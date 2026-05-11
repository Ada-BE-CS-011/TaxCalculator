using Microsoft.EntityFrameworkCore;
using TaxCalculator.Domain.Entities;

namespace TaxCalculator.Domain.Data
{
    public class TaxCalculatorDbContext : DbContext
    {
        public TaxCalculatorDbContext(DbContextOptions<TaxCalculatorDbContext> options)
            : base(options)
        {
        }

        public DbSet<Threshold> Thresholds { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Threshold>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Value).IsRequired();
                entity.Property(e => e.CreatedAt).IsRequired();
            });
        }
    }
}
