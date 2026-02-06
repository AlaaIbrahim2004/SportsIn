using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SportsInDAL.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddColumnsIsDeletedInOpportunityAndOpportunityApplicationTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "OpportunityApplications",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Opportunities",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "OpportunityApplications");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Opportunities");
        }
    }
}
