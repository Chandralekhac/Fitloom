using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Fitloom.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddMeasurementConsent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ConsentAcceptedAtUtc",
                table: "MeasurementProfiles",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "ConsentVersion",
                table: "MeasurementProfiles",
                type: "character varying(40)",
                maxLength: 40,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ConsentAcceptedAtUtc",
                table: "MeasurementProfiles");

            migrationBuilder.DropColumn(
                name: "ConsentVersion",
                table: "MeasurementProfiles");
        }
    }
}
