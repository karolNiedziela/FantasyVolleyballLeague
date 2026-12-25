using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FantasyVolleyballLeague.VolleyballData.Database.Migrations;

/// <inheritdoc />
public partial class MatchAwards : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Award",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false),
                Code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Award", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "LeagueAward",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "uuidv7()"),
                LeagueId = table.Column<Guid>(type: "uuid", nullable: false),
                AwardId = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_LeagueAward", x => x.Id);
                table.ForeignKey(
                    name: "FK_LeagueAward_Award_AwardId",
                    column: x => x.AwardId,
                    principalTable: "Award",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_LeagueAward_League_LeagueId",
                    column: x => x.LeagueId,
                    principalTable: "League",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "MatchAward",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "uuidv7()"),
                MatchId = table.Column<Guid>(type: "uuid", nullable: false),
                AwardId = table.Column<int>(type: "integer", nullable: false),
                PlayerId = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MatchAward", x => x.Id);
                table.ForeignKey(
                    name: "FK_MatchAward_Award_AwardId",
                    column: x => x.AwardId,
                    principalTable: "Award",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_MatchAward_Match_MatchId",
                    column: x => x.MatchId,
                    principalTable: "Match",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_MatchAward_Player_PlayerId",
                    column: x => x.PlayerId,
                    principalTable: "Player",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "MatchAwardServe",
            columns: table => new
            {
                MatchAwardId = table.Column<Guid>(type: "uuid", nullable: false),
                SpeedKmh = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MatchAwardServe", x => x.MatchAwardId);
                table.ForeignKey(
                    name: "FK_MatchAwardServe_MatchAward_MatchAwardId",
                    column: x => x.MatchAwardId,
                    principalTable: "MatchAward",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.InsertData(
            table: "Award",
            columns: new[] { "Id", "Code", "Name" },
            values: new object[] { 1, "red_bull_super_ace", "Red Bull Super As" });

        migrationBuilder.CreateIndex(
            name: "IX_Award_Code",
            table: "Award",
            column: "Code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_LeagueAward_AwardId",
            table: "LeagueAward",
            column: "AwardId");

        migrationBuilder.CreateIndex(
            name: "IX_LeagueAward_LeagueId_AwardId",
            table: "LeagueAward",
            columns: new[] { "LeagueId", "AwardId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_MatchAward_AwardId",
            table: "MatchAward",
            column: "AwardId");

        migrationBuilder.CreateIndex(
            name: "IX_MatchAward_MatchId_AwardId_PlayerId",
            table: "MatchAward",
            columns: new[] { "MatchId", "AwardId", "PlayerId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_MatchAward_PlayerId",
            table: "MatchAward",
            column: "PlayerId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "LeagueAward");

        migrationBuilder.DropTable(
            name: "MatchAwardServe");

        migrationBuilder.DropTable(
            name: "MatchAward");

        migrationBuilder.DropTable(
            name: "Award");
    }
}
