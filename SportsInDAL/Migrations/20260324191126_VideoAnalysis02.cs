using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SportsInDAL.Migrations
{
    /// <inheritdoc />
    public partial class VideoAnalysis02 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PlayerDrillAnalyses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OriginalVideoUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DrillDurationSeconds = table.Column<double>(type: "float", nullable: false),
                    TotalBallTouches = table.Column<int>(type: "int", nullable: false),
                    AvgBallSpeedKmh = table.Column<double>(type: "float", nullable: false),
                    AvgPlayerSpeedKmh = table.Column<double>(type: "float", nullable: false),
                    AvgRKneeAngleDeg = table.Column<double>(type: "float", nullable: false),
                    AnalyzedVideoUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlayerDrillAnalyses", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PlayerDrillAnalyses");
        }
    }
}
