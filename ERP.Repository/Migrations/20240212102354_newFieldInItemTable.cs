using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class newFieldInItemTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "OrderQuantity",
                table: "Items",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ReOrderLevel",
                table: "Items",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "TaxRate",
                table: "Items",
                type: "double precision",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "747d921a-4b59-42f4-ad92-d8e6f2a9377f", "cc74e21c-c72a-4e54-82f2-bbf7b3225a38" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 2, 12, 10, 23, 53, 214, DateTimeKind.Utc).AddTicks(2793));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OrderQuantity",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "ReOrderLevel",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "TaxRate",
                table: "Items");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "abad001a-9455-4824-8b8b-f881c964d1d4", "79c0fd91-764d-4ec0-ad4e-1c80a5c3a570" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 2, 12, 10, 12, 54, 75, DateTimeKind.Utc).AddTicks(7285));
        }
    }
}
