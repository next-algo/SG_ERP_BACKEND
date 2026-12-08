using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class removedExtraColInTrnTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Transactions_InstallmentCode",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "InstallmentAmount",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "InstallmentCode",
                table: "Transactions");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "aad7381c-9f44-4e87-8c5e-f44a28e43115", "e7bc8f29-3a57-4702-bcc0-f8ed34469edb" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 2, 28, 12, 39, 45, 147, DateTimeKind.Utc).AddTicks(450));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "InstallmentAmount",
                table: "Transactions",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "InstallmentCode",
                table: "Transactions",
                type: "character varying(9)",
                maxLength: 9,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "51bd6971-8525-4c3e-8929-4c758e27bd87", "9d239177-bd1b-477d-8e3c-45b1f035bd57" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 2, 28, 12, 31, 43, 990, DateTimeKind.Utc).AddTicks(7739));

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_InstallmentCode",
                table: "Transactions",
                column: "InstallmentCode");
        }
    }
}
