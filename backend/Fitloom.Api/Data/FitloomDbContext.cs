using Fitloom.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Fitloom.Api.Data;

public sealed class FitloomDbContext(DbContextOptions<FitloomDbContext> options)
    : DbContext(options)
{
    public DbSet<Design> Designs => Set<Design>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Design>(entity =>
        {
            entity.HasKey(design => design.Id);
            entity.Property(design => design.Description)
                .HasColumnType("text")
                .IsRequired();
            entity.Property(design => design.CreatedAtUtc)
                .HasColumnType("timestamp with time zone");
        });
    }
}
