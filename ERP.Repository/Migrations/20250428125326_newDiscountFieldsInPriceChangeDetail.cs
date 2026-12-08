using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class newDiscountFieldsInPriceChangeDetail : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "Other3",
                table: "PriceChangeDetails",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Other4",
                table: "PriceChangeDetails",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Other5",
                table: "PriceChangeDetails",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "QuarterDiscount",
                table: "PriceChangeDetails",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "RebateDiscount",
                table: "PriceChangeDetails",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "SalesmanCommission",
                table: "PriceChangeDetails",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "TourDiscount",
                table: "PriceChangeDetails",
                type: "double precision",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "0583ee25-08e2-4dfa-ae0d-5efb79867d08", "c9c7275a-f807-4dd3-904a-e5ebbd4c4e01" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2025, 4, 28, 12, 53, 23, 985, DateTimeKind.Utc).AddTicks(4240));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Other3",
                table: "PriceChangeDetails");

            migrationBuilder.DropColumn(
                name: "Other4",
                table: "PriceChangeDetails");

            migrationBuilder.DropColumn(
                name: "Other5",
                table: "PriceChangeDetails");

            migrationBuilder.DropColumn(
                name: "QuarterDiscount",
                table: "PriceChangeDetails");

            migrationBuilder.DropColumn(
                name: "RebateDiscount",
                table: "PriceChangeDetails");

            migrationBuilder.DropColumn(
                name: "SalesmanCommission",
                table: "PriceChangeDetails");

            migrationBuilder.DropColumn(
                name: "TourDiscount",
                table: "PriceChangeDetails");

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
    }
}
