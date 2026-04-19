using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SportsInDAL.Migrations
{
    /// <inheritdoc />
    public partial class AddCurrentClubToPlayerAndCoachTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
//            migrationBuilder.DropForeignKey(
//                name: "FK_DribblingDrillAnalysis_AspNetUsers_UserId",
//                table: "DribblingDrillAnalysis");

//            migrationBuilder.DropForeignKey(
//                name: "FK_DrillAnalysis_AspNetUsers_UserId",
//                table: "DrillAnalysis");

//            migrationBuilder.DropForeignKey(
//                name: "FK_PlayerDrillAnalyses_AspNetUsers_UserId",
//                table: "PlayerDrillAnalyses");

//            migrationBuilder.RenameColumn(
//                name: "Requirements",
//                table: "Opportunities",
//                newName: "MatchCriteria_TargetUserType");

//            migrationBuilder.AddColumn<int>(
//                name: "VideoAnalysisUsedThisMonth",
//                table: "UserSubscriptions",
//                type: "int",
//                nullable: false,
//                defaultValue: 0);

           migrationBuilder.AddColumn<string>(
                name: "CurrentClubName",
                table: "Players",
                type: "nvarchar(max)",
                nullable: true);

//            migrationBuilder.AlterColumn<string>(
//                name: "UserId",
//                table: "PlayerDrillAnalyses",
//                type: "nvarchar(450)",
//                nullable: true,
//                oldClrType: typeof(string),
//                oldType: "nvarchar(450)");

//            migrationBuilder.AlterColumn<string>(
//                name: "OriginalVideoUrl",
//                table: "PlayerDrillAnalyses",
//                type: "nvarchar(max)",
//                nullable: true,
//                oldClrType: typeof(string),
//                oldType: "nvarchar(max)");

//            migrationBuilder.AlterColumn<string>(
//                name: "AnalyzedVideoUrl",
//                table: "PlayerDrillAnalyses",
//                type: "nvarchar(max)",
//                nullable: true,
//                oldClrType: typeof(string),
//                oldType: "nvarchar(max)");

//            migrationBuilder.AlterColumn<Guid>(
//                name: "Id",
//                table: "PlayerDrillAnalyses",
//                type: "uniqueidentifier",
//                nullable: false,
//                oldClrType: typeof(int),
//                oldType: "int")
//                .OldAnnotation("SqlServer:Identity", "1, 1");

//            migrationBuilder.AddColumn<string>(
//                name: "CreatedByUserId",
//                table: "PlayerDrillAnalyses",
//                type: "nvarchar(450)",
//                nullable: true);

//            migrationBuilder.AddColumn<DateTime>(
//                name: "DeletedAt",
//                table: "PlayerDrillAnalyses",
//                type: "datetime2",
//                nullable: true);

//            migrationBuilder.AddColumn<bool>(
//                name: "IsDeleted",
//                table: "PlayerDrillAnalyses",
//                type: "bit",
//                nullable: false,
//                defaultValue: false);

//            migrationBuilder.AddColumn<bool>(
//                name: "IsPaid",
//                table: "PlayerDrillAnalyses",
//                type: "bit",
//                nullable: false,
//                defaultValue: false);

//            migrationBuilder.AddColumn<string>(
//                name: "AdditionalNotes",
//                table: "Opportunities",
//                type: "nvarchar(max)",
//                nullable: true);

//            migrationBuilder.AddColumn<int>(
//                name: "MatchCriteria_MaxAge",
//                table: "Opportunities",
//                type: "int",
//                nullable: true);

//            migrationBuilder.AddColumn<double>(
//                name: "MatchCriteria_MaxHeight",
//                table: "Opportunities",
//                type: "float",
//                nullable: true);

//            migrationBuilder.AddColumn<double>(
//                name: "MatchCriteria_MaxWeight",
//                table: "Opportunities",
//                type: "float",
//                nullable: true);

//            migrationBuilder.AddColumn<int>(
//                name: "MatchCriteria_MinAge",
//                table: "Opportunities",
//                type: "int",
//                nullable: true);

//            migrationBuilder.AddColumn<int>(
//                name: "MatchCriteria_MinExperienceYears",
//                table: "Opportunities",
//                type: "int",
//                nullable: true);

//            migrationBuilder.AddColumn<double>(
//                name: "MatchCriteria_MinHeight",
//                table: "Opportunities",
//                type: "float",
//                nullable: true);

//            migrationBuilder.AddColumn<double>(
//                name: "MatchCriteria_MinWeight",
//                table: "Opportunities",
//                type: "float",
//                nullable: true);

//            migrationBuilder.AddColumn<string>(
//                name: "MatchCriteria_PreferredClubExperience",
//                table: "Opportunities",
//                type: "nvarchar(max)",
//                nullable: true);

//            migrationBuilder.AddColumn<string>(
//                name: "MatchCriteria_RequiredCertifications",
//                table: "Opportunities",
//                type: "nvarchar(max)",
//                nullable: true);

//            migrationBuilder.AddColumn<int>(
//                name: "MatchCriteria_TargetGender",
//                table: "Opportunities",
//                type: "int",
//                nullable: true);

//            migrationBuilder.AddColumn<string>(
//                name: "MatchCriteria_TargetLocation",
//                table: "Opportunities",
//                type: "nvarchar(max)",
//                nullable: true);

//            migrationBuilder.AddColumn<string>(
//                name: "MatchCriteria_TargetPosition",
//                table: "Opportunities",
//                type: "nvarchar(max)",
//                nullable: true);

//            migrationBuilder.AddColumn<string>(
//                name: "MatchCriteria_TargetSpecialization",
//                table: "Opportunities",
//                type: "nvarchar(max)",
//                nullable: true);

//            migrationBuilder.AlterColumn<string>(
//                name: "UserId",
//                table: "DrillAnalysis",
//                type: "nvarchar(450)",
//                nullable: true,
//                oldClrType: typeof(string),
//                oldType: "nvarchar(450)");

//            migrationBuilder.AlterColumn<string>(
//                name: "OriginalVideoUrl",
//                table: "DrillAnalysis",
//                type: "nvarchar(max)",
//                nullable: true,
//                oldClrType: typeof(string),
//                oldType: "nvarchar(max)");

//            migrationBuilder.AlterColumn<DateTime>(
//                name: "CreatedAt",
//                table: "DrillAnalysis",
//                type: "datetime2",
//                nullable: false,
//                defaultValueSql: "GETUTCDATE()",
//                oldClrType: typeof(DateTime),
//                oldType: "datetime2");

//            migrationBuilder.AlterColumn<string>(
//                name: "AnalyzedVideoUrl",
//                table: "DrillAnalysis",
//                type: "nvarchar(max)",
//                nullable: true,
//                oldClrType: typeof(string),
//                oldType: "nvarchar(max)");

//            migrationBuilder.AlterColumn<Guid>(
//                name: "Id",
//                table: "DrillAnalysis",
//                type: "uniqueidentifier",
//                nullable: false,
//                oldClrType: typeof(int),
//                oldType: "int")
//                .OldAnnotation("SqlServer:Identity", "1, 1");

//            migrationBuilder.AddColumn<string>(
//                name: "CreatedByUserId",
//                table: "DrillAnalysis",
//                type: "nvarchar(450)",
//                nullable: true);

//            migrationBuilder.AddColumn<DateTime>(
//                name: "DeletedAt",
//                table: "DrillAnalysis",
//                type: "datetime2",
//                nullable: true);

//            migrationBuilder.AddColumn<bool>(
//                name: "IsDeleted",
//                table: "DrillAnalysis",
//                type: "bit",
//                nullable: false,
//                defaultValue: false);

//            migrationBuilder.AddColumn<bool>(
//                name: "IsPaid",
//                table: "DrillAnalysis",
//                type: "bit",
//                nullable: false,
//                defaultValue: false);

//            migrationBuilder.AlterColumn<string>(
//                name: "UserId",
//                table: "DribblingDrillAnalysis",
//                type: "nvarchar(450)",
//                nullable: true,
//                oldClrType: typeof(string),
//                oldType: "nvarchar(450)");

//            migrationBuilder.AlterColumn<string>(
//                name: "OriginalVideoUrl",
//                table: "DribblingDrillAnalysis",
//                type: "nvarchar(max)",
//                nullable: true,
//                oldClrType: typeof(string),
//                oldType: "nvarchar(max)");

//            migrationBuilder.AlterColumn<string>(
//                name: "AnalyzedVideoUrl",
//                table: "DribblingDrillAnalysis",
//                type: "nvarchar(max)",
//                nullable: true,
//                oldClrType: typeof(string),
//                oldType: "nvarchar(max)");

//            migrationBuilder.AlterColumn<Guid>(
//                name: "Id",
//                table: "DribblingDrillAnalysis",
//                type: "uniqueidentifier",
//                nullable: false,
//                oldClrType: typeof(int),
//                oldType: "int")
//                .OldAnnotation("SqlServer:Identity", "1, 1");

//            migrationBuilder.AddColumn<string>(
//                name: "CreatedByUserId",
//                table: "DribblingDrillAnalysis",
//                type: "nvarchar(450)",
//                nullable: true);

//            migrationBuilder.AddColumn<DateTime>(
//                name: "DeletedAt",
//                table: "DribblingDrillAnalysis",
//                type: "datetime2",
//                nullable: true);

//            migrationBuilder.AddColumn<bool>(
//                name: "IsDeleted",
//                table: "DribblingDrillAnalysis",
//                type: "bit",
//                nullable: false,
//                defaultValue: false);

//            migrationBuilder.AddColumn<bool>(
//                name: "IsPaid",
//                table: "DribblingDrillAnalysis",
//                type: "bit",
//                nullable: false,
//                defaultValue: false);

          migrationBuilder.AddColumn<string>(
                name: "CurrentClubName",
                table: "Coaches",
                type: "nvarchar(max)",
                nullable: true);

//            migrationBuilder.AddColumn<DateTime>(
//                name: "CreatedAt",
//                table: "AspNetUsers",
//                type: "datetime2",
//                nullable: false,
//                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

//            migrationBuilder.AddColumn<bool>(
//                name: "IsBanned",
//                table: "AspNetUsers",
//                type: "bit",
//                nullable: false,
//                defaultValue: false);

//            migrationBuilder.AddColumn<bool>(
//                name: "IsVerified",
//                table: "AspNetUsers",
//                type: "bit",
//                nullable: false,
//                defaultValue: false);

//            migrationBuilder.CreateTable(
//                name: "MatchAnalyses",
//                columns: table => new
//                {
//                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
//                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
//                    CreatedByUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
//                    OriginalVideoUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
//                    AnalyzedVideoUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
//                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
//                    Team1Possession = table.Column<double>(type: "float", nullable: false),
//                    Team2Possession = table.Column<double>(type: "float", nullable: false),
//                    Team1DistanceCoveredKm = table.Column<double>(type: "float", nullable: false),
//                    Team1TopSpeedKmh = table.Column<double>(type: "float", nullable: false),
//                    Team2DistanceCoveredKm = table.Column<double>(type: "float", nullable: false),
//                    Team2TopSpeedKmh = table.Column<double>(type: "float", nullable: false),
//                    TopSprintSpeed = table.Column<double>(type: "float", nullable: false),
//                    TotalFrames = table.Column<int>(type: "int", nullable: false),
//                    IsPaid = table.Column<bool>(type: "bit", nullable: false),
//                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
//                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
//                },
//                constraints: table =>
//                {
//                    table.PrimaryKey("PK_MatchAnalyses", x => x.Id);
//                    table.ForeignKey(
//                        name: "FK_MatchAnalyses_AspNetUsers_CreatedByUserId",
//                        column: x => x.CreatedByUserId,
//                        principalTable: "AspNetUsers",
//                        principalColumn: "Id",
//                        onDelete: ReferentialAction.Restrict);
//                    table.ForeignKey(
//                        name: "FK_MatchAnalyses_AspNetUsers_UserId",
//                        column: x => x.UserId,
//                        principalTable: "AspNetUsers",
//                        principalColumn: "Id",
//                        onDelete: ReferentialAction.Restrict);
//                });

//            migrationBuilder.CreateIndex(
//                name: "IX_PlayerDrillAnalyses_CreatedByUserId",
//                table: "PlayerDrillAnalyses",
//                column: "CreatedByUserId");

//            migrationBuilder.CreateIndex(
//                name: "IX_DrillAnalysis_CreatedByUserId",
//                table: "DrillAnalysis",
//                column: "CreatedByUserId");

//            migrationBuilder.CreateIndex(
//                name: "IX_DribblingDrillAnalysis_CreatedByUserId",
//                table: "DribblingDrillAnalysis",
//                column: "CreatedByUserId");

//            migrationBuilder.CreateIndex(
//                name: "IX_MatchAnalyses_CreatedByUserId",
//                table: "MatchAnalyses",
//                column: "CreatedByUserId");

//            migrationBuilder.CreateIndex(
//                name: "IX_MatchAnalyses_UserId",
//                table: "MatchAnalyses",
//                column: "UserId");

//            migrationBuilder.AddForeignKey(
//                name: "FK_DribblingDrillAnalysis_AspNetUsers_CreatedByUserId",
//                table: "DribblingDrillAnalysis",
//                column: "CreatedByUserId",
//                principalTable: "AspNetUsers",
//                principalColumn: "Id",
//                onDelete: ReferentialAction.Restrict);

//            migrationBuilder.AddForeignKey(
//                name: "FK_DribblingDrillAnalysis_AspNetUsers_UserId",
//                table: "DribblingDrillAnalysis",
//                column: "UserId",
//                principalTable: "AspNetUsers",
//                principalColumn: "Id",
//                onDelete: ReferentialAction.Restrict);

//            migrationBuilder.AddForeignKey(
//                name: "FK_DrillAnalysis_AspNetUsers_CreatedByUserId",
//                table: "DrillAnalysis",
//                column: "CreatedByUserId",
//                principalTable: "AspNetUsers",
//                principalColumn: "Id",
//                onDelete: ReferentialAction.Restrict);

//            migrationBuilder.AddForeignKey(
//                name: "FK_DrillAnalysis_AspNetUsers_UserId",
//                table: "DrillAnalysis",
//                column: "UserId",
//                principalTable: "AspNetUsers",
//                principalColumn: "Id",
//                onDelete: ReferentialAction.Restrict);

//            migrationBuilder.AddForeignKey(
//                name: "FK_PlayerDrillAnalyses_AspNetUsers_CreatedByUserId",
//                table: "PlayerDrillAnalyses",
//                column: "CreatedByUserId",
//                principalTable: "AspNetUsers",
//                principalColumn: "Id",
//                onDelete: ReferentialAction.Restrict);

//            migrationBuilder.AddForeignKey(
//                name: "FK_PlayerDrillAnalyses_AspNetUsers_UserId",
//                table: "PlayerDrillAnalyses",
//                column: "UserId",
//                principalTable: "AspNetUsers",
//                principalColumn: "Id",
//                onDelete: ReferentialAction.Restrict);
        }

       /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
