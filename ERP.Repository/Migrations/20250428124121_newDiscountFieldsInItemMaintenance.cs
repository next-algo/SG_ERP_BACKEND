using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class newDiscountFieldsInItemMaintenance : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "Other3",
                table: "Items",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Other4",
                table: "Items",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Other5",
                table: "Items",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "QuarterDiscount",
                table: "Items",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "RebateDiscount",
                table: "Items",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "SalesmanCommission",
                table: "Items",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "TourDiscount",
                table: "Items",
                type: "double precision",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "8b17d95a-3771-4f87-99a2-36e0dc345ab3", "f17d5fcd-9348-491b-bc15-abe97df37d39" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2025, 4, 28, 12, 41, 19, 597, DateTimeKind.Utc).AddTicks(2434));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Other3",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "Other4",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "Other5",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "QuarterDiscount",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "RebateDiscount",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "SalesmanCommission",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "TourDiscount",
                table: "Items");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "88d0dfba-61c2-4b91-afad-7d3470e7061f", "1db881cd-630c-417a-97b9-a45167290aef" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2025, 4, 28, 12, 22, 14, 408, DateTimeKind.Utc).AddTicks(923));
        }
    }
}
