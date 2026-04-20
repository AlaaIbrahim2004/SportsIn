using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SportsInDAL.Migrations
{
    /// <inheritdoc />
    public partial class AddOpportunityApplicationNavigations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "OpportunityId1",
                table: "OpportunityApplications",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_OpportunityApplications_OpportunityId1",
                table: "OpportunityApplications",
                column: "OpportunityId1");

            migrationBuilder.AddForeignKey(
                name: "FK_OpportunityApplications_Opportunities_OpportunityId1",
                table: "OpportunityApplications",
                column: "OpportunityId1",
                principalTable: "Opportunities",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OpportunityApplications_Opportunities_OpportunityId1",
                table: "OpportunityApplications");

            migrationBuilder.DropIndex(
                name: "IX_OpportunityApplications_OpportunityId1",
                table: "OpportunityApplications");

            migrationBuilder.DropColumn(
                name: "OpportunityId1",
                table: "OpportunityApplications");
        }
    }
}
