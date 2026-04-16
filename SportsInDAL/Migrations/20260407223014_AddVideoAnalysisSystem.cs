using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SportsInDAL.Migrations
{
    /// <inheritdoc />
    public partial class AddVideoAnalysisSystem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DribblingDrillAnalysis_AspNetUsers_UserId",
                table: "DribblingDrillAnalysis");

            migrationBuilder.DropForeignKey(
                name: "FK_DrillAnalysis_AspNetUsers_UserId",
                table: "DrillAnalysis");

            migrationBuilder.DropForeignKey(
                name: "FK_PlayerDrillAnalyses_AspNetUsers_UserId",
                table: "PlayerDrillAnalyses");

            migrationBuilder.AddColumn<int>(
                name: "VideoAnalysisUsedThisMonth",
                table: "UserSubscriptions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            // PlayerDrillAnalyses
            migrationBuilder.DropPrimaryKey("PK_PlayerDrillAnalyses", "PlayerDrillAnalyses");
            migrationBuilder.DropColumn("Id", "PlayerDrillAnalyses");
            migrationBuilder.AddColumn<Guid>(
                name: "Id",
                table: "PlayerDrillAnalyses",
                type: "uniqueidentifier",
                nullable: false);
            migrationBuilder.AddPrimaryKey("PK_PlayerDrillAnalyses", "PlayerDrillAnalyses", "Id");

            // DrillAnalysis
            migrationBuilder.DropPrimaryKey("PK_DrillAnalysis", "DrillAnalysis");
            migrationBuilder.DropColumn("Id", "DrillAnalysis");
            migrationBuilder.AddColumn<Guid>(
                name: "Id",
                table: "DrillAnalysis",
                type: "uniqueidentifier",
                nullable: false);
            migrationBuilder.AddPrimaryKey("PK_DrillAnalysis", "DrillAnalysis", "Id");

            // DribblingDrillAnalysis
            migrationBuilder.DropPrimaryKey("PK_DribblingDrillAnalysis", "DribblingDrillAnalysis");
            migrationBuilder.DropColumn("Id", "DribblingDrillAnalysis");
            migrationBuilder.AddColumn<Guid>(
                name: "Id",
                table: "DribblingDrillAnalysis",
                type: "uniqueidentifier",
                nullable: false);
            migrationBuilder.AddPrimaryKey("PK_DribblingDrillAnalysis", "DribblingDrillAnalysis", "Id");

            migrationBuilder.AddColumn<string>(
                name: "CreatedByUserId",
                table: "PlayerDrillAnalyses",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "PlayerDrillAnalyses",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "PlayerDrillAnalyses",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsPaid",
                table: "PlayerDrillAnalyses",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "DrillAnalysis",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETUTCDATE()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");



            migrationBuilder.AddColumn<string>(
                name: "CreatedByUserId",
                table: "DrillAnalysis",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "DrillAnalysis",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "DrillAnalysis",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsPaid",
                table: "DrillAnalysis",
                type: "bit",
                nullable: false,
                defaultValue: false);



            migrationBuilder.AddColumn<string>(
                name: "CreatedByUserId",
                table: "DribblingDrillAnalysis",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "DribblingDrillAnalysis",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "DribblingDrillAnalysis",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsPaid",
                table: "DribblingDrillAnalysis",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "MatchAnalyses",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    OriginalVideoUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AnalyzedVideoUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Team1Possession = table.Column<double>(type: "float", nullable: false),
                    Team2Possession = table.Column<double>(type: "float", nullable: false),
                    Team1DistanceCoveredKm = table.Column<double>(type: "float", nullable: false),
                    Team1TopSpeedKmh = table.Column<double>(type: "float", nullable: false),
                    Team2DistanceCoveredKm = table.Column<double>(type: "float", nullable: false),
                    Team2TopSpeedKmh = table.Column<double>(type: "float", nullable: false),
                    TopSprintSpeed = table.Column<double>(type: "float", nullable: false),
                    TotalFrames = table.Column<int>(type: "int", nullable: false),
                    IsPaid = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MatchAnalyses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MatchAnalyses_AspNetUsers_CreatedByUserId",
                        column: x => x.CreatedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MatchAnalyses_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PlayerDrillAnalyses_CreatedByUserId",
                table: "PlayerDrillAnalyses",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_DrillAnalysis_CreatedByUserId",
                table: "DrillAnalysis",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_DribblingDrillAnalysis_CreatedByUserId",
                table: "DribblingDrillAnalysis",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_MatchAnalyses_CreatedByUserId",
                table: "MatchAnalyses",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_MatchAnalyses_UserId",
                table: "MatchAnalyses",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_DribblingDrillAnalysis_AspNetUsers_CreatedByUserId",
                table: "DribblingDrillAnalysis",
                column: "CreatedByUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DribblingDrillAnalysis_AspNetUsers_UserId",
                table: "DribblingDrillAnalysis",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DrillAnalysis_AspNetUsers_CreatedByUserId",
                table: "DrillAnalysis",
                column: "CreatedByUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DrillAnalysis_AspNetUsers_UserId",
                table: "DrillAnalysis",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PlayerDrillAnalyses_AspNetUsers_CreatedByUserId",
                table: "PlayerDrillAnalyses",
                column: "CreatedByUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PlayerDrillAnalyses_AspNetUsers_UserId",
                table: "PlayerDrillAnalyses",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DribblingDrillAnalysis_AspNetUsers_CreatedByUserId",
                table: "DribblingDrillAnalysis");

            migrationBuilder.DropForeignKey(
                name: "FK_DribblingDrillAnalysis_AspNetUsers_UserId",
                table: "DribblingDrillAnalysis");

            migrationBuilder.DropForeignKey(
                name: "FK_DrillAnalysis_AspNetUsers_CreatedByUserId",
                table: "DrillAnalysis");

            migrationBuilder.DropForeignKey(
                name: "FK_DrillAnalysis_AspNetUsers_UserId",
                table: "DrillAnalysis");

            migrationBuilder.DropForeignKey(
                name: "FK_PlayerDrillAnalyses_AspNetUsers_CreatedByUserId",
                table: "PlayerDrillAnalyses");

            migrationBuilder.DropForeignKey(
                name: "FK_PlayerDrillAnalyses_AspNetUsers_UserId",
                table: "PlayerDrillAnalyses");

            migrationBuilder.DropTable(
                name: "MatchAnalyses");

            migrationBuilder.DropIndex(
                name: "IX_PlayerDrillAnalyses_CreatedByUserId",
                table: "PlayerDrillAnalyses");

            migrationBuilder.DropIndex(
                name: "IX_DrillAnalysis_CreatedByUserId",
                table: "DrillAnalysis");

            migrationBuilder.DropIndex(
                name: "IX_DribblingDrillAnalysis_CreatedByUserId",
                table: "DribblingDrillAnalysis");

            migrationBuilder.DropColumn(
                name: "VideoAnalysisUsedThisMonth",
                table: "UserSubscriptions");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "PlayerDrillAnalyses");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "PlayerDrillAnalyses");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "PlayerDrillAnalyses");

            migrationBuilder.DropColumn(
                name: "IsPaid",
                table: "PlayerDrillAnalyses");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "DrillAnalysis");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "DrillAnalysis");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "DrillAnalysis");

            migrationBuilder.DropColumn(
                name: "IsPaid",
                table: "DrillAnalysis");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "DribblingDrillAnalysis");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "DribblingDrillAnalysis");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "DribblingDrillAnalysis");

            migrationBuilder.DropColumn(
                name: "IsPaid",
                table: "DribblingDrillAnalysis");

            // --- (Reverting IDs to int Identity) ---

            // PlayerDrillAnalyses
            migrationBuilder.DropPrimaryKey("PK_PlayerDrillAnalyses", "PlayerDrillAnalyses");
            migrationBuilder.DropColumn("Id", "PlayerDrillAnalyses");
            migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "PlayerDrillAnalyses",
                type: "int",
                nullable: false)
                .Annotation("SqlServer:Identity", "1, 1");
            migrationBuilder.AddPrimaryKey("PK_PlayerDrillAnalyses", "PlayerDrillAnalyses", "Id");

            // DrillAnalysis
            migrationBuilder.DropPrimaryKey("PK_DrillAnalysis", "DrillAnalysis");
            migrationBuilder.DropColumn("Id", "DrillAnalysis");
            migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "DrillAnalysis",
                type: "int",
                nullable: false)
                .Annotation("SqlServer:Identity", "1, 1");
            migrationBuilder.AddPrimaryKey("PK_DrillAnalysis", "DrillAnalysis", "Id");

            // DribblingDrillAnalysis
            migrationBuilder.DropPrimaryKey("PK_DribblingDrillAnalysis", "DribblingDrillAnalysis");
            migrationBuilder.DropColumn("Id", "DribblingDrillAnalysis");
            migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "DribblingDrillAnalysis",
                type: "int",
                nullable: false)
                .Annotation("SqlServer:Identity", "1, 1");
            migrationBuilder.AddPrimaryKey("PK_DribblingDrillAnalysis", "DribblingDrillAnalysis", "Id");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "DrillAnalysis",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValueSql: "GETUTCDATE()");





            migrationBuilder.AddForeignKey(
                name: "FK_DribblingDrillAnalysis_AspNetUsers_UserId",
                table: "DribblingDrillAnalysis",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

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
    }
}
