using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SportsInDAL.Migrations
{
    /// <inheritdoc />
    public partial class AddOpportunityMatchCriteria : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Requirements",
                table: "Opportunities",
                newName: "MatchCriteria_TargetUserType");

            migrationBuilder.AddColumn<string>(
                name: "AdditionalNotes",
                table: "Opportunities",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MatchCriteria_MaxAge",
                table: "Opportunities",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "MatchCriteria_MaxHeight",
                table: "Opportunities",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "MatchCriteria_MaxWeight",
                table: "Opportunities",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MatchCriteria_MinAge",
                table: "Opportunities",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MatchCriteria_MinExperienceYears",
                table: "Opportunities",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "MatchCriteria_MinHeight",
                table: "Opportunities",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "MatchCriteria_MinWeight",
                table: "Opportunities",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MatchCriteria_PreferredClubExperience",
                table: "Opportunities",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MatchCriteria_RequiredCertifications",
                table: "Opportunities",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MatchCriteria_TargetGender",
                table: "Opportunities",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MatchCriteria_TargetLocation",
                table: "Opportunities",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MatchCriteria_TargetPosition",
                table: "Opportunities",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MatchCriteria_TargetSpecialization",
                table: "Opportunities",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AdditionalNotes",
                table: "Opportunities");

            migrationBuilder.DropColumn(
                name: "MatchCriteria_MaxAge",
                table: "Opportunities");

            migrationBuilder.DropColumn(
                name: "MatchCriteria_MaxHeight",
                table: "Opportunities");

            migrationBuilder.DropColumn(
                name: "MatchCriteria_MaxWeight",
                table: "Opportunities");

            migrationBuilder.DropColumn(
                name: "MatchCriteria_MinAge",
                table: "Opportunities");

            migrationBuilder.DropColumn(
                name: "MatchCriteria_MinExperienceYears",
                table: "Opportunities");

            migrationBuilder.DropColumn(
                name: "MatchCriteria_MinHeight",
                table: "Opportunities");

            migrationBuilder.DropColumn(
                name: "MatchCriteria_MinWeight",
                table: "Opportunities");

            migrationBuilder.DropColumn(
                name: "MatchCriteria_PreferredClubExperience",
                table: "Opportunities");

            migrationBuilder.DropColumn(
                name: "MatchCriteria_RequiredCertifications",
                table: "Opportunities");

            migrationBuilder.DropColumn(
                name: "MatchCriteria_TargetGender",
                table: "Opportunities");

            migrationBuilder.DropColumn(
                name: "MatchCriteria_TargetLocation",
                table: "Opportunities");

            migrationBuilder.DropColumn(
                name: "MatchCriteria_TargetPosition",
                table: "Opportunities");

            migrationBuilder.DropColumn(
                name: "MatchCriteria_TargetSpecialization",
                table: "Opportunities");

            migrationBuilder.RenameColumn(
                name: "MatchCriteria_TargetUserType",
                table: "Opportunities",
                newName: "Requirements");
        }
    }
}
