using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SportsInDAL.Migrations
{
    /// <inheritdoc />
    public partial class VideoAnalysis01 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DrillAnalysis",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OriginalVideoUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    KeeperHeightMeters = table.Column<double>(type: "float", nullable: false),
                    ReactionTimeSec = table.Column<double>(type: "float", nullable: false),
                    MaxExtensionMeters = table.Column<double>(type: "float", nullable: false),
                    MaxVelocityKmh = table.Column<double>(type: "float", nullable: false),
                    DeepestKneeAngleDeg = table.Column<double>(type: "float", nullable: false),
                    AnalyzedVideoUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DrillAnalysis", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DrillAnalysis");
        }
    }
}
