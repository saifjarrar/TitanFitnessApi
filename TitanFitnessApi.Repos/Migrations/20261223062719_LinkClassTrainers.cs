using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TitanFitnessApi.Migrations
{
    /// <inheritdoc />
    public partial class LinkClassTrainers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TrainerId",
                table: "FitnessClasses",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_FitnessClasses_TrainerId",
                table: "FitnessClasses",
                column: "TrainerId");

            migrationBuilder.AddForeignKey(
                name: "FK_FitnessClasses_Trainers_TrainerId",
                table: "FitnessClasses",
                column: "TrainerId",
                principalTable: "Trainers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FitnessClasses_Trainers_TrainerId",
                table: "FitnessClasses");

            migrationBuilder.DropIndex(
                name: "IX_FitnessClasses_TrainerId",
                table: "FitnessClasses");

            migrationBuilder.DropColumn(
                name: "TrainerId",
                table: "FitnessClasses");
        }
    }
}
