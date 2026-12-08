using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class itemTypeInItemTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ItemType",
                table: "Items",
                type: "text",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "899978ef-b02a-4359-948a-5bec4b336c21", "5c44fc15-2a0a-4048-af7a-0fc13f4e5762" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2025, 8, 8, 5, 11, 16, 390, DateTimeKind.Utc).AddTicks(6661));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ItemType",
                table: "Items");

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
        }
    }
}
