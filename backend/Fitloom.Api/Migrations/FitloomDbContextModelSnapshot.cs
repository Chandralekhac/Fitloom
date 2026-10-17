using Fitloom.Api.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Fitloom.Api.Migrations;

[DbContext(typeof(FitloomDbContext))]
public sealed class FitloomDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasAnnotation("ProductVersion", "10.0.13")
            .HasAnnotation("Relational:MaxIdentifierLength", 63);

        modelBuilder.Entity("Fitloom.Api.Models.Design", entity =>
        {
            entity.Property<int>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("integer")
                .HasAnnotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            entity.Property<DateTime>("CreatedAtUtc")
                .HasColumnType("timestamp with time zone");

            entity.Property<string>("Description")
                .IsRequired()
                .HasColumnType("text");

            entity.HasKey("Id");
            entity.ToTable("Designs");
        });
    }
}
