using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class spellingCorrection : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "EmployeeAbbrivation",
                table: "Employees",
                newName: "Abbreviation");

            migrationBuilder.RenameColumn(
                name: "EOBAmont",
                table: "Employees",
                newName: "EOBAmount");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "ec7fb350-1a5b-49cc-aaf8-98d963ae72eb", "49283e84-d0a2-4c81-b244-dd18e55abca4" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 8, 2, 11, 3, 35, 477, DateTimeKind.Utc).AddTicks(1076));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Address1",
                table: "Headers",
                newName: "Address");

            migrationBuilder.RenameColumn(
                name: "EOBAmount",
                table: "Employees",
                newName: "EOBAmont");

            migrationBuilder.RenameColumn(
                name: "Abbreviation",
                table: "Employees",
                newName: "EmployeeAbbrivation");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "2c1a5e33-a230-431b-8f68-a4124497878b", "e72c2e29-2fb2-41e8-aa83-0335eadc739d" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 8, 1, 7, 52, 52, 522, DateTimeKind.Utc).AddTicks(6997));
        }
    }
}
