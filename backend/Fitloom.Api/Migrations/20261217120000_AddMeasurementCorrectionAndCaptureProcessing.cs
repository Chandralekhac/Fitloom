using Fitloom.Api.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Fitloom.Api.Migrations;

public partial class AddMeasurementCorrectionAndCaptureProcessing : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "ProcessingStatus",
            table: "CaptureSessions",
            type: "character varying(40)",
            maxLength: 40,
            nullable: false,
            defaultValue: "not-started");

        migrationBuilder.AddColumn<string>(
            name: "ProcessingErrorCode",
            table: "CaptureSessions",
            type: "character varying(80)",
            maxLength: 80,
            nullable: true);

        migrationBuilder.AddColumn<DateTime>(
            name: "ProcessedAtUtc",
            table: "CaptureSessions",
            type: "timestamp with time zone",
            nullable: true);

        migrationBuilder.CreateTable(
            name: "MeasurementCorrections",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                ProfileId = table.Column<Guid>(type: "uuid", nullable: false),
                MeasurementId = table.Column<Guid>(type: "uuid", nullable: false),
                MeasurementKey = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                OriginalValue = table.Column<decimal>(type: "numeric(8,3)", precision: 8, scale: 3, nullable: false),
                CorrectedValue = table.Column<decimal>(type: "numeric(8,3)", precision: 8, scale: 3, nullable: false),
                Unit = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                Source = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                RecordedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MeasurementCorrections", x => x.Id);
                table.ForeignKey(
                    name: "FK_MeasurementCorrections_MeasurementProfiles_ProfileId",
                    column: x => x.ProfileId,
                    principalTable: "MeasurementProfiles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_MeasurementCorrections_Measurements_MeasurementId",
                    column: x => x.MeasurementId,
                    principalTable: "Measurements",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_MeasurementCorrections_ProfileId_MeasurementKey_RecordedAtUtc",
            table: "MeasurementCorrections",
            columns: new[] { "ProfileId", "MeasurementKey", "RecordedAtUtc" });

        migrationBuilder.CreateIndex(
            name: "IX_MeasurementCorrections_MeasurementId",
            table: "MeasurementCorrections",
            column: "MeasurementId");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "MeasurementCorrections");
        migrationBuilder.DropColumn(name: "ProcessingStatus", table: "CaptureSessions");
        migrationBuilder.DropColumn(name: "ProcessingErrorCode", table: "CaptureSessions");
        migrationBuilder.DropColumn(name: "ProcessedAtUtc", table: "CaptureSessions");
    }
}
