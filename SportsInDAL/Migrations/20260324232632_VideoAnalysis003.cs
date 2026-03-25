using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SportsInDAL.Migrations
{
    /// <inheritdoc />
    public partial class VideoAnalysis003 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DribblingDrillAnalysis",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    OriginalVideoUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AnalyzedVideoUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DrillDurationSeconds = table.Column<double>(type: "float", nullable: false),
                    TotalTouches = table.Column<int>(type: "int", nullable: false),
                    TouchesPerSecond = table.Column<double>(type: "float", nullable: false),
                    AvgPlayerSpeedKmh = table.Column<double>(type: "float", nullable: false),
                    AvgBallDistanceMeters = table.Column<double>(type: "float", nullable: false),
                    HeadUpPercentage = table.Column<double>(type: "float", nullable: false),
                    HipBounceVarianceMeters = table.Column<double>(type: "float", nullable: false),
                    ConePassesForward = table.Column<int>(type: "int", nullable: false),
                    ConePassesBackward = table.Column<int>(type: "int", nullable: false),
                    ConeHits = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DribblingDrillAnalysis", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DribblingDrillAnalysis_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DribblingDrillAnalysis_UserId",
                table: "DribblingDrillAnalysis",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DribblingDrillAnalysis");
        }
    }
}
