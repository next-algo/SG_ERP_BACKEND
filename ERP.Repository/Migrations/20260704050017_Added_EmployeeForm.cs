using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class Added_EmployeeForm : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EmpNo",
                table: "Employees",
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
                values: new object[] { "d1ebd022-0940-4f7b-b780-44644c74a319", "b0ddcdc8-3984-469a-a86b-47ad05c4c824" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 7, 4, 5, 0, 14, 973, DateTimeKind.Utc).AddTicks(5131));

            migrationBuilder.CreateIndex(
                name: "IX_Employees_EmpNo",
                table: "Employees",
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
                name: "FK_Employees_EmployeeForms_EmpNo",
                table: "Employees",
                column: "EmpNo",
                principalTable: "EmployeeForms",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AttendanceLogs_EmployeeForms_EmpNo",
                table: "AttendanceLogs");

            migrationBuilder.DropForeignKey(
                name: "FK_Employees_EmployeeForms_EmpNo",
                table: "Employees");

            migrationBuilder.DropTable(
                name: "EmployeeForms");

            migrationBuilder.DropIndex(
                name: "IX_Employees_EmpNo",
                table: "Employees");

            migrationBuilder.DropIndex(
                name: "IX_AttendanceLogs_EmpNo",
                table: "AttendanceLogs");

            migrationBuilder.DropColumn(
                name: "EmpNo",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "EmpNo",
                table: "AttendanceLogs");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "666e0e4e-7384-4a1b-85de-05dc6583ec81", "3b95aae4-76ce-45bd-8812-992ab1650912" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 7, 4, 4, 50, 23, 565, DateTimeKind.Utc).AddTicks(5700));
        }
    }
}