//            migrationBuilder.DropForeignKey(
//                name: "FK_DribblingDrillAnalysis_AspNetUsers_CreatedByUserId",
//                table: "DribblingDrillAnalysis");

//            migrationBuilder.DropForeignKey(
//                name: "FK_DribblingDrillAnalysis_AspNetUsers_UserId",
//                table: "DribblingDrillAnalysis");

//            migrationBuilder.DropForeignKey(
//                name: "FK_DrillAnalysis_AspNetUsers_CreatedByUserId",
//                table: "DrillAnalysis");

//            migrationBuilder.DropForeignKey(
//                name: "FK_DrillAnalysis_AspNetUsers_UserId",
//                table: "DrillAnalysis");

//            migrationBuilder.DropForeignKey(
//                name: "FK_PlayerDrillAnalyses_AspNetUsers_CreatedByUserId",
//                table: "PlayerDrillAnalyses");

//            migrationBuilder.DropForeignKey(
//                name: "FK_PlayerDrillAnalyses_AspNetUsers_UserId",
//                table: "PlayerDrillAnalyses");

//            migrationBuilder.DropTable(
//                name: "MatchAnalyses");

//            migrationBuilder.DropIndex(
//                name: "IX_PlayerDrillAnalyses_CreatedByUserId",
//                table: "PlayerDrillAnalyses");

