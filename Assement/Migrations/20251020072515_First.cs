using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Assement.Migrations
{
    /// <inheritdoc />
    public partial class First : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "coaches",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Specailiztion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ExperenceYear = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_coaches", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "competions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Location = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_competions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "teams",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CoachId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_teams", x => x.Id);
                    table.ForeignKey(
                        name: "FK_teams_coaches_CoachId",
                        column: x => x.CoachId,
                        principalTable: "coaches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CompetionTeam",
                columns: table => new
                {
                    CompetionsId = table.Column<int>(type: "int", nullable: false),
                    TeamsId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CompetionTeam", x => new { x.CompetionsId, x.TeamsId });
                    table.ForeignKey(
                        name: "FK_CompetionTeam_competions_CompetionsId",
                        column: x => x.CompetionsId,
                        principalTable: "competions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CompetionTeam_teams_TeamsId",
                        column: x => x.TeamsId,
                        principalTable: "teams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "players",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Postion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    age = table.Column<int>(type: "int", nullable: false),
                    TeamId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_players", x => x.Id);
                    table.ForeignKey(
                        name: "FK_players_teams_TeamId",
                        column: x => x.TeamId,
                        principalTable: "teams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "coaches",
                columns: new[] { "Id", "ExperenceYear", "Name", "Specailiztion" },
                values: new object[,]
                {
                    { 1, 3, "Marwan", "Football" },
                    { 2, 2, "Ibrahim", "Basketball" },
                    { 3, 2, "Hussien", "Basketball" },
                    { 4, 2, "Saif", "Football" }
                });

            migrationBuilder.InsertData(
                table: "competions",
                columns: new[] { "Id", "Date", "Location", "Title" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 8, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Mansoura", "Chimp" },
                    { 2, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Paris", "Chimp" },
                    { 3, new DateTime(2025, 4, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Soudi Arabia", "Chimp" },
                    { 4, new DateTime(2025, 11, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Mansoura", "Chimp" }
                });

            migrationBuilder.InsertData(
                table: "teams",
                columns: new[] { "Id", "City", "CoachId", "Name" },
                values: new object[,]
                {
                    { 1, "Cairo", 1, "AlAhly" },
                    { 2, "Paris", 2, "Paris" },
                    { 3, "Cairo", 3, "Pyramids" }
                });

            migrationBuilder.InsertData(
                table: "players",
                columns: new[] { "Id", "Name", "Postion", "TeamId", "age" },
                values: new object[,]
                {
                    { 1, "Salah", "Goalkeeper", 1, 22 },
                    { 2, "Moody Amin", "Goalkeeper", 1, 32 },
                    { 3, "Messi", "Striker", 2, 32 },
                    { 4, "Popa", "Diffencer", 3, 32 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_CompetionTeam_TeamsId",
                table: "CompetionTeam",
                column: "TeamsId");

            migrationBuilder.CreateIndex(
                name: "IX_players_Name",
                table: "players",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_players_TeamId",
                table: "players",
                column: "TeamId");

            migrationBuilder.CreateIndex(
                name: "IX_teams_CoachId",
                table: "teams",
                column: "CoachId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_teams_Name",
                table: "teams",
                column: "Name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CompetionTeam");

            migrationBuilder.DropTable(
                name: "players");

            migrationBuilder.DropTable(
                name: "competions");

            migrationBuilder.DropTable(
                name: "teams");

            migrationBuilder.DropTable(
                name: "coaches");
        }
    }
}
