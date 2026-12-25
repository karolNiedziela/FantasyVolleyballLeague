using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FantasyVolleyballLeague.VolleyballData.Database.Migrations
{
    /// <inheritdoc />
    public partial class AttackSuccessPercent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "AttackEfficiencyPercent",
                table: "PlayerMatchStatistics",
                newName: "AttackSuccessPercent");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "AttackSuccessPercent",
                table: "PlayerMatchStatistics",
                newName: "AttackEfficiencyPercent");
        }
    }
}