//            migrationBuilder.DropIndex(
//                name: "IX_DrillAnalysis_CreatedByUserId",
//                table: "DrillAnalysis");

//            migrationBuilder.DropIndex(
//                name: "IX_DribblingDrillAnalysis_CreatedByUserId",
//                table: "DribblingDrillAnalysis");

//            migrationBuilder.DropColumn(
//                name: "VideoAnalysisUsedThisMonth",
//                table: "UserSubscriptions");

            migrationBuilder.DropColumn(
                name: "CurrentClubName",
                table: "Players");

//            migrationBuilder.DropColumn(
//                name: "CreatedByUserId",
//                table: "PlayerDrillAnalyses");

//            migrationBuilder.DropColumn(
//                name: "DeletedAt",
//                table: "PlayerDrillAnalyses");

//            migrationBuilder.DropColumn(
//                name: "IsDeleted",
//                table: "PlayerDrillAnalyses");

//            migrationBuilder.DropColumn(
//                name: "IsPaid",
//                table: "PlayerDrillAnalyses");

//            migrationBuilder.DropColumn(
//                name: "AdditionalNotes",
//                table: "Opportunities");

//            migrationBuilder.DropColumn(
//                name: "MatchCriteria_MaxAge",
//                table: "Opportunities");

//            migrationBuilder.DropColumn(
//                name: "MatchCriteria_MaxHeight",
//                table: "Opportunities");

