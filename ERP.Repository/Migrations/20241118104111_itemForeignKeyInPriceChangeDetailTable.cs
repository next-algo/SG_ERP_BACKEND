using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class itemForeignKeyInPriceChangeDetailTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "a876b804-0f61-4fbd-bce9-c6edd6764881", "2f45b746-e4db-4fe4-a063-6e80bc070d41" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 11, 18, 10, 41, 3, 916, DateTimeKind.Utc).AddTicks(1401));

            migrationBuilder.CreateIndex(
                name: "IX_PriceChangeDetails_ItemCode",
                table: "PriceChangeDetails",
                column: "ItemCode");

            migrationBuilder.AddForeignKey(
                name: "FK_PriceChangeDetails_Items_ItemCode",
                table: "PriceChangeDetails",
                column: "ItemCode",
                principalTable: "Items",
                principalColumn: "ItemCode");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PriceChangeDetails_Items_ItemCode",
                table: "PriceChangeDetails");

            migrationBuilder.DropIndex(
                name: "IX_PriceChangeDetails_ItemCode",
                table: "PriceChangeDetails");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "e4f39935-6a09-43e4-97d2-6c8eeb5a649c", "4919ed46-30bb-4fbd-a7db-8f6eb8be709a" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 10, 14, 9, 12, 0, 160, DateTimeKind.Utc).AddTicks(6425));
        }
    }
}
