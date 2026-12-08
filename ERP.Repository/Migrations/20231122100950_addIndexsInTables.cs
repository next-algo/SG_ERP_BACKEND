using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class addIndexsInTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "0845a717-8271-497e-904d-417a9c422e04", "39bda854-3639-493e-8f5d-2ff179b84bd7" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 11, 22, 10, 9, 50, 231, DateTimeKind.Utc).AddTicks(4953));

            migrationBuilder.CreateIndex(
                name: "IX_Ledgers_TransactionYear",
                table: "Ledgers",
                column: "TransactionYear");

            migrationBuilder.CreateIndex(
                name: "IX_Headers_ReferenceCode",
                table: "Headers",
                column: "ReferenceCode");

            migrationBuilder.CreateIndex(
                name: "IX_Headers_TransactionDate",
                table: "Headers",
                column: "TransactionDate");

            migrationBuilder.CreateIndex(
                name: "IX_Headers_TransactionYear",
                table: "Headers",
                column: "TransactionYear");

            migrationBuilder.CreateIndex(
                name: "IX_Headers_Type",
                table: "Headers",
                column: "Type");

            migrationBuilder.CreateIndex(
                name: "IX_Customers_Code",
                table: "Customers",
                column: "Code");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Ledgers_TransactionYear",
                table: "Ledgers");

            migrationBuilder.DropIndex(
                name: "IX_Headers_ReferenceCode",
                table: "Headers");

            migrationBuilder.DropIndex(
                name: "IX_Headers_TransactionDate",
                table: "Headers");

            migrationBuilder.DropIndex(
                name: "IX_Headers_TransactionYear",
                table: "Headers");

            migrationBuilder.DropIndex(
                name: "IX_Headers_Type",
                table: "Headers");

            migrationBuilder.DropIndex(
                name: "IX_Customers_Code",
                table: "Customers");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "82af0fb5-0875-44d2-a1f4-b4507d34c5a9", "90f58a9f-b89f-4f9a-81e7-4b54440a18ae" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 11, 13, 9, 22, 8, 658, DateTimeKind.Utc).AddTicks(7964));
        }
    }
}
