using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Fitloom.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddCaptureSessionsAndMeasurementProvenance : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CaptureSessionId",
                table: "Measurements",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Confidence",
                table: "Measurements",
                type: "numeric(5,4)",
                precision: 5,
                scale: 4,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModelVersion",
                table: "Measurements",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Source",
                table: "Measurements",
                type: "character varying(40)",
                maxLength: 40,
                nullable: false,
                defaultValue: "manual");

            migrationBuilder.AddColumn<string>(
                name: "VerificationStatus",
                table: "Measurements",
                type: "character varying(40)",
                maxLength: 40,
                nullable: false,
                defaultValue: "unverified");

            migrationBuilder.Sql(
                """
                UPDATE "Measurements" AS measurement
                SET "Source" = profile."Source",
                    "VerificationStatus" = 'unverified'
                FROM "MeasurementProfiles" AS profile
                WHERE profile."Id" = measurement."ProfileId";
                """);

            migrationBuilder.CreateTable(
                name: "CaptureSessions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ProfileId = table.Column<Guid>(type: "uuid", nullable: false),
                    CaptureMode = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    ProtocolVersion = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    CalibrationMethod = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    ReadinessStatus = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    AssessmentSource = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    AssessmentModelVersion = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CaptureSessions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CaptureSessions_MeasurementProfiles_ProfileId",
                        column: x => x.ProfileId,
                        principalTable: "MeasurementProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CaptureSessionViews",
                columns: table => new
                {
                    CaptureSessionId = table.Column<Guid>(type: "uuid", nullable: false),
                    View = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: false),
                    FramingStatus = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    StabilityStatus = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    Confidence = table.Column<decimal>(type: "numeric(5,4)", precision: 5, scale: 4, nullable: true),
                    LightingQuality = table.Column<decimal>(type: "numeric(5,4)", precision: 5, scale: 4, nullable: true),
                    BlurQuality = table.Column<decimal>(type: "numeric(5,4)", precision: 5, scale: 4, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CaptureSessionViews", x => new { x.CaptureSessionId, x.View });
                    table.CheckConstraint("CK_CaptureSessionViews_BlurQuality", "\"BlurQuality\" IS NULL OR (\"BlurQuality\" >= 0 AND \"BlurQuality\" <= 1)");
                    table.CheckConstraint("CK_CaptureSessionViews_Confidence", "\"Confidence\" IS NULL OR (\"Confidence\" >= 0 AND \"Confidence\" <= 1)");
                    table.CheckConstraint("CK_CaptureSessionViews_LightingQuality", "\"LightingQuality\" IS NULL OR (\"LightingQuality\" >= 0 AND \"LightingQuality\" <= 1)");
                    table.ForeignKey(
                        name: "FK_CaptureSessionViews_CaptureSessions_CaptureSessionId",
                        column: x => x.CaptureSessionId,
                        principalTable: "CaptureSessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Measurements_CaptureSessionId",
                table: "Measurements",
                column: "CaptureSessionId");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Measurements_Confidence",
                table: "Measurements",
                sql: "\"Confidence\" IS NULL OR (\"Confidence\" >= 0 AND \"Confidence\" <= 1)");

            migrationBuilder.CreateIndex(
                name: "IX_CaptureSessions_ProfileId_CreatedAtUtc",
                table: "CaptureSessions",
                columns: new[] { "ProfileId", "CreatedAtUtc" });

            migrationBuilder.AddForeignKey(
                name: "FK_Measurements_CaptureSessions_CaptureSessionId",
                table: "Measurements",
                column: "CaptureSessionId",
                principalTable: "CaptureSessions",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Measurements_CaptureSessions_CaptureSessionId",
                table: "Measurements");

            migrationBuilder.DropTable(
                name: "CaptureSessionViews");

            migrationBuilder.DropTable(
                name: "CaptureSessions");

            migrationBuilder.DropIndex(
                name: "IX_Measurements_CaptureSessionId",
                table: "Measurements");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Measurements_Confidence",
                table: "Measurements");

            migrationBuilder.DropColumn(
                name: "CaptureSessionId",
                table: "Measurements");

            migrationBuilder.DropColumn(
                name: "Confidence",
                table: "Measurements");

            migrationBuilder.DropColumn(
                name: "ModelVersion",
                table: "Measurements");

            migrationBuilder.DropColumn(
                name: "Source",
                table: "Measurements");

            migrationBuilder.DropColumn(
                name: "VerificationStatus",
                table: "Measurements");
        }
    }
}
