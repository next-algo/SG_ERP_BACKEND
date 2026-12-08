using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class uniqueKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "6fe3de11-0fe4-4fbd-af09-a8ba45afa7a1", "001a1756-2fa8-4c1a-ba67-b1aeced6df83" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 6, 27, 3, 30, 36, 454, DateTimeKind.Utc).AddTicks(2497));

            migrationBuilder.CreateIndex(
                name: "IX_Headers_TransactionYear_BranchCode_Type_TransactionNumber",
                table: "Headers",
                columns: new[] { "TransactionYear", "BranchCode", "Type", "TransactionNumber" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Headers_TransactionYear_BranchCode_Type_TransactionNumber",
                table: "Headers");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "93113a4b-f713-48c4-a9c6-ab2e2cf9100b", "7f4e6115-c4f2-4637-a318-4f72c46d11c5" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 6, 10, 9, 22, 57, 829, DateTimeKind.Utc).AddTicks(6371));
        }
    }
}
