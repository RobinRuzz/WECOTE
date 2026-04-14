using Microsoft.EntityFrameworkCore.Migrations;
using System;
using WECOTE_Web_App.BuisnessLogic.Models.Enums;

#nullable disable

namespace BuisnessLogic.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddingParkingGarages : Migration
    {
        Guid parkinggarageGuid = Guid.NewGuid();
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            Guid parkinggarageGuid = Guid.NewGuid();

            // 1. Create the Parent Table FIRST
            migrationBuilder.CreateTable(
                name: "ParkingGarages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table => { table.PrimaryKey("PK_ParkingGarages", x => x.Id); });

            // 2. Insert the Garage so the ID actually exists in the DB
            migrationBuilder.InsertData(
                table: "ParkingGarages",
                columns: new[] { "Id", "Name" },
                values: new object[] { parkinggarageGuid, "Altstadt" });

            // 3. Add the column (keep it nullable temporarily OR provide the real ID as default)
            migrationBuilder.AddColumn<Guid>(
                name: "ParkingGarageId",
                table: "ParkingSpaces",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: parkinggarageGuid); // Use the real GUID here, not 0000...

            // 4. Now create the Index and FK (it will pass now because the IDs match)
            migrationBuilder.CreateIndex(
                name: "IX_ParkingSpaces_ParkingGarageId",
                table: "ParkingSpaces",
                column: "ParkingGarageId");

            migrationBuilder.AddForeignKey(
                name: "FK_ParkingSpaces_ParkingGarages_ParkingGarageId",
                table: "ParkingSpaces",
                column: "ParkingGarageId",
                principalTable: "ParkingGarages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            // 5. Insert your specific seed spaces
            // ... (rest of your InsertData for ParkingSpaces)


            migrationBuilder.InsertData(
                    table: "ParkingSpaces",
                    columns: new[] { "Id", "ParkingSpaceState", "ParkingSpaceNumber", "HasWallBox", "IsHandicapped", "IsSmallSpace", "ParkingGarageId" },
                    values: new object[,]
                    {
                    { Guid.NewGuid(), (int)ParkingSpaceState.Free, 1, true,  false, false, parkinggarageGuid },
                    { Guid.NewGuid(), (int)ParkingSpaceState.Occupied, 2, false, true,  false, parkinggarageGuid },
                    { Guid.NewGuid(), (int)ParkingSpaceState.Free, 3, false, false, true, parkinggarageGuid  }
                    });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ParkingSpaces_ParkingGarages_ParkingGarageId",
                table: "ParkingSpaces");

            migrationBuilder.DropTable(
                name: "ParkingGarages");

            migrationBuilder.DropIndex(
                name: "IX_ParkingSpaces_ParkingGarageId",
                table: "ParkingSpaces");

            migrationBuilder.DropColumn(
                name: "ParkingGarageId",
                table: "ParkingSpaces");
        }
    }
}
