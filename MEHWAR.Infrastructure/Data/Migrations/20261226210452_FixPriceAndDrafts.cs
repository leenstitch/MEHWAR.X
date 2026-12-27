using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MEHWARX.Data.Migrations
{
    /// <inheritdoc />
    public partial class FixPriceAndDrafts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "MonthlyPrice",
                table: "HousingRooms",
                type: "decimal(10,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddColumn<decimal>(
                name: "MaxMonthlyPrice",
                table: "HousingListings",
                type: "decimal(10,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MaxMonthlyPrice",
                table: "HousingListings");

            migrationBuilder.AlterColumn<decimal>(
                name: "MonthlyPrice",
                table: "HousingRooms",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(10,2)");
        }
    }
}