//            migrationBuilder.DropColumn(
//                name: "MatchCriteria_MaxWeight",
//                table: "Opportunities");

//            migrationBuilder.DropColumn(
//                name: "MatchCriteria_MinAge",
//                table: "Opportunities");

//            migrationBuilder.DropColumn(
//                name: "MatchCriteria_MinExperienceYears",
//                table: "Opportunities");

//            migrationBuilder.DropColumn(
//                name: "MatchCriteria_MinHeight",
//                table: "Opportunities");

//            migrationBuilder.DropColumn(
//                name: "MatchCriteria_MinWeight",
//                table: "Opportunities");

//            migrationBuilder.DropColumn(
//                name: "MatchCriteria_PreferredClubExperience",
//                table: "Opportunities");

//            migrationBuilder.DropColumn(
//                name: "MatchCriteria_RequiredCertifications",
//                table: "Opportunities");

//            migrationBuilder.DropColumn(
//                name: "MatchCriteria_TargetGender",
//                table: "Opportunities");

//            migrationBuilder.DropColumn(
//                name: "MatchCriteria_TargetLocation",
//                table: "Opportunities");

//            migrationBuilder.DropColumn(
//                name: "MatchCriteria_TargetPosition",
//                table: "Opportunities");

//            migrationBuilder.DropColumn(
//                name: "MatchCriteria_TargetSpecialization",
//                table: "Opportunities");

