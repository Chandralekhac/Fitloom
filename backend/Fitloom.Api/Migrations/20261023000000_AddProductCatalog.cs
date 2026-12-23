using Fitloom.Api.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Fitloom.Api.Migrations;

[DbContext(typeof(FitloomDbContext))]
[Migration("20261023000000_AddProductCatalog")]
public sealed class AddProductCatalog : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "CatalogProducts",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                Slug = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                Category = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                Description = table.Column<string>(type: "text", nullable: false),
                IsActive = table.Column<bool>(type: "boolean", nullable: false),
                CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
            },
            constraints: table => table.PrimaryKey("PK_CatalogProducts", product => product.Id));

        migrationBuilder.CreateTable(
            name: "CatalogProductImages",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                ProductId = table.Column<Guid>(type: "uuid", nullable: false),
                ObjectKey = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: false),
                AltText = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                DisplayOrder = table.Column<int>(type: "integer", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CatalogProductImages", image => image.Id);
                table.ForeignKey(
                    name: "FK_CatalogProductImages_CatalogProducts_ProductId",
                    column: image => image.ProductId,
                    principalTable: "CatalogProducts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "CatalogProductVariants",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                ProductId = table.Column<Guid>(type: "uuid", nullable: false),
                Sku = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                Size = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                Price = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                Currency = table.Column<string>(type: "character(3)", nullable: false),
                StockQuantity = table.Column<int>(type: "integer", nullable: false),
                IsActive = table.Column<bool>(type: "boolean", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CatalogProductVariants", variant => variant.Id);
                table.CheckConstraint("CK_CatalogProductVariants_Price", "\"Price\" >= 0");
                table.CheckConstraint("CK_CatalogProductVariants_StockQuantity", "\"StockQuantity\" >= 0");
                table.ForeignKey(
                    name: "FK_CatalogProductVariants_CatalogProducts_ProductId",
                    column: variant => variant.ProductId,
                    principalTable: "CatalogProducts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_CatalogProductImages_ProductId_DisplayOrder",
            table: "CatalogProductImages",
            columns: new[] { "ProductId", "DisplayOrder" });

        migrationBuilder.CreateIndex(
            name: "IX_CatalogProducts_Category_IsActive",
            table: "CatalogProducts",
            columns: new[] { "Category", "IsActive" });

        migrationBuilder.CreateIndex(
            name: "IX_CatalogProducts_Slug",
            table: "CatalogProducts",
            column: "Slug",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_CatalogProductVariants_ProductId_Size",
            table: "CatalogProductVariants",
            columns: new[] { "ProductId", "Size" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_CatalogProductVariants_Sku",
            table: "CatalogProductVariants",
            column: "Sku",
            unique: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "CatalogProductImages");
        migrationBuilder.DropTable(name: "CatalogProductVariants");
        migrationBuilder.DropTable(name: "CatalogProducts");
    }

    protected override void BuildTargetModel(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasAnnotation("ProductVersion", "10.0.13")
            .HasAnnotation("Relational:MaxIdentifierLength", 63);
        NpgsqlModelBuilderExtensions.UseIdentityByDefaultColumns(modelBuilder);

        modelBuilder.Entity("Fitloom.Api.Models.Design", entity =>
        {
            entity.Property<int>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("integer")
                .HasAnnotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);
            entity.Property<DateTime>("CreatedAtUtc").HasColumnType("timestamp with time zone");
            entity.Property<string>("Description").IsRequired().HasColumnType("text");
            entity.HasKey("Id");
            entity.ToTable("Designs");
        });

        modelBuilder.Entity("Fitloom.Api.Models.CatalogProduct", entity =>
        {
            entity.Property<Guid>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("uuid")
                .HasDefaultValueSql("gen_random_uuid()");
            entity.Property<string>("Category").IsRequired().HasMaxLength(80).HasColumnType("character varying(80)");
            entity.Property<DateTime>("CreatedAtUtc").HasColumnType("timestamp with time zone");
            entity.Property<string>("Description").IsRequired().HasColumnType("text");
            entity.Property<bool>("IsActive").HasColumnType("boolean");
            entity.Property<string>("Name").IsRequired().HasMaxLength(200).HasColumnType("character varying(200)");
            entity.Property<string>("Slug").IsRequired().HasMaxLength(160).HasColumnType("character varying(160)");
            entity.HasKey("Id");
            entity.HasIndex("Category", "IsActive");
            entity.HasIndex("Slug").IsUnique();
            entity.ToTable("CatalogProducts");
        });

        modelBuilder.Entity("Fitloom.Api.Models.CatalogProductImage", entity =>
        {
            entity.Property<Guid>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("uuid")
                .HasDefaultValueSql("gen_random_uuid()");
            entity.Property<string>("AltText").IsRequired().HasMaxLength(300).HasColumnType("character varying(300)");
            entity.Property<int>("DisplayOrder").HasColumnType("integer");
            entity.Property<string>("ObjectKey").IsRequired().HasMaxLength(512).HasColumnType("character varying(512)");
            entity.Property<Guid>("ProductId").HasColumnType("uuid");
            entity.HasKey("Id");
            entity.HasIndex("ProductId", "DisplayOrder");
            entity.ToTable("CatalogProductImages");
        });

        modelBuilder.Entity("Fitloom.Api.Models.CatalogProductVariant", entity =>
        {
            entity.Property<Guid>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("uuid")
                .HasDefaultValueSql("gen_random_uuid()");
            entity.Property<string>("Currency").IsRequired().HasColumnType("character(3)");
            entity.Property<bool>("IsActive").HasColumnType("boolean");
            entity.Property<decimal>("Price").HasPrecision(12, 2).HasColumnType("numeric(12,2)");
            entity.Property<Guid>("ProductId").HasColumnType("uuid");
            entity.Property<string>("Size").IsRequired().HasMaxLength(40).HasColumnType("character varying(40)");
            entity.Property<int>("StockQuantity").HasColumnType("integer");
            entity.Property<string>("Sku").IsRequired().HasMaxLength(80).HasColumnType("character varying(80)");
            entity.HasKey("Id");
            entity.HasIndex("ProductId", "Size").IsUnique();
            entity.HasIndex("Sku").IsUnique();
            entity.ToTable("CatalogProductVariants", table =>
            {
                table.HasCheckConstraint("CK_CatalogProductVariants_Price", "\"Price\" >= 0");
                table.HasCheckConstraint("CK_CatalogProductVariants_StockQuantity", "\"StockQuantity\" >= 0");
            });
        });

        modelBuilder.Entity("Fitloom.Api.Models.CatalogProductImage", entity =>
        {
            entity.HasOne("Fitloom.Api.Models.CatalogProduct", "Product")
                .WithMany("Images")
                .HasForeignKey("ProductId")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();
            entity.Navigation("Product");
        });

        modelBuilder.Entity("Fitloom.Api.Models.CatalogProductVariant", entity =>
        {
            entity.HasOne("Fitloom.Api.Models.CatalogProduct", "Product")
                .WithMany("Variants")
                .HasForeignKey("ProductId")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();
            entity.Navigation("Product");
        });

        modelBuilder.Entity("Fitloom.Api.Models.CatalogProduct", entity =>
        {
            entity.Navigation("Images");
            entity.Navigation("Variants");
        });
    }
}
