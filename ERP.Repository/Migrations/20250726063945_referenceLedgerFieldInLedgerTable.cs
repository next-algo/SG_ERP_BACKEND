using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class referenceLedgerFieldInLedgerTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ReferenceLedgerId",
                table: "Ledgers",
                type: "integer",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "1e27f49e-91fa-4317-a00e-190a2b08fe4c", "741569d2-2127-475f-af5c-74ad7bded370" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2025, 7, 26, 6, 39, 41, 703, DateTimeKind.Utc).AddTicks(7280));

            migrationBuilder.CreateIndex(
                name: "IX_Ledgers_ReferenceLedgerId",
                table: "Ledgers",
                column: "ReferenceLedgerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Ledgers_Ledgers_ReferenceLedgerId",
                table: "Ledgers",
                column: "ReferenceLedgerId",
                principalTable: "Ledgers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Ledgers_Ledgers_ReferenceLedgerId",
                table: "Ledgers");

            migrationBuilder.DropIndex(
                name: "IX_Ledgers_ReferenceLedgerId",
                table: "Ledgers");

            migrationBuilder.DropColumn(
                name: "ReferenceLedgerId",
                table: "Ledgers");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "3300affc-091a-479f-9fc5-fa2c41709ba9", "df815179-d522-402b-b98b-46107fca2882" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2025, 7, 11, 4, 43, 39, 656, DateTimeKind.Utc).AddTicks(446));
        }
    }
}
