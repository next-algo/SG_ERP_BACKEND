using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class InstallmentDetailEntryInLedger : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Installment_DetailId",
                table: "Ledgers",
                type: "integer",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "cbd08127-6476-4ee5-8748-5ef4edf6f8ab", "8d6dbe90-7838-4cb8-b3b1-ddd91d1a9bbb" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 3, 20, 10, 32, 59, 454, DateTimeKind.Utc).AddTicks(771));

            migrationBuilder.CreateIndex(
                name: "IX_Ledgers_Installment_DetailId",
                table: "Ledgers",
                column: "Installment_DetailId");

            migrationBuilder.AddForeignKey(
                name: "FK_Ledgers_Installment_Details_Installment_DetailId",
                table: "Ledgers",
                column: "Installment_DetailId",
                principalTable: "Installment_Details",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Ledgers_Installment_Details_Installment_DetailId",
                table: "Ledgers");

            migrationBuilder.DropIndex(
                name: "IX_Ledgers_Installment_DetailId",
                table: "Ledgers");

            migrationBuilder.DropColumn(
                name: "Installment_DetailId",
                table: "Ledgers");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "764b7a5a-688d-4863-880a-64f8eb165f63", "d22fe28e-a8ca-413f-b351-4aec597f3c00" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 3, 15, 11, 1, 46, 371, DateTimeKind.Utc).AddTicks(8051));
        }
    }
}
