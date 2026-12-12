using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MauiTrainApp.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddWorkoutDayIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Workouts_WorkoutDay",
                table: "Workouts",
                column: "WorkoutDay");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Workouts_WorkoutDay",
                table: "Workouts");
        }
    }
}
