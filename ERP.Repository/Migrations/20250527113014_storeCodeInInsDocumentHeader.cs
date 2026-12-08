using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class storeCodeInInsDocumentHeader : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "InstallmentStoreCode",
                table: "InstallmentDocumentHeaders",
                type: "character varying(3)",
                maxLength: 3,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "404285a1-f748-47bd-9500-f6aa12fff21a", "9978ccd2-768a-472c-9e40-0c2e2acfb76e" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2025, 5, 27, 11, 30, 12, 419, DateTimeKind.Utc).AddTicks(2778));

            migrationBuilder.CreateIndex(
                name: "IX_InstallmentDocumentHeaders_InstallmentStoreCode",
                table: "InstallmentDocumentHeaders",
                column: "InstallmentStoreCode");

            migrationBuilder.AddForeignKey(
                name: "FK_InstallmentDocumentHeaders_InstallmentStores_InstallmentSto~",
                table: "InstallmentDocumentHeaders",
                column: "InstallmentStoreCode",
                principalTable: "InstallmentStores",
                principalColumn: "Code");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InstallmentDocumentHeaders_InstallmentStores_InstallmentSto~",
                table: "InstallmentDocumentHeaders");

            migrationBuilder.DropIndex(
                name: "IX_InstallmentDocumentHeaders_InstallmentStoreCode",
                table: "InstallmentDocumentHeaders");

            migrationBuilder.DropColumn(
                name: "InstallmentStoreCode",
                table: "InstallmentDocumentHeaders");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "01e945b1-f3d0-4284-b921-0c4a0e561672", "d7f36bd2-0ee3-43b0-b16b-24a01377aa80" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2025, 5, 22, 7, 11, 30, 378, DateTimeKind.Utc).AddTicks(2285));
        }
    }
}
