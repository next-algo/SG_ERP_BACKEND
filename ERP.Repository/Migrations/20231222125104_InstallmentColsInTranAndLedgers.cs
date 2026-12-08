using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class InstallmentColsInTranAndLedgers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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

            migrationBuilder.AddColumn<double>(
                name: "InstallmentAmount",
                table: "Ledgers",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "InstallmentCode",
                table: "Ledgers",
                type: "character varying(9)",
                maxLength: 9,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "378380e8-f016-4bdf-8edc-e3e7c65aeb78", "c6adf320-5f5d-4793-8cfc-6d368befb323" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 12, 22, 12, 51, 2, 941, DateTimeKind.Utc).AddTicks(7031));

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_InstallmentCode",
                table: "Transactions",
                column: "InstallmentCode");

            migrationBuilder.CreateIndex(
                name: "IX_Ledgers_InstallmentCode",
                table: "Ledgers",
                column: "InstallmentCode");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Transactions_InstallmentCode",
                table: "Transactions");

            migrationBuilder.DropIndex(
                name: "IX_Ledgers_InstallmentCode",
                table: "Ledgers");

            migrationBuilder.DropColumn(
                name: "InstallmentAmount",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "InstallmentCode",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "InstallmentAmount",
                table: "Ledgers");

            migrationBuilder.DropColumn(
                name: "InstallmentCode",
                table: "Ledgers");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "f345bec3-2a36-46b9-a21c-cc4dc530a16c", "1caf5b19-e251-43ee-9333-556248bb81b5" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 12, 14, 13, 9, 7, 769, DateTimeKind.Utc).AddTicks(3589));
        }
    }
}
