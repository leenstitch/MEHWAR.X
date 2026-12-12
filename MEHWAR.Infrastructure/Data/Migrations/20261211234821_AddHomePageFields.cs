using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MEHWARX.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddHomePageFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<TimeOnly>(
                name: "CloseTime",
                table: "Services",
                type: "time",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsVerified",
                table: "Services",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<TimeOnly>(
                name: "OpenTime",
                table: "Services",
                type: "time",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Tags",
                table: "Services",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "VerifiedAt",
                table: "Services",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "WalkingMinutesToUniversity",
                table: "HousingListings",
                type: "int",
                nullable: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_HousingListing_WalkingMinutes",
                table: "HousingListings",
                sql: "[WalkingMinutesToUniversity] IS NULL OR [WalkingMinutesToUniversity] >= 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_HousingListing_WalkingMinutes",
                table: "HousingListings");

            migrationBuilder.DropColumn(
                name: "CloseTime",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "IsVerified",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "OpenTime",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "Tags",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "VerifiedAt",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "WalkingMinutesToUniversity",
                table: "HousingListings");
        }
    }
}
