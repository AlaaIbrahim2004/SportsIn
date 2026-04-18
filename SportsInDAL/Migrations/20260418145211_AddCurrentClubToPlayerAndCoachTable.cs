using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SportsInDAL.Migrations
{
    /// <inheritdoc />
    public partial class AddCurrentClubToPlayerAndCoachTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CurrentClubName",
                table: "Players",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CurrentClubName",
                table: "Coaches",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CurrentClubName",
                table: "Players");

            migrationBuilder.DropColumn(
                name: "CurrentClubName",
                table: "Coaches");
        }
    }
}
