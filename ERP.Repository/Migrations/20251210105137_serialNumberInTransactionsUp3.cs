using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class serialNumberInTransactionsUp3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "8a857e17-8f1d-4c5d-8680-96cea9def84d", "dfbb881c-7cd4-49fd-a737-7f8d25c4eb70" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2025, 12, 10, 10, 51, 36, 704, DateTimeKind.Utc).AddTicks(5986));

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_SerialNumbers",
                table: "Transactions",
                column: "SerialNumbers")
                .Annotation("Npgsql:IndexMethod", "gin");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Transactions_SerialNumbers",
                table: "Transactions");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "8efa5379-e349-4696-92d6-e7d40cd5fec1", "81cd7d60-4c91-4a72-ad61-185c8870a5a7" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2025, 12, 10, 10, 45, 41, 38, DateTimeKind.Utc).AddTicks(629));
        }
    }
}
