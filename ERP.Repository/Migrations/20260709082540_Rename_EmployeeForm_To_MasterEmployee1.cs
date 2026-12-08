using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class Rename_EmployeeForm_To_MasterEmployee1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AttendanceLogs_EmployeeForms_EmpNo",
                table: "AttendanceLogs");

            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeAttendanceRecords_EmployeeForms_EmpNo",
                table: "EmployeeAttendanceRecords");

            migrationBuilder.DropForeignKey(
                name: "FK_Employees_EmployeeForms_EmpNo",
                table: "Employees");

            migrationBuilder.DropTable(
                name: "EmployeeForms");

            migrationBuilder.DropIndex(
                name: "IX_Employees_EmpNo",
                table: "Employees");

            migrationBuilder.DropIndex(
                name: "IX_EmployeeAttendanceRecords_EmpNo",
                table: "EmployeeAttendanceRecords");

            migrationBuilder.DropIndex(
                name: "IX_AttendanceLogs_EmpNo",
                table: "AttendanceLogs");

            migrationBuilder.DropColumn(
                name: "EmpNo",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "EmpNo",
                table: "EmployeeAttendanceRecords");

            migrationBuilder.DropColumn(
                name: "EmpNo",
                table: "AttendanceLogs");

            migrationBuilder.CreateTable(
                name: "MasterEmployees",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    EmpNo = table.Column<int>(type: "integer", nullable: false),
                    TransactionDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Duration = table.Column<int>(type: "integer", nullable: true),
                    PostApplied = table.Column<string>(type: "text", nullable: true),
                    ApplyDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    JoinDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DesignationCode = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    DepartmentCode = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    FullName = table.Column<string>(type: "text", nullable: true),
                    Cnic = table.Column<string>(type: "text", nullable: true),
                    FatherName = table.Column<string>(type: "text", nullable: true),
                    Occupation = table.Column<string>(type: "text", nullable: true),
                    BankName = table.Column<string>(type: "text", nullable: true),
                    BankAccount = table.Column<string>(type: "text", nullable: true),
                    PermAddress = table.Column<string>(type: "text", nullable: true),
                    CurrAddress = table.Column<string>(type: "text", nullable: true),
                    Mobile = table.Column<string>(type: "text", nullable: true),
                    Emergency = table.Column<string>(type: "text", nullable: true),
                    Email = table.Column<string>(type: "text", nullable: true),
                    Dob = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Religion = table.Column<string>(type: "text", nullable: true),
                    Nationality = table.Column<string>(type: "text", nullable: true),
                    BloodGroup = table.Column<string>(type: "text", nullable: true),
                    Dependents = table.Column<int>(type: "integer", nullable: true),
                    Kids = table.Column<int>(type: "integer", nullable: true),
                    CnicExpiry = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CovidVax = table.Column<string>(type: "text", nullable: true),
                    Gender = table.Column<string>(type: "text", nullable: true),
                    MaritalStatus = table.Column<string>(type: "text", nullable: true),
                    Accommodation = table.Column<string>(type: "text", nullable: true),
                    IncomePersons = table.Column<int>(type: "integer", nullable: true),
                    Attachment = table.Column<string>(type: "text", nullable: true),
                    ApplicationStatus = table.Column<string>(type: "text", nullable: true),
                    StatusChangeLogs = table.Column<string>(type: "text", nullable: true),
                    Conveyance = table.Column<string>(type: "text", nullable: true),
                    LastEmployment = table.Column<string>(type: "text", nullable: true),
                    Skills = table.Column<string>(type: "text", nullable: true),
                    Family = table.Column<string>(type: "text", nullable: true),
                    FinalInfo = table.Column<string>(type: "text", nullable: true),
                    Declaration = table.Column<string>(type: "text", nullable: true),
                    OfficeUse = table.Column<string>(type: "text", nullable: true),
                    Education = table.Column<string>(type: "text", nullable: true),
                    PrevEmployment = table.Column<string>(type: "text", nullable: true),
                    Children = table.Column<string>(type: "text", nullable: true),
                    Siblings = table.Column<string>(type: "text", nullable: true),
                    References = table.Column<string>(type: "text", nullable: true),
                    ChangeLogs = table.Column<string>(type: "text", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    ModificationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MasterEmployees", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MasterEmployees_Departments_DepartmentCode",
                        column: x => x.DepartmentCode,
                        principalTable: "Departments",
                        principalColumn: "Code");
                    table.ForeignKey(
                        name: "FK_MasterEmployees_Designations_DesignationCode",
                        column: x => x.DesignationCode,
                        principalTable: "Designations",
                        principalColumn: "Code");
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "04e023ef-9fb1-41bc-b234-e083b9c779a9", "7f598a1e-ebab-44a3-8610-415f924b12f8" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 7, 9, 8, 25, 37, 985, DateTimeKind.Utc).AddTicks(5532));

            migrationBuilder.CreateIndex(
                name: "IX_MasterEmployees_DepartmentCode",
                table: "MasterEmployees",
                column: "DepartmentCode");

            migrationBuilder.CreateIndex(
                name: "IX_MasterEmployees_DesignationCode",
                table: "MasterEmployees",
                column: "DesignationCode");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MasterEmployees");

            migrationBuilder.AddColumn<int>(
                name: "EmpNo",
                table: "Employees",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EmpNo",
                table: "EmployeeAttendanceRecords",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EmpNo",
                table: "AttendanceLogs",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "EmployeeForms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    DepartmentCode = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    DesignationCode = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    Accommodation = table.Column<string>(type: "text", nullable: true),
                    ApplicationStatus = table.Column<string>(type: "text", nullable: true),
                    ApplyDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Attachment = table.Column<string>(type: "text", nullable: true),
                    BankAccount = table.Column<string>(type: "text", nullable: true),
                    BankName = table.Column<string>(type: "text", nullable: true),
                    BloodGroup = table.Column<string>(type: "text", nullable: true),
                    ChangeLogs = table.Column<string>(type: "text", nullable: true),
                    Children = table.Column<string>(type: "text", nullable: true),
                    Cnic = table.Column<string>(type: "text", nullable: true),
                    CnicExpiry = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Conveyance = table.Column<string>(type: "text", nullable: true),
                    CovidVax = table.Column<string>(type: "text", nullable: true),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CurrAddress = table.Column<string>(type: "text", nullable: true),
                    Declaration = table.Column<string>(type: "text", nullable: true),
                    Dependents = table.Column<int>(type: "integer", nullable: true),
                    Dob = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Duration = table.Column<int>(type: "integer", nullable: true),
                    Education = table.Column<string>(type: "text", nullable: true),
                    Email = table.Column<string>(type: "text", nullable: true),
                    Emergency = table.Column<string>(type: "text", nullable: true),
                    EmpNo = table.Column<int>(type: "integer", nullable: false),
                    Family = table.Column<string>(type: "text", nullable: true),
                    FatherName = table.Column<string>(type: "text", nullable: true),
                    FinalInfo = table.Column<string>(type: "text", nullable: true),
                    FullName = table.Column<string>(type: "text", nullable: true),
                    Gender = table.Column<string>(type: "text", nullable: true),
                    IncomePersons = table.Column<int>(type: "integer", nullable: true),
                    JoinDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Kids = table.Column<int>(type: "integer", nullable: true),
                    LastEmployment = table.Column<string>(type: "text", nullable: true),
                    MaritalStatus = table.Column<string>(type: "text", nullable: true),
                    Mobile = table.Column<string>(type: "text", nullable: true),
                    ModificationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<string>(type: "text", nullable: true),
                    Nationality = table.Column<string>(type: "text", nullable: true),
                    Occupation = table.Column<string>(type: "text", nullable: true),
                    OfficeUse = table.Column<string>(type: "text", nullable: true),
                    PermAddress = table.Column<string>(type: "text", nullable: true),
                    PostApplied = table.Column<string>(type: "text", nullable: true),
                    PrevEmployment = table.Column<string>(type: "text", nullable: true),
                    References = table.Column<string>(type: "text", nullable: true),
                    Religion = table.Column<string>(type: "text", nullable: true),
                    Siblings = table.Column<string>(type: "text", nullable: true),
                    Skills = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    StatusChangeLogs = table.Column<string>(type: "text", nullable: true),
                    TransactionDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeForms", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EmployeeForms_Departments_DepartmentCode",
                        column: x => x.DepartmentCode,
                        principalTable: "Departments",
                        principalColumn: "Code");
                    table.ForeignKey(
                        name: "FK_EmployeeForms_Designations_DesignationCode",
                        column: x => x.DesignationCode,
                        principalTable: "Designations",
                        principalColumn: "Code");
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "816c0add-0328-4d17-ba3a-0f28187104be", "a9406efe-932d-40b4-8718-c9ad768708d4" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 7, 4, 12, 4, 3, 237, DateTimeKind.Utc).AddTicks(5567));

            migrationBuilder.CreateIndex(
                name: "IX_Employees_EmpNo",
                table: "Employees",
                column: "EmpNo");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeAttendanceRecords_EmpNo",
                table: "EmployeeAttendanceRecords",
                column: "EmpNo");

            migrationBuilder.CreateIndex(
                name: "IX_AttendanceLogs_EmpNo",
                table: "AttendanceLogs",
                column: "EmpNo");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeForms_DepartmentCode",
                table: "EmployeeForms",
                column: "DepartmentCode");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeForms_DesignationCode",
                table: "EmployeeForms",
                column: "DesignationCode");

            migrationBuilder.AddForeignKey(
                name: "FK_AttendanceLogs_EmployeeForms_EmpNo",
                table: "AttendanceLogs",
                column: "EmpNo",
                principalTable: "EmployeeForms",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeAttendanceRecords_EmployeeForms_EmpNo",
                table: "EmployeeAttendanceRecords",
                column: "EmpNo",
                principalTable: "EmployeeForms",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Employees_EmployeeForms_EmpNo",
                table: "Employees",
                column: "EmpNo",
                principalTable: "EmployeeForms",
                principalColumn: "Id");
        }
    }
}
