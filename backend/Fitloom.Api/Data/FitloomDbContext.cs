using Fitloom.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Fitloom.Api.Data;

public sealed class FitloomDbContext(DbContextOptions<FitloomDbContext> options)
    : DbContext(options)
{
    public DbSet<Design> Designs => Set<Design>();

    public DbSet<CatalogProduct> CatalogProducts => Set<CatalogProduct>();

    public DbSet<CatalogProductImage> CatalogProductImages => Set<CatalogProductImage>();

    public DbSet<CatalogProductVariant> CatalogProductVariants => Set<CatalogProductVariant>();

    public DbSet<MeasurementProfile> MeasurementProfiles => Set<MeasurementProfile>();

    public DbSet<Measurement> Measurements => Set<Measurement>();

    public DbSet<CaptureSession> CaptureSessions => Set<CaptureSession>();

    public DbSet<CaptureSessionView> CaptureSessionViews => Set<CaptureSessionView>();

    public DbSet<MeasurementCorrection> MeasurementCorrections => Set<MeasurementCorrection>();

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

        modelBuilder.Entity<CatalogProduct>(entity =>
        {
            entity.HasKey(product => product.Id);
            entity.Property(product => product.Id).HasDefaultValueSql("gen_random_uuid()");
            entity.HasIndex(product => product.Slug).IsUnique();
            entity.HasIndex(product => new { product.Category, product.IsActive });
            entity.Property(product => product.Slug).HasMaxLength(160).IsRequired();
            entity.Property(product => product.Name).HasMaxLength(200).IsRequired();
            entity.Property(product => product.Category).HasMaxLength(80).IsRequired();
            entity.Property(product => product.Description).HasColumnType("text").IsRequired();
            entity.Property(product => product.CreatedAtUtc).HasColumnType("timestamp with time zone");
            entity.HasMany(product => product.Images)
                .WithOne(image => image.Product)
                .HasForeignKey(image => image.ProductId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasMany(product => product.Variants)
                .WithOne(variant => variant.Product)
                .HasForeignKey(variant => variant.ProductId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<CatalogProductImage>(entity =>
        {
            entity.HasKey(image => image.Id);
            entity.Property(image => image.Id).HasDefaultValueSql("gen_random_uuid()");
            entity.HasIndex(image => new { image.ProductId, image.DisplayOrder });
            entity.Property(image => image.ObjectKey).HasMaxLength(512).IsRequired();
            entity.Property(image => image.AltText).HasMaxLength(300).IsRequired();
        });

        modelBuilder.Entity<CatalogProductVariant>(entity =>
        {
            entity.HasKey(variant => variant.Id);
            entity.Property(variant => variant.Id).HasDefaultValueSql("gen_random_uuid()");
            entity.HasIndex(variant => variant.Sku).IsUnique();
            entity.HasIndex(variant => new { variant.ProductId, variant.Size }).IsUnique();
            entity.Property(variant => variant.Sku).HasMaxLength(80).IsRequired();
            entity.Property(variant => variant.Size).HasMaxLength(40).IsRequired();
            entity.Property(variant => variant.Price).HasPrecision(12, 2);
            entity.Property(variant => variant.Currency).HasColumnType("character(3)").IsRequired();
            entity.ToTable(table =>
            {
                table.HasCheckConstraint(
                    "CK_CatalogProductVariants_Price",
                    "\"Price\" >= 0");
                table.HasCheckConstraint(
                    "CK_CatalogProductVariants_StockQuantity",
                    "\"StockQuantity\" >= 0");
            });
        });

        modelBuilder.Entity<MeasurementProfile>(entity =>
        {
            entity.HasKey(profile => profile.Id);
            entity.Property(profile => profile.AccessTokenHash).HasMaxLength(64).IsRequired();
            entity.Property(profile => profile.Name).HasMaxLength(120).IsRequired();
            entity.Property(profile => profile.Unit).HasMaxLength(3).IsRequired();
            entity.Property(profile => profile.Source).HasMaxLength(40).IsRequired();
            entity.Property(profile => profile.ConsentVersion).HasMaxLength(40).IsRequired();
            entity.Property(profile => profile.CreatedAt).HasColumnType("timestamp with time zone");
            entity.Property(profile => profile.UpdatedAt).HasColumnType("timestamp with time zone");
            entity.Property(profile => profile.ConsentAcceptedAtUtc).HasColumnType("timestamp with time zone");
            entity.HasMany<Measurement>()
                .WithOne()
                .HasForeignKey(measurement => measurement.ProfileId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasMany<CaptureSession>()
                .WithOne()
                .HasForeignKey(session => session.ProfileId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<CaptureSession>(entity =>
        {
            entity.HasKey(session => session.Id);
            entity.Property(session => session.CaptureMode).HasMaxLength(40).IsRequired();
            entity.Property(session => session.ProtocolVersion).HasMaxLength(80).IsRequired();
            entity.Property(session => session.CalibrationMethod).HasMaxLength(40).IsRequired();
            entity.Property(session => session.ReadinessStatus).HasMaxLength(50).IsRequired();
            entity.Property(session => session.AssessmentSource).HasMaxLength(40).IsRequired();
            entity.Property(session => session.AssessmentModelVersion).HasMaxLength(100);
            entity.Property(session => session.ProcessingStatus).HasMaxLength(40).IsRequired();
            entity.Property(session => session.ProcessingErrorCode).HasMaxLength(80);
            entity.Property(session => session.CreatedAtUtc).HasColumnType("timestamp with time zone");
            entity.HasMany(session => session.Views)
                .WithOne()
                .HasForeignKey(view => view.CaptureSessionId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(session => new { session.ProfileId, session.CreatedAtUtc });
        });

        modelBuilder.Entity<CaptureSessionView>(entity =>
        {
            entity.HasKey(view => new { view.CaptureSessionId, view.View });
            entity.Property(view => view.View).HasMaxLength(12).IsRequired();
            entity.Property(view => view.FramingStatus).HasMaxLength(32).IsRequired();
            entity.Property(view => view.StabilityStatus).HasMaxLength(32).IsRequired();
            entity.Property(view => view.Confidence).HasPrecision(5, 4);
            entity.Property(view => view.LightingQuality).HasPrecision(5, 4);
            entity.Property(view => view.BlurQuality).HasPrecision(5, 4);
            entity.ToTable(table =>
            {
                table.HasCheckConstraint(
                    "CK_CaptureSessionViews_Confidence",
                    "\"Confidence\" IS NULL OR (\"Confidence\" >= 0 AND \"Confidence\" <= 1)");
                table.HasCheckConstraint(
                    "CK_CaptureSessionViews_LightingQuality",
                    "\"LightingQuality\" IS NULL OR (\"LightingQuality\" >= 0 AND \"LightingQuality\" <= 1)");
                table.HasCheckConstraint(
                    "CK_CaptureSessionViews_BlurQuality",
                    "\"BlurQuality\" IS NULL OR (\"BlurQuality\" >= 0 AND \"BlurQuality\" <= 1)");
            });
        });

        modelBuilder.Entity<Measurement>(entity =>
        {
            entity.HasKey(measurement => measurement.Id);
            entity.Property(measurement => measurement.Id).HasDefaultValueSql("gen_random_uuid()");
            entity.Property(measurement => measurement.MeasurementKey).HasMaxLength(40).IsRequired();
            entity.Property(measurement => measurement.Value).HasPrecision(8, 3);
            entity.Property(measurement => measurement.Unit).HasMaxLength(3).IsRequired();
            entity.Property(measurement => measurement.Source)
                .HasMaxLength(40)
                .HasDefaultValue("manual")
                .IsRequired();
            entity.Property(measurement => measurement.ModelVersion).HasMaxLength(100);
            entity.Property(measurement => measurement.Confidence).HasPrecision(5, 4);
            entity.Property(measurement => measurement.VerificationStatus)
                .HasMaxLength(40)
                .HasDefaultValue("unverified")
                .IsRequired();
            entity.Property(measurement => measurement.RecordedAt).HasColumnType("timestamp with time zone");
            entity.HasIndex(measurement => new { measurement.ProfileId, measurement.MeasurementKey })
                .IsUnique();
            entity.ToTable(table =>
            {
                table.HasCheckConstraint(
                    "CK_Measurements_Value",
                    "\"Value\" > 0");
                table.HasCheckConstraint(
                    "CK_Measurements_Confidence",
                    "\"Confidence\" IS NULL OR (\"Confidence\" >= 0 AND \"Confidence\" <= 1)");
            });
            entity.HasOne<CaptureSession>()
                .WithMany()
                .HasForeignKey(measurement => measurement.CaptureSessionId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<MeasurementCorrection>(entity =>
        {
            entity.HasKey(correction => correction.Id);
            entity.Property(correction => correction.Id).HasDefaultValueSql("gen_random_uuid()");
            entity.Property(correction => correction.MeasurementKey).HasMaxLength(40).IsRequired();
            entity.Property(correction => correction.Unit).HasMaxLength(3).IsRequired();
            entity.Property(correction => correction.Source).HasMaxLength(40).IsRequired();
            entity.Property(correction => correction.OriginalValue).HasPrecision(8, 3);
            entity.Property(correction => correction.CorrectedValue).HasPrecision(8, 3);
            entity.Property(correction => correction.RecordedAtUtc).HasColumnType("timestamp with time zone");
            entity.HasIndex(correction => new { correction.ProfileId, correction.MeasurementKey, correction.RecordedAtUtc });
            entity.HasOne<MeasurementProfile>()
                .WithMany()
                .HasForeignKey(correction => correction.ProfileId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne<Measurement>()
                .WithMany()
                .HasForeignKey(correction => correction.MeasurementId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
