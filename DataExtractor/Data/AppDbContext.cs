using Microsoft.EntityFrameworkCore;
using DataExtractor.Models;

namespace DataExtractor.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }
        
        public DbSet<UploadFile> UploadFiles => Set<UploadFile>();
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UploadFile>(entity =>
            {
                entity.HasKey(f => f.Id);
                entity.Property(f => f.FileName).IsRequired().HasMaxLength(255);
                entity.Property(f => f.Hash).IsRequired().HasMaxLength(64);
                entity.Property(f => f.UploadedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.HasIndex(f => f.Hash).IsUnique();
            });
        }
    }
}
