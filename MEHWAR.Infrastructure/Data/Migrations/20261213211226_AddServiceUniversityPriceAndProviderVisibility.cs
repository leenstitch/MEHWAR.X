using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MEHWARX.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddServiceUniversityPriceAndProviderVisibility : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsHiddenByProvider",
                table: "Services",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "PriceLevel",
                table: "Services",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UniversityId",
                table: "Services",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "WalkingMinutesToUniversity",
                table: "Services",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "HousingListings",
                type: "nvarchar(3000)",
                maxLength: 3000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(3000)",
                oldMaxLength: 3000);

            migrationBuilder.AddColumn<DateTime>(
                name: "AvailableFrom",
                table: "HousingListings",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IncludesBills",
                table: "HousingListings",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IncludesHeating",
                table: "HousingListings",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IncludesInternet",
                table: "HousingListings",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IncludesWater",
                table: "HousingListings",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_Services_UniversityId",
                table: "Services",
                column: "UniversityId");

            migrationBuilder.AddForeignKey(
                name: "FK_Services_Universities_UniversityId",
                table: "Services",
                column: "UniversityId",
                principalTable: "Universities",
                principalColumn: "UniversityId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Services_Universities_UniversityId",
                table: "Services");

            migrationBuilder.DropIndex(
                name: "IX_Services_UniversityId",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "IsHiddenByProvider",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "PriceLevel",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "UniversityId",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "WalkingMinutesToUniversity",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "AvailableFrom",
                table: "HousingListings");

            migrationBuilder.DropColumn(
                name: "IncludesBills",
                table: "HousingListings");

            migrationBuilder.DropColumn(
                name: "IncludesHeating",
                table: "HousingListings");

            migrationBuilder.DropColumn(
                name: "IncludesInternet",
                table: "HousingListings");

            migrationBuilder.DropColumn(
                name: "IncludesWater",
                table: "HousingListings");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "HousingListings",
                type: "nvarchar(3000)",
                maxLength: 3000,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(3000)",
                oldMaxLength: 3000,
                oldNullable: true);
        }
    }
}
