using Microsoft.EntityFrameworkCore.Migrations;
using System;
using WECOTE_Web_App.BuisnessLogic.Models.Enums;

#nullable disable

namespace BuisnessLogic.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddParkingSpaces : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ParkingSpaces",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ParkingSpaceState = table.Column<int>(type: "int", nullable: false),
                    ParkingSpaceNumber = table.Column<int>(type: "int", nullable: false),
                    HasWallBox = table.Column<bool>(type: "boolean", nullable: false),
                    IsHandicapped = table.Column<bool>(type: "boolean", nullable: false),
                    IsSmallSpace = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ParkingSpaces", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "ParkingSpaces",
                columns: new[] { "Id", "ParkingSpaceState", "ParkingSpaceNumber", "HasWallBox", "IsHandicapped", "IsSmallSpace" },
                values: new object[,]
                {
                    { Guid.NewGuid(), (int)ParkingSpaceState.Free, 1, true,  false, false },
                    { Guid.NewGuid(), (int)ParkingSpaceState.Occupied, 2, false, true,  false },
                    { Guid.NewGuid(), (int)ParkingSpaceState.Free, 3, false, false, true  }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ParkingSpaces");
        }
    }
}
