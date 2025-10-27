using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SportsInDAL.Data.Migrations
{
    /// <inheritdoc />
    public partial class RemoveSportTypeInClub : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SportType",
                table: "Clubs");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SportType",
                table: "Clubs",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
