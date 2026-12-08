using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class Fields_Updated_In_EmployeeForm : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "SkillsInfo",
                table: "EmployeeForms",
                newName: "Skills");

            migrationBuilder.RenameColumn(
                name: "SiblingsList",
                table: "EmployeeForms",
                newName: "Siblings");

            migrationBuilder.RenameColumn(
                name: "ReferencesList",
                table: "EmployeeForms",
                newName: "References");

            migrationBuilder.RenameColumn(
                name: "PrevEmploymentList",
                table: "EmployeeForms",
                newName: "PrevEmployment");

            migrationBuilder.RenameColumn(
                name: "OfficeUseInfo",
                table: "EmployeeForms",
                newName: "OfficeUse");

            migrationBuilder.RenameColumn(
                name: "LastEmpInfo",
                table: "EmployeeForms",
                newName: "LastEmployment");

            migrationBuilder.RenameColumn(
                name: "FamilyInfo",
                table: "EmployeeForms",
                newName: "Family");

            migrationBuilder.RenameColumn(
                name: "EducationList",
                table: "EmployeeForms",
                newName: "Education");

            migrationBuilder.RenameColumn(
                name: "DeclarationInfo",
                table: "EmployeeForms",
                newName: "Declaration");

            migrationBuilder.RenameColumn(
                name: "ConveyanceInfo",
                table: "EmployeeForms",
                newName: "Conveyance");

            migrationBuilder.RenameColumn(
                name: "ChildrenList",
                table: "EmployeeForms",
                newName: "Children");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "475aa860-edf0-4cda-8d2e-28dd1ae10fa2", "f108228c-d314-4cb5-b1ef-375f1849d9fa" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 6, 29, 5, 15, 37, 323, DateTimeKind.Utc).AddTicks(7377));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Skills",
                table: "EmployeeForms",
                newName: "SkillsInfo");

            migrationBuilder.RenameColumn(
                name: "Siblings",
                table: "EmployeeForms",
                newName: "SiblingsList");

            migrationBuilder.RenameColumn(
                name: "References",
                table: "EmployeeForms",
                newName: "ReferencesList");

            migrationBuilder.RenameColumn(
                name: "PrevEmployment",
                table: "EmployeeForms",
                newName: "PrevEmploymentList");

            migrationBuilder.RenameColumn(
                name: "OfficeUse",
                table: "EmployeeForms",
                newName: "OfficeUseInfo");

            migrationBuilder.RenameColumn(
                name: "LastEmployment",
                table: "EmployeeForms",
                newName: "LastEmpInfo");

            migrationBuilder.RenameColumn(
                name: "Family",
                table: "EmployeeForms",
                newName: "FamilyInfo");

            migrationBuilder.RenameColumn(
                name: "Education",
                table: "EmployeeForms",
                newName: "EducationList");

            migrationBuilder.RenameColumn(
                name: "Declaration",
                table: "EmployeeForms",
                newName: "DeclarationInfo");

            migrationBuilder.RenameColumn(
                name: "Conveyance",
                table: "EmployeeForms",
                newName: "ConveyanceInfo");

            migrationBuilder.RenameColumn(
                name: "Children",
                table: "EmployeeForms",
                newName: "ChildrenList");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "adbbbd11-8cf3-4a66-b777-72458c95a7bc", "3871c1d6-6349-4b1b-9f54-c9e6a7e42f3b" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 6, 27, 10, 27, 37, 903, DateTimeKind.Utc).AddTicks(4060));
        }
    }
}
