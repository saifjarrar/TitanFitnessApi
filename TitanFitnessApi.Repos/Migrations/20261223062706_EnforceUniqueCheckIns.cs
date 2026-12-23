using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TitanFitnessApi.Migrations
{
    /// <inheritdoc />
    public partial class EnforceUniqueCheckIns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CheckIns_MemberId",
                table: "CheckIns");

            migrationBuilder.CreateIndex(
                name: "IX_CheckIns_MemberId_Date_Time",
                table: "CheckIns",
                columns: new[] { "MemberId", "Date", "Time" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CheckIns_MemberId_Date_Time",
                table: "CheckIns");

            migrationBuilder.CreateIndex(
                name: "IX_CheckIns_MemberId",
                table: "CheckIns",
                column: "MemberId");
        }
    }
}
