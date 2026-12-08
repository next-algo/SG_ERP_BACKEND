using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class BasicMaintenanceFieldNameChange : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Number",
                table: "BasicMaintenances",
                newName: "MobileNumber");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "2b476e6f-cf8e-48a4-8cce-c0d4ecdee840", "38666628-49c5-4b89-ad71-ec9c1b37f359" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 5, 7, 6, 31, 41, 481, DateTimeKind.Utc).AddTicks(7575));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "MobileNumber",
                table: "BasicMaintenances",
                newName: "Number");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "416e4c64-2844-4c4a-85c3-cc5e38f3e55c", "a39a21b2-5b97-4e07-bf94-95f774cb4b30" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 4, 22, 18, 44, 29, 335, DateTimeKind.Utc).AddTicks(1684));
        }
    }
}
