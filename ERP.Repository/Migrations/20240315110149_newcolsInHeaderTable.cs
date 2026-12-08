using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class newcolsInHeaderTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BranchCode1",
                table: "Headers",
                type: "character varying(4)",
                maxLength: 4,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FromTransactionNumber",
                table: "Headers",
                type: "character varying(6)",
                maxLength: 6,
                nullable: true);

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

            migrationBuilder.CreateIndex(
                name: "IX_Headers_BranchCode1",
                table: "Headers",
                column: "BranchCode1");

            migrationBuilder.AddForeignKey(
                name: "FK_Headers_Branches_BranchCode1",
                table: "Headers",
                column: "BranchCode1",
                principalTable: "Branches",
                principalColumn: "Code");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Headers_Branches_BranchCode1",
                table: "Headers");

            migrationBuilder.DropIndex(
                name: "IX_Headers_BranchCode1",
                table: "Headers");

            migrationBuilder.DropColumn(
                name: "BranchCode1",
                table: "Headers");

            migrationBuilder.DropColumn(
                name: "FromTransactionNumber",
                table: "Headers");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "c087c251-7aff-4118-8ce3-d4acf354e8b1", "2a67a310-0821-4dd8-a88c-9e2e0f13fe07" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 3, 14, 9, 18, 47, 372, DateTimeKind.Utc).AddTicks(9606));
        }
    }
}
