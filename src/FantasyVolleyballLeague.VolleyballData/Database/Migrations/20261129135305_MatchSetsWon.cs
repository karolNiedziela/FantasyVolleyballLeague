using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FantasyVolleyballLeague.VolleyballData.Database.Migrations
{
    /// <inheritdoc />
    public partial class MatchSetsWon : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AwaySetsWon",
                table: "Match",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "HomeSetsWon",
                table: "Match",
                type: "integer",
                nullable: true);

            migrationBuilder.Sql("""
                UPDATE "Match" m
                SET "HomeSetsWon" = s.home, "AwaySetsWon" = s.away
                FROM (
                    SELECT "MatchId",
                           count(*) FILTER (WHERE "HomeScore" > "AwayScore") AS home,
                           count(*) FILTER (WHERE "AwayScore" > "HomeScore") AS away
                    FROM "SetScore"
                    GROUP BY "MatchId") s
                WHERE s."MatchId" = m."Id";
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AwaySetsWon",
                table: "Match");

            migrationBuilder.DropColumn(
                name: "HomeSetsWon",
                table: "Match");
        }
    }
}
