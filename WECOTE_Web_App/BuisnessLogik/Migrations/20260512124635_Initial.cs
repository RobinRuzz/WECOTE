using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WECOTE_Web_App.BuisnessLogic.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    UserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                    PasswordHash = table.Column<string>(type: "text", nullable: true),
                    SecurityStamp = table.Column<string>(type: "text", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "text", nullable: true),
                    PhoneNumber = table.Column<string>(type: "text", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ParkingGarages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ParkingGarages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    RoleId = table.Column<string>(type: "text", nullable: false),
                    ClaimType = table.Column<string>(type: "text", nullable: true),
                    ClaimValue = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<string>(type: "text", nullable: false),
                    ClaimType = table.Column<string>(type: "text", nullable: true),
                    ClaimValue = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    ProviderKey = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "text", nullable: true),
                    UserId = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "text", nullable: false),
                    RoleId = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "text", nullable: false),
                    LoginProvider = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    Name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    Value = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ParkingSpaces",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ParkingSpaceState = table.Column<int>(type: "integer", nullable: false),
                    ParkingSpaceNumber = table.Column<int>(type: "integer", nullable: false),
                    HasWallBox = table.Column<bool>(type: "boolean", nullable: false),
                    IsHandicapped = table.Column<bool>(type: "boolean", nullable: false),
                    IsSmallSpace = table.Column<bool>(type: "boolean", nullable: false),
                    ParkingGarageId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ParkingSpaces", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ParkingSpaces_ParkingGarages_ParkingGarageId",
                        column: x => x.ParkingGarageId,
                        principalTable: "ParkingGarages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Bookings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Start = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    End = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ParkingSpaceId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bookings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Bookings_ParkingSpaces_ParkingSpaceId",
                        column: x => x.ParkingSpaceId,
                        principalTable: "ParkingSpaces",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[] { "admin-role-0000-0000-000000000000", "375d3854-8d0e-4dc1-86a1-4ead90dfb262", "Administrator", "ADMINISTRATOR" });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "admin-user-0000-0000-000000000000", 0, "c1be8979-4fc2-480b-a583-d64c52c1b89b", "a@b.c", true, false, null, "A@B.C", "A@B.C", "AQAAAAIAAYagAAAAEHaDYsGn/9SZVQ/yf2d0KAfIK09E+KV6Iok5ul8Xngg9R1mCmAqusc8JbtYibngl9g==", null, false, "7507f552-641a-4f06-af7b-61358933ca59", false, "a@b.c" });

            migrationBuilder.InsertData(
                table: "ParkingGarages",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-0000-0000-000000000001"), "Parkhaus Kesselturm" },
                    { new Guid("22222222-2222-0000-0000-000000000002"), "Parkhaus Altstadt" },
                    { new Guid("33333333-3333-0000-0000-000000000003"), "Parkhaus Luzerner Kantonalbank" },
                    { new Guid("44444444-4444-0000-0000-000000000004"), "Parkhaus Casino" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { "admin-role-0000-0000-000000000000", "admin-user-0000-0000-000000000000" });

            migrationBuilder.InsertData(
                table: "ParkingSpaces",
                columns: new[] { "Id", "HasWallBox", "IsHandicapped", "IsSmallSpace", "ParkingGarageId", "ParkingSpaceNumber", "ParkingSpaceState" },
                values: new object[,]
                {
                    { new Guid("00000000-0000-0000-0000-000000000001"), false, false, false, new Guid("11111111-1111-0000-0000-000000000001"), 1, 0 },
                    { new Guid("00000000-0000-0000-0000-000000000002"), false, false, false, new Guid("11111111-1111-0000-0000-000000000001"), 2, 0 },
                    { new Guid("00000000-0000-0000-0000-000000000003"), false, false, false, new Guid("11111111-1111-0000-0000-000000000001"), 3, 0 },
                    { new Guid("00000000-0000-0000-0000-000000000004"), false, false, false, new Guid("11111111-1111-0000-0000-000000000001"), 4, 0 },
                    { new Guid("00000000-0000-0000-0000-000000000005"), false, false, false, new Guid("11111111-1111-0000-0000-000000000001"), 5, 0 },
                    { new Guid("00000000-0000-0000-0000-000000000006"), false, false, false, new Guid("11111111-1111-0000-0000-000000000001"), 6, 0 },
                    { new Guid("00000000-0000-0000-0000-000000000007"), true, false, false, new Guid("11111111-1111-0000-0000-000000000001"), 7, 0 },
                    { new Guid("00000000-0000-0000-0000-000000000008"), true, false, false, new Guid("11111111-1111-0000-0000-000000000001"), 8, 0 },
                    { new Guid("00000000-0000-0000-0000-000000000009"), false, true, false, new Guid("11111111-1111-0000-0000-000000000001"), 9, 0 },
                    { new Guid("00000000-0000-0000-0000-000000000010"), false, false, true, new Guid("11111111-1111-0000-0000-000000000001"), 10, 0 },
                    { new Guid("00000000-0000-0000-0000-000000000011"), false, false, false, new Guid("22222222-2222-0000-0000-000000000002"), 1, 0 },
                    { new Guid("00000000-0000-0000-0000-000000000012"), false, false, false, new Guid("22222222-2222-0000-0000-000000000002"), 2, 0 },
                    { new Guid("00000000-0000-0000-0000-000000000013"), false, false, false, new Guid("22222222-2222-0000-0000-000000000002"), 3, 0 },
                    { new Guid("00000000-0000-0000-0000-000000000014"), false, false, false, new Guid("22222222-2222-0000-0000-000000000002"), 4, 0 },
                    { new Guid("00000000-0000-0000-0000-000000000015"), false, false, false, new Guid("22222222-2222-0000-0000-000000000002"), 5, 0 },
                    { new Guid("00000000-0000-0000-0000-000000000016"), false, false, false, new Guid("22222222-2222-0000-0000-000000000002"), 6, 0 },
                    { new Guid("00000000-0000-0000-0000-000000000017"), true, false, false, new Guid("22222222-2222-0000-0000-000000000002"), 7, 0 },
                    { new Guid("00000000-0000-0000-0000-000000000018"), true, false, false, new Guid("22222222-2222-0000-0000-000000000002"), 8, 0 },
                    { new Guid("00000000-0000-0000-0000-000000000019"), false, true, false, new Guid("22222222-2222-0000-0000-000000000002"), 9, 0 },
                    { new Guid("00000000-0000-0000-0000-000000000020"), false, false, true, new Guid("22222222-2222-0000-0000-000000000002"), 10, 0 },
                    { new Guid("00000000-0000-0000-0000-000000000021"), false, false, false, new Guid("33333333-3333-0000-0000-000000000003"), 1, 0 },
                    { new Guid("00000000-0000-0000-0000-000000000022"), false, false, false, new Guid("33333333-3333-0000-0000-000000000003"), 2, 0 },
                    { new Guid("00000000-0000-0000-0000-000000000023"), false, false, false, new Guid("33333333-3333-0000-0000-000000000003"), 3, 0 },
                    { new Guid("00000000-0000-0000-0000-000000000024"), false, false, false, new Guid("33333333-3333-0000-0000-000000000003"), 4, 0 },
                    { new Guid("00000000-0000-0000-0000-000000000025"), false, false, false, new Guid("33333333-3333-0000-0000-000000000003"), 5, 0 },
                    { new Guid("00000000-0000-0000-0000-000000000026"), false, false, false, new Guid("33333333-3333-0000-0000-000000000003"), 6, 0 },
                    { new Guid("00000000-0000-0000-0000-000000000027"), true, false, false, new Guid("33333333-3333-0000-0000-000000000003"), 7, 0 },
                    { new Guid("00000000-0000-0000-0000-000000000028"), true, false, false, new Guid("33333333-3333-0000-0000-000000000003"), 8, 0 },
                    { new Guid("00000000-0000-0000-0000-000000000029"), false, true, false, new Guid("33333333-3333-0000-0000-000000000003"), 9, 0 },
                    { new Guid("00000000-0000-0000-0000-000000000030"), false, false, true, new Guid("33333333-3333-0000-0000-000000000003"), 10, 0 },
                    { new Guid("00000000-0000-0000-0000-000000000031"), false, false, false, new Guid("44444444-4444-0000-0000-000000000004"), 1, 0 },
                    { new Guid("00000000-0000-0000-0000-000000000032"), false, false, false, new Guid("44444444-4444-0000-0000-000000000004"), 2, 0 },
                    { new Guid("00000000-0000-0000-0000-000000000033"), false, false, false, new Guid("44444444-4444-0000-0000-000000000004"), 3, 0 },
                    { new Guid("00000000-0000-0000-0000-000000000034"), false, false, false, new Guid("44444444-4444-0000-0000-000000000004"), 4, 0 },
                    { new Guid("00000000-0000-0000-0000-000000000035"), false, false, false, new Guid("44444444-4444-0000-0000-000000000004"), 5, 0 },
                    { new Guid("00000000-0000-0000-0000-000000000036"), false, false, false, new Guid("44444444-4444-0000-0000-000000000004"), 6, 0 },
                    { new Guid("00000000-0000-0000-0000-000000000037"), true, false, false, new Guid("44444444-4444-0000-0000-000000000004"), 7, 0 },
                    { new Guid("00000000-0000-0000-0000-000000000038"), true, false, false, new Guid("44444444-4444-0000-0000-000000000004"), 8, 0 },
                    { new Guid("00000000-0000-0000-0000-000000000039"), false, true, false, new Guid("44444444-4444-0000-0000-000000000004"), 9, 0 },
                    { new Guid("00000000-0000-0000-0000-000000000040"), false, false, true, new Guid("44444444-4444-0000-0000-000000000004"), 10, 0 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_ParkingSpaceId",
                table: "Bookings",
                column: "ParkingSpaceId");

            migrationBuilder.CreateIndex(
                name: "IX_ParkingSpaces_ParkingGarageId",
                table: "ParkingSpaces",
                column: "ParkingGarageId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "Bookings");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "ParkingSpaces");

            migrationBuilder.DropTable(
                name: "ParkingGarages");
        }
    }
}
