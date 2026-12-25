using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FantasyVolleyballLeague.VolleyballData.Database.Migrations
{
    /// <inheritdoc />
    public partial class ReceptionCounts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ReceptionPerfectCount",
                table: "PlayerMatchStatistics",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ReceptionPositiveCount",
                table: "PlayerMatchStatistics",
                type: "integer",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ReceptionPerfectCount",
                table: "PlayerMatchStatistics");

            migrationBuilder.DropColumn(
                name: "ReceptionPositiveCount",
                table: "PlayerMatchStatistics");
        }
    }
}
