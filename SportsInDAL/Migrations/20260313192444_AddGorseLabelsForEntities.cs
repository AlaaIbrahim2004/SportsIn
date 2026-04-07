using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SportsInDAL.Migrations
{
    /// <inheritdoc />
    public partial class AddGorseLabelsForEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "GorseLabels",
                table: "Scouts",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GorseLabels",
                table: "Posts",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GorseLabels",
                table: "Players",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GorseLabels",
                table: "Opportunities",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GorseLabels",
                table: "Institutes",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GorseLabels",
                table: "Courses",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GorseLabels",
                table: "Coaches",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GorseLabels",
                table: "Clubs",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GorseLabels",
                table: "Scouts");

            migrationBuilder.DropColumn(
                name: "GorseLabels",
                table: "Posts");

            migrationBuilder.DropColumn(
                name: "GorseLabels",
                table: "Players");

            migrationBuilder.DropColumn(
                name: "GorseLabels",
                table: "Opportunities");

            migrationBuilder.DropColumn(
                name: "GorseLabels",
                table: "Institutes");

            migrationBuilder.DropColumn(
                name: "GorseLabels",
                table: "Courses");

            migrationBuilder.DropColumn(
                name: "GorseLabels",
                table: "Coaches");

            migrationBuilder.DropColumn(
                name: "GorseLabels",
                table: "Clubs");
        }
    }
}