//            migrationBuilder.DropColumn(
//                name: "CreatedByUserId",
//                table: "DrillAnalysis");

//            migrationBuilder.DropColumn(
//                name: "DeletedAt",
//                table: "DrillAnalysis");

//            migrationBuilder.DropColumn(
//                name: "IsDeleted",
//                table: "DrillAnalysis");

//            migrationBuilder.DropColumn(
//                name: "IsPaid",
//                table: "DrillAnalysis");

//            migrationBuilder.DropColumn(
//                name: "CreatedByUserId",
//                table: "DribblingDrillAnalysis");

//            migrationBuilder.DropColumn(
//                name: "DeletedAt",
//                table: "DribblingDrillAnalysis");

//            migrationBuilder.DropColumn(
//                name: "IsDeleted",
//                table: "DribblingDrillAnalysis");

//            migrationBuilder.DropColumn(
//                name: "IsPaid",
//                table: "DribblingDrillAnalysis");

            migrationBuilder.DropColumn(
                name: "CurrentClubName",
                table: "Coaches");

//            migrationBuilder.DropColumn(
//                name: "CreatedAt",
//                table: "AspNetUsers");

//            migrationBuilder.DropColumn(
//                name: "IsBanned",
//                table: "AspNetUsers");

//            migrationBuilder.DropColumn(
//                name: "IsVerified",
//                table: "AspNetUsers");

//            migrationBuilder.RenameColumn(
//                name: "MatchCriteria_TargetUserType",
//                table: "Opportunities",
//                newName: "Requirements");

//            migrationBuilder.AlterColumn<string>(
//                name: "UserId",
//                table: "PlayerDrillAnalyses",
//                type: "nvarchar(450)",
//                nullable: false,
//                defaultValue: "",
//                oldClrType: typeof(string),
//                oldType: "nvarchar(450)",
//                oldNullable: true);

//            migrationBuilder.AlterColumn<string>(
//                name: "OriginalVideoUrl",
//                table: "PlayerDrillAnalyses",
//                type: "nvarchar(max)",
//                nullable: false,
//                defaultValue: "",
//                oldClrType: typeof(string),
//                oldType: "nvarchar(max)",
//                oldNullable: true);

//            migrationBuilder.AlterColumn<string>(
//                name: "AnalyzedVideoUrl",
//                table: "PlayerDrillAnalyses",
//                type: "nvarchar(max)",
//                nullable: false,
//                defaultValue: "",
//                oldClrType: typeof(string),
//                oldType: "nvarchar(max)",
//                oldNullable: true);

