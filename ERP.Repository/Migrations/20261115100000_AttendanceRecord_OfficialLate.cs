using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <summary>
    /// Official late on an attendance day (Update Attendance Record): the day counts as on time
    /// in every report, counter and deduction; the reason is required and shown as the day's note.
    /// </summary>
    public partial class AttendanceRecord_OfficialLate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsOfficialLate",
                table: "EmployeeAttendanceRecords",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "OfficialLateReason",
                table: "EmployeeAttendanceRecords",
                type: "character varying(250)",
                maxLength: 250,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsOfficialLate",
                table: "EmployeeAttendanceRecords");

            migrationBuilder.DropColumn(
                name: "OfficialLateReason",
                table: "EmployeeAttendanceRecords");
        }
    }
}
