using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SportsInDAL.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDateConstraintsOfAds : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Ad_Dates_Valid",
                table: "Advertisements");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Ad_Dates_Valid",
                table: "Advertisements",
                sql: "[EndDate] > [StartDate]");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Ad_Dates_Valid",
                table: "Advertisements");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Ad_Dates_Valid",
                table: "Advertisements",
                sql: "[EndDate] >= [StartDate]");
        }
    }
}