//            migrationBuilder.AlterColumn<int>(
//                name: "Id",
//                table: "PlayerDrillAnalyses",
//                type: "int",
//                nullable: false,
//                oldClrType: typeof(Guid),
//                oldType: "uniqueidentifier")
//                .Annotation("SqlServer:Identity", "1, 1");

//            migrationBuilder.AlterColumn<string>(
//                name: "UserId",
//                table: "DrillAnalysis",
//                type: "nvarchar(450)",
//                nullable: false,
//                defaultValue: "",
//                oldClrType: typeof(string),
//                oldType: "nvarchar(450)",
//                oldNullable: true);

//            migrationBuilder.AlterColumn<string>(
//                name: "OriginalVideoUrl",
//                table: "DrillAnalysis",
//                type: "nvarchar(max)",
//                nullable: false,
//                defaultValue: "",
//                oldClrType: typeof(string),
//                oldType: "nvarchar(max)",
//                oldNullable: true);

//            migrationBuilder.AlterColumn<DateTime>(
//                name: "CreatedAt",
//                table: "DrillAnalysis",
//                type: "datetime2",
//                nullable: false,
//                oldClrType: typeof(DateTime),
//                oldType: "datetime2",
//                oldDefaultValueSql: "GETUTCDATE()");

//            migrationBuilder.AlterColumn<string>(
//                name: "AnalyzedVideoUrl",
//                table: "DrillAnalysis",
//                type: "nvarchar(max)",
//                nullable: false,
//                defaultValue: "",
//                oldClrType: typeof(string),
//                oldType: "nvarchar(max)",
//                oldNullable: true);

//            migrationBuilder.AlterColumn<int>(
//                name: "Id",
//                table: "DrillAnalysis",
//                type: "int",
//                nullable: false,
//                oldClrType: typeof(Guid),
//                oldType: "uniqueidentifier")
//                .Annotation("SqlServer:Identity", "1, 1");

//            migrationBuilder.AlterColumn<string>(
//                name: "UserId",
//                table: "DribblingDrillAnalysis",
//                type: "nvarchar(450)",
//                nullable: false,
//                defaultValue: "",
//                oldClrType: typeof(string),
//                oldType: "nvarchar(450)",
//                oldNullable: true);

//            migrationBuilder.AlterColumn<string>(
//                name: "OriginalVideoUrl",
//                table: "DribblingDrillAnalysis",
//                type: "nvarchar(max)",
//                nullable: false,
//                defaultValue: "",
//                oldClrType: typeof(string),
//                oldType: "nvarchar(max)",
//                oldNullable: true);

//            migrationBuilder.AlterColumn<string>(
//                name: "AnalyzedVideoUrl",
//                table: "DribblingDrillAnalysis",
//                type: "nvarchar(max)",
//                nullable: false,
//                defaultValue: "",
//                oldClrType: typeof(string),
//                oldType: "nvarchar(max)",
//                oldNullable: true);

//            migrationBuilder.AlterColumn<int>(
//                name: "Id",
//                table: "DribblingDrillAnalysis",
//                type: "int",
//                nullable: false,
//                oldClrType: typeof(Guid),
//                oldType: "uniqueidentifier")
//                .Annotation("SqlServer:Identity", "1, 1");

//            migrationBuilder.AddForeignKey(
//                name: "FK_DribblingDrillAnalysis_AspNetUsers_UserId",
//                table: "DribblingDrillAnalysis",
//                column: "UserId",
//                principalTable: "AspNetUsers",
//                principalColumn: "Id",
//                onDelete: ReferentialAction.Cascade);

//            migrationBuilder.AddForeignKey(
//                name: "FK_DrillAnalysis_AspNetUsers_UserId",
//                table: "DrillAnalysis",
//                column: "UserId",
//                principalTable: "AspNetUsers",
//                principalColumn: "Id",
//                onDelete: ReferentialAction.Cascade);

//            migrationBuilder.AddForeignKey(
//                name: "FK_PlayerDrillAnalyses_AspNetUsers_UserId",
//                table: "PlayerDrillAnalyses",
//                column: "UserId",
//                principalTable: "AspNetUsers",
//                principalColumn: "Id",
//                onDelete: ReferentialAction.Cascade);
      }
    }
}
