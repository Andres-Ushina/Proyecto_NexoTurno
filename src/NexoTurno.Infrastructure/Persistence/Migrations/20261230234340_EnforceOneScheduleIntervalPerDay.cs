using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NexoTurno.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class EnforceOneScheduleIntervalPerDay : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TenantBusinessHours_TenantId_DayOfWeek_OpensAt",
                table: "TenantBusinessHours");

            migrationBuilder.DropIndex(
                name: "IX_EmployeeWorkingHours_TenantId_EmployeeId_DayOfWeek_StartsAt",
                table: "EmployeeWorkingHours");

            migrationBuilder.CreateIndex(
                name: "IX_TenantBusinessHours_TenantId_DayOfWeek",
                table: "TenantBusinessHours",
                columns: new[] { "TenantId", "DayOfWeek" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeWorkingHours_TenantId_EmployeeId_DayOfWeek",
                table: "EmployeeWorkingHours",
                columns: new[] { "TenantId", "EmployeeId", "DayOfWeek" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TenantBusinessHours_TenantId_DayOfWeek",
                table: "TenantBusinessHours");

            migrationBuilder.DropIndex(
                name: "IX_EmployeeWorkingHours_TenantId_EmployeeId_DayOfWeek",
                table: "EmployeeWorkingHours");

            migrationBuilder.CreateIndex(
                name: "IX_TenantBusinessHours_TenantId_DayOfWeek_OpensAt",
                table: "TenantBusinessHours",
                columns: new[] { "TenantId", "DayOfWeek", "OpensAt" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeWorkingHours_TenantId_EmployeeId_DayOfWeek_StartsAt",
                table: "EmployeeWorkingHours",
                columns: new[] { "TenantId", "EmployeeId", "DayOfWeek", "StartsAt" });
        }
    }
}
