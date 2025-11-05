using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace poe_valja.Migrations
{
    /// <inheritdoc />
    public partial class addedPoeValja : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ChainGroups",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChainGroups", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Chains",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GroupId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Chains", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Chains_ChainGroups_GroupId",
                        column: x => x.GroupId,
                        principalTable: "ChainGroups",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Stores",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OpenTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    CloseTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    Visits = table.Column<int>(type: "int", nullable: false),
                    ChainId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Stores", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Stores_Chains_ChainId",
                        column: x => x.ChainId,
                        principalTable: "Chains",
                        principalColumn: "Id");
                });

            migrationBuilder.InsertData(
                table: "ChainGroups",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Group A" },
                    { 2, "Group B" }
                });

            migrationBuilder.InsertData(
                table: "Chains",
                columns: new[] { "Id", "GroupId", "Name" },
                values: new object[,]
                {
                    { 4, null, "Independent" },
                    { 1, 1, "Chain One" },
                    { 2, 1, "Chain Two" },
                    { 3, 2, "Chain Three" }
                });

            migrationBuilder.InsertData(
                table: "Stores",
                columns: new[] { "Id", "ChainId", "CloseTime", "Name", "OpenTime", "Visits" },
                values: new object[,]
                {
                    { 5, 4, new TimeSpan(0, 18, 0, 0, 0), "Independent Day", new TimeSpan(0, 10, 0, 0, 0), 0 },
                    { 1, 1, new TimeSpan(0, 17, 0, 0, 0), "Store A1", new TimeSpan(0, 8, 0, 0, 0), 0 },
                    { 2, 1, new TimeSpan(0, 21, 0, 0, 0), "Store A2", new TimeSpan(0, 9, 0, 0, 0), 0 },
                    { 3, 2, new TimeSpan(0, 0, 0, 0, 0), "Store B1", new TimeSpan(0, 0, 0, 0, 0), 0 },
                    { 4, 3, new TimeSpan(0, 3, 0, 0, 0), "Late Night", new TimeSpan(0, 20, 0, 0, 0), 0 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Chains_GroupId",
                table: "Chains",
                column: "GroupId");

            migrationBuilder.CreateIndex(
                name: "IX_Stores_ChainId",
                table: "Stores",
                column: "ChainId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Stores");

            migrationBuilder.DropTable(
                name: "Chains");

            migrationBuilder.DropTable(
                name: "ChainGroups");
        }
    }
}
