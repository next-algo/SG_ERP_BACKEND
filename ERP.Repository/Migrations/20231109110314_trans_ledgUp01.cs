using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class trans_ledgUp01 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Transactions_CreationDate",
                table: "Transactions");

            migrationBuilder.DropIndex(
                name: "IX_Ledgers_CreationDate",
                table: "Ledgers");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "300d2e56-7d16-4e6d-be85-8e5788e7f15f", "0d77b02b-22bf-4be2-af84-f5c99f038307" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 11, 9, 11, 3, 14, 592, DateTimeKind.Utc).AddTicks(1165));

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_TransactionDate",
                table: "Transactions",
                column: "TransactionDate");

            migrationBuilder.CreateIndex(
                name: "IX_Ledgers_TransactionDate",
                table: "Ledgers",
                column: "TransactionDate");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Transactions_TransactionDate",
                table: "Transactions");

            migrationBuilder.DropIndex(
                name: "IX_Ledgers_TransactionDate",
                table: "Ledgers");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "52061016-3cb6-4c40-aee7-f73196298199", "afa417ee-c73b-4689-8435-3735a71bf4be" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 11, 9, 6, 21, 39, 224, DateTimeKind.Utc).AddTicks(3474));

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_CreationDate",
                table: "Transactions",
                column: "CreationDate");

            migrationBuilder.CreateIndex(
                name: "IX_Ledgers_CreationDate",
                table: "Ledgers",
                column: "CreationDate");
        }
    }
}
