using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class AddForeignKeysInEmp : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "91917403-859c-4e47-8f5d-1b8dc2bfb5f1", "bd41d734-d06a-4e2c-82d1-1b2b723682b3" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 7, 27, 13, 56, 39, 197, DateTimeKind.Utc).AddTicks(9042));

            migrationBuilder.CreateIndex(
                name: "IX_Employees_DepartmentCode",
                table: "Employees",
                column: "DepartmentCode");

            migrationBuilder.CreateIndex(
                name: "IX_Employees_DesignationCode",
                table: "Employees",
                column: "DesignationCode");

            migrationBuilder.AddForeignKey(
                name: "FK_Employees_Departments_DepartmentCode",
                table: "Employees",
                column: "DepartmentCode",
                principalTable: "Departments",
                principalColumn: "Code");

            migrationBuilder.AddForeignKey(
                name: "FK_Employees_Designations_DesignationCode",
                table: "Employees",
                column: "DesignationCode",
                principalTable: "Designations",
                principalColumn: "Code");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Employees_Departments_DepartmentCode",
                table: "Employees");

            migrationBuilder.DropForeignKey(
                name: "FK_Employees_Designations_DesignationCode",
                table: "Employees");

            migrationBuilder.DropIndex(
                name: "IX_Employees_DepartmentCode",
                table: "Employees");

            migrationBuilder.DropIndex(
                name: "IX_Employees_DesignationCode",
                table: "Employees");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "6ebaa875-e175-4873-84cf-5310dec83c58", "a100630f-ec57-4732-bcf2-27f8d520c5d4" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 7, 27, 13, 25, 22, 603, DateTimeKind.Utc).AddTicks(922));
        }
    }
}
