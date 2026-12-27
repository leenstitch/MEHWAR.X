using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MEHWARX.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddHousingSearchLogs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "HousingSearchLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ConversationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UniversityId = table.Column<int>(type: "int", nullable: false),
                    Gender = table.Column<int>(type: "int", nullable: false),
                    MaxPrice = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    WholeRoom = table.Column<bool>(type: "bit", nullable: false),
                    PlacesCount = table.Column<int>(type: "int", nullable: false),
                    RoomsCount = table.Column<int>(type: "int", nullable: true),
                    MaxWalkingMinutes = table.Column<int>(type: "int", nullable: true),
                    Furnished = table.Column<bool>(type: "bit", nullable: true),
                    Internet = table.Column<bool>(type: "bit", nullable: true),
                    Water = table.Column<bool>(type: "bit", nullable: true),
                    Heating = table.Column<bool>(type: "bit", nullable: true),
                    Bills = table.Column<bool>(type: "bit", nullable: true),
                    AmenityIds = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HousingSearchLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HousingSearchLogResult",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LogId = table.Column<int>(type: "int", nullable: false),
                    HousingId = table.Column<int>(type: "int", nullable: false),
                    Rank = table.Column<int>(type: "int", nullable: false),
                    MatchPercent = table.Column<int>(type: "int", nullable: false),
                    PricePerPerson = table.Column<decimal>(type: "decimal(10,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HousingSearchLogResult", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HousingSearchLogResult_HousingListings_HousingId",
                        column: x => x.HousingId,
                        principalTable: "HousingListings",
                        principalColumn: "HousingId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_HousingSearchLogResult_HousingSearchLogs_LogId",
                        column: x => x.LogId,
                        principalTable: "HousingSearchLogs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_HousingSearchLogResult_HousingId",
                table: "HousingSearchLogResult",
                column: "HousingId");

            migrationBuilder.CreateIndex(
                name: "IX_HousingSearchLogResult_LogId",
                table: "HousingSearchLogResult",
                column: "LogId");

            migrationBuilder.CreateIndex(
                name: "IX_HousingSearchLogs_ConversationId",
                table: "HousingSearchLogs",
                column: "ConversationId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HousingSearchLogResult");

            migrationBuilder.DropTable(
                name: "HousingSearchLogs");
        }
    }
}
