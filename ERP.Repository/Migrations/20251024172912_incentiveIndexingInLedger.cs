using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class incentiveIndexingInLedger : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "472ff6f3-62fe-470d-83df-ee28ad7a6055", "83cb2eb0-a6f2-4d5b-a079-16c14f44952a" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2025, 10, 24, 17, 29, 8, 475, DateTimeKind.Utc).AddTicks(8891));

            migrationBuilder.CreateIndex(
                name: "IX_Ledgers_IncentiveCategory",
                table: "Ledgers",
                column: "IncentiveCategory");

            migrationBuilder.CreateIndex(
                name: "IX_Ledgers_IncentiveType",
                table: "Ledgers",
                column: "IncentiveType");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Ledgers_IncentiveCategory",
                table: "Ledgers");

            migrationBuilder.DropIndex(
                name: "IX_Ledgers_IncentiveType",
                table: "Ledgers");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "450e0598-1cd5-4f21-b2bd-d0fe745e76d5", "0cb04a56-d4f0-425f-87a2-8472a7d45cde" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2025, 10, 21, 6, 21, 59, 477, DateTimeKind.Utc).AddTicks(6523));
        }
    }
}
