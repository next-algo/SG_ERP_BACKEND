using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class newVariableAddedinSalary : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "InsuranceAmount",
                table: "Details",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "OtherDeduction",
                table: "Details",
                type: "double precision",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "aa8142b1-b5ea-4ab0-a812-60fcbeb26d24", "b5d4ed2b-7271-435f-a9bc-85d28093aa13" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 8, 29, 7, 23, 39, 96, DateTimeKind.Utc).AddTicks(43));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "InsuranceAmount",
                table: "Details");

            migrationBuilder.DropColumn(
                name: "OtherDeduction",
                table: "Details");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "a3a297f7-320a-446c-8e13-aacd74fdf10b", "70c187cb-d073-4636-b27e-4bd109ba630d" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 8, 28, 13, 38, 39, 508, DateTimeKind.Utc).AddTicks(9202));
        }
    }
}
