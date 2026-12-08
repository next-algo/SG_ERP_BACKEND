using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class newfieldInLedger1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BranchCode1",
                table: "Ledgers",
                type: "character varying(4)",
                maxLength: 4,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "6cc49623-91d6-4ce6-814c-2035f3fa1670", "f6dbc7f2-e527-43f8-adf1-42957b975df9" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 3, 8, 10, 6, 45, 856, DateTimeKind.Utc).AddTicks(33));

            migrationBuilder.CreateIndex(
                name: "IX_Ledgers_BranchCode1",
                table: "Ledgers",
                column: "BranchCode1");

            migrationBuilder.AddForeignKey(
                name: "FK_Ledgers_Branches_BranchCode1",
                table: "Ledgers",
                column: "BranchCode1",
                principalTable: "Branches",
                principalColumn: "Code");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Ledgers_Branches_BranchCode1",
                table: "Ledgers");

            migrationBuilder.DropIndex(
                name: "IX_Ledgers_BranchCode1",
                table: "Ledgers");

            migrationBuilder.DropColumn(
                name: "BranchCode1",
                table: "Ledgers");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "925fe024-60b9-4ff9-9a71-91e93fe36050", "8c2abd32-c129-4a0c-8198-1e095bdcc1f2" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 3, 7, 13, 30, 49, 50, DateTimeKind.Utc).AddTicks(1254));
        }
    }
}
