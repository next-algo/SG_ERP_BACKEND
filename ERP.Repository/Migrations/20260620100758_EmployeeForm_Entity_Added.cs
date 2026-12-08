using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class EmployeeForm_Entity_Added : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EmployeeForms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TransactionDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    EmpNo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    SalaryCode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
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
                    ConveyanceInfo = table.Column<string>(type: "text", nullable: true),
                    LastEmpInfo = table.Column<string>(type: "text", nullable: true),
                    SkillsInfo = table.Column<string>(type: "text", nullable: true),
                    FamilyInfo = table.Column<string>(type: "text", nullable: true),
                    FinalInfo = table.Column<string>(type: "text", nullable: true),
                    DeclarationInfo = table.Column<string>(type: "text", nullable: true),
                    OfficeUseInfo = table.Column<string>(type: "text", nullable: true),
                    EducationList = table.Column<string>(type: "text", nullable: true),
                    PrevEmploymentList = table.Column<string>(type: "text", nullable: true),
                    ChildrenList = table.Column<string>(type: "text", nullable: true),
                    SiblingsList = table.Column<string>(type: "text", nullable: true),
                    ReferencesList = table.Column<string>(type: "text", nullable: true),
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
                values: new object[] { "a4168a6d-dd06-4d19-ac53-5161c7eadf16", "1e7e25ed-50ed-468f-a03f-545b1fff0346" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 6, 20, 10, 7, 52, 757, DateTimeKind.Utc).AddTicks(8990));

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeForms_DepartmentCode",
                table: "EmployeeForms",
                column: "DepartmentCode");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeForms_DesignationCode",
                table: "EmployeeForms",
                column: "DesignationCode");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EmployeeForms");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "61d87edb-ec96-4f20-8ce7-c2d81dd83aed", "4860d635-768f-402b-8be3-e122986ed6f8" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 6, 20, 5, 41, 24, 377, DateTimeKind.Utc).AddTicks(3514));
        }
    }
}
