using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SportsInDAL.Migrations
{
    /// <inheritdoc />
    public partial class VideoAnalysis03 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "PlayerDrillAnalyses",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "DrillAnalysis",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_PlayerDrillAnalyses_UserId",
                table: "PlayerDrillAnalyses",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_DrillAnalysis_UserId",
                table: "DrillAnalysis",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_DrillAnalysis_AspNetUsers_UserId",
                table: "DrillAnalysis",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PlayerDrillAnalyses_AspNetUsers_UserId",
                table: "PlayerDrillAnalyses",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DrillAnalysis_AspNetUsers_UserId",
                table: "DrillAnalysis");

            migrationBuilder.DropForeignKey(
                name: "FK_PlayerDrillAnalyses_AspNetUsers_UserId",
                table: "PlayerDrillAnalyses");

            migrationBuilder.DropIndex(
                name: "IX_PlayerDrillAnalyses_UserId",
                table: "PlayerDrillAnalyses");

            migrationBuilder.DropIndex(
                name: "IX_DrillAnalysis_UserId",
                table: "DrillAnalysis");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "PlayerDrillAnalyses");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "DrillAnalysis");
        }
    }
}
