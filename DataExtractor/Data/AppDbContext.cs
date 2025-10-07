using Microsoft.EntityFrameworkCore;
using DataExtractor.Models;

namespace DataExtractor.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<UploadFile> UploadFiles => Set<UploadFile>();
        public DbSet<Status> Statuses => Set<Status>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Seed Status table
            modelBuilder.Entity<Status>().HasData(
                new Status { Id = 1, Code = "PENDING", Description = "Waiting for processing" },
                new Status { Id = 2, Code = "PROCESSING", Description = "Being processed" },
                new Status { Id = 3, Code = "PROCESSED", Description = "Processed successfully" },
                new Status { Id = 4, Code = "ERROR", Description = "Error during processing" }
            );

            // UploadFile config
            modelBuilder.Entity<UploadFile>(entity =>
            {
                entity.HasKey(f => f.Id);
                entity.Property(f => f.FileName).IsRequired().HasMaxLength(255);
                entity.Property(f => f.Hash).IsRequired().HasMaxLength(64);
                entity.Property(f => f.UploadedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.HasIndex(f => f.Hash).IsUnique();

                entity.Property(f => f.StatusId).HasDefaultValue(1);
                entity.HasOne(f => f.Status)
                      .WithMany()
                      .HasForeignKey(f => f.StatusId)
                      .IsRequired();
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
