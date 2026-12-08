using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class AttendanceRecordTable_Updated : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EmployeeAttendanceRecords",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    EmployeeId = table.Column<int>(type: "integer", nullable: true),
                    ClockInMachineId = table.Column<string>(type: "text", nullable: true),
                    ClockOutMachineId = table.Column<string>(type: "text", nullable: true),
                    AttendanceDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ClockInTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    MachineLocationClockIn = table.Column<string>(type: "text", nullable: true),
                    AllowedClockInTime = table.Column<TimeSpan>(type: "interval", nullable: true),
                    ClockInSource = table.Column<string>(type: "text", nullable: true),
                    ClockOutTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    MachineLocationClockOut = table.Column<string>(type: "text", nullable: true),
                    AllowedClockOutTime = table.Column<TimeSpan>(type: "interval", nullable: true),
                    ClockOutSource = table.Column<string>(type: "text", nullable: true),
                    MachineName = table.Column<string>(type: "text", nullable: true),
                    MachineStatus = table.Column<string>(type: "text", nullable: true),
                    AttendanceType = table.Column<string>(type: "text", nullable: true),
                    TotalWorkingHours = table.Column<TimeSpan>(type: "interval", nullable: true),
                    Overtime = table.Column<TimeSpan>(type: "interval", nullable: true),
                    LateBy = table.Column<TimeSpan>(type: "interval", nullable: true),
                    EarlyLeaveBy = table.Column<TimeSpan>(type: "interval", nullable: true),
                    IsLate = table.Column<bool>(type: "boolean", nullable: true),
                    IsOvertime = table.Column<bool>(type: "boolean", nullable: true),
                    ChangeLogs = table.Column<string>(type: "text", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    ModificationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeAttendanceRecords", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EmployeeAttendanceRecords_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Employees",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_EmployeeAttendanceRecords_Machines_ClockInMachineId",
                        column: x => x.ClockInMachineId,
                        principalTable: "Machines",
                        principalColumn: "MachineId");
                    table.ForeignKey(
                        name: "FK_EmployeeAttendanceRecords_Machines_ClockOutMachineId",
                        column: x => x.ClockOutMachineId,
                        principalTable: "Machines",
                        principalColumn: "MachineId");
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "730b7981-450a-47b2-9fb4-5fb1bb705395", "08f94f6c-37cc-477f-a7b0-fbf0c93fbfc1" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 6, 27, 8, 12, 12, 899, DateTimeKind.Utc).AddTicks(4186));

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeAttendanceRecords_ClockInMachineId",
                table: "EmployeeAttendanceRecords",
                column: "ClockInMachineId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeAttendanceRecords_ClockOutMachineId",
                table: "EmployeeAttendanceRecords",
                column: "ClockOutMachineId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeAttendanceRecords_EmployeeId",
                table: "EmployeeAttendanceRecords",
                column: "EmployeeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EmployeeAttendanceRecords");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "c8dcea59-d050-46bc-b1f5-c5aa7ba80a42", "759b930a-c7e6-444c-9c41-42f75c83578c" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 6, 24, 11, 23, 32, 325, DateTimeKind.Utc).AddTicks(1655));
        }
    }
}
