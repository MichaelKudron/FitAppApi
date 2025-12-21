using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Fit.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddIsSharedPendingToWorkout : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Workouts_TrainingPlan_TrainingPlanId",
                table: "Workouts");

            migrationBuilder.AlterColumn<int>(
                name: "TrainingPlanId",
                table: "Workouts",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_Workouts_TrainingPlan_TrainingPlanId",
                table: "Workouts",
                column: "TrainingPlanId",
                principalTable: "TrainingPlan",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Workouts_TrainingPlan_TrainingPlanId",
                table: "Workouts");

            migrationBuilder.AlterColumn<int>(
                name: "TrainingPlanId",
                table: "Workouts",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Workouts_TrainingPlan_TrainingPlanId",
                table: "Workouts",
                column: "TrainingPlanId",
                principalTable: "TrainingPlan",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
