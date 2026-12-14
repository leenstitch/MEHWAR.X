using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MEHWARX.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddNightstandsCountToHousingRoom : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "NightstandsCount",
                table: "HousingRooms",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NightstandsCount",
                table: "HousingRooms");
        }
    }
}
