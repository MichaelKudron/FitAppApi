using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Fit.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddIsCompletedToWorkout : Migration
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
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsCompleted",
                table: "Workouts",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddForeignKey(
                name: "FK_Workouts_TrainingPlan_TrainingPlanId",
                table: "Workouts",
                column: "TrainingPlanId",
                principalTable: "TrainingPlan",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Workouts_TrainingPlan_TrainingPlanId",
                table: "Workouts");

            migrationBuilder.DropColumn(
                name: "IsCompleted",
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
    }
}
