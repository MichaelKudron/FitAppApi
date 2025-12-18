using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Fit.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class seed_bercik_weight : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                DECLARE @UserId UNIQUEIDENTIFIER;
                SELECT @UserId = Id FROM Users WHERE Email = 'bercik@wp.pl';

                IF @UserId IS NOT NULL
                BEGIN
                    INSERT INTO UserWeightHistories (Id, UserId, WeightKg, DateRecorded) VALUES
                    (NEWID(), @UserId, 85.5, DATEADD(month, -3, GETDATE())),
                    (NEWID(), @UserId, 84.8, DATEADD(month, -3, DATEADD(day, 7, GETDATE()))),
                    (NEWID(), @UserId, 84.0, DATEADD(month, -2, GETDATE())),
                    (NEWID(), @UserId, 83.2, DATEADD(month, -2, DATEADD(day, 7, GETDATE()))),
                    (NEWID(), @UserId, 82.5, DATEADD(month, -1, GETDATE())),
                    (NEWID(), @UserId, 81.8, DATEADD(month, -1, DATEADD(day, 7, GETDATE()))),
                    (NEWID(), @UserId, 81.0, DATEADD(day, -7, GETDATE())),
                    (NEWID(), @UserId, 80.5, GETDATE());
                END
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
