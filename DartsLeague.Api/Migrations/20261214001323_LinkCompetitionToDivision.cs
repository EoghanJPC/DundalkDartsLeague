using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DundalkDartsLeague.Api.Migrations
{
    /// <inheritdoc />
    public partial class LinkCompetitionToDivision : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Competitions_Divisions_DivisionsDivisionId",
                table: "Competitions");

            migrationBuilder.DropIndex(
                name: "IX_Competitions_DivisionsDivisionId",
                table: "Competitions");

            migrationBuilder.DropColumn(
                name: "DivisionsDivisionId",
                table: "Competitions");

            migrationBuilder.CreateIndex(
                name: "IX_Competitions_DivisionId",
                table: "Competitions",
                column: "DivisionId");

            migrationBuilder.AddForeignKey(
                name: "FK_Competitions_Divisions_DivisionId",
                table: "Competitions",
                column: "DivisionId",
                principalTable: "Divisions",
                principalColumn: "DivisionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Competitions_Divisions_DivisionId",
                table: "Competitions");

            migrationBuilder.DropIndex(
                name: "IX_Competitions_DivisionId",
                table: "Competitions");

            migrationBuilder.AddColumn<int>(
                name: "DivisionsDivisionId",
                table: "Competitions",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Competitions_DivisionsDivisionId",
                table: "Competitions",
                column: "DivisionsDivisionId");

            migrationBuilder.AddForeignKey(
                name: "FK_Competitions_Divisions_DivisionsDivisionId",
                table: "Competitions",
                column: "DivisionsDivisionId",
                principalTable: "Divisions",
                principalColumn: "DivisionId");
        }
    }
}
