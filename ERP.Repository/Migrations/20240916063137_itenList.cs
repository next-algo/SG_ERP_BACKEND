using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class itenList : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "AdvanceIncomeTax",
                table: "PriceChangeDetails",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "AnnualIncentive",
                table: "PriceChangeDetails",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "DiscountOnInvoice",
                table: "PriceChangeDetails",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "EarlyPaymentDiscount",
                table: "PriceChangeDetails",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "HeadOfficeOverhead",
                table: "PriceChangeDetails",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "MRPExlusiveOfSalesTax",
                table: "PriceChangeDetails",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "NetCost",
                table: "PriceChangeDetails",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Other1",
                table: "PriceChangeDetails",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Other2",
                table: "PriceChangeDetails",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "SalesTax",
                table: "PriceChangeDetails",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "SellInIncentive",
                table: "PriceChangeDetails",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "SellOutIncentive",
                table: "PriceChangeDetails",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "SlabDiscount",
                table: "PriceChangeDetails",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "SpecialDiscount",
                table: "PriceChangeDetails",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Total",
                table: "PriceChangeDetails",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "TotalDiscount",
                table: "PriceChangeDetails",
                type: "double precision",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "28d92a8b-2a8e-44d3-8666-c0f5053fc5ce", "13413e24-4b43-4fa9-a86b-f12db5688be0" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 9, 16, 6, 31, 35, 241, DateTimeKind.Utc).AddTicks(6683));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AdvanceIncomeTax",
                table: "PriceChangeDetails");

            migrationBuilder.DropColumn(
                name: "AnnualIncentive",
                table: "PriceChangeDetails");

            migrationBuilder.DropColumn(
                name: "DiscountOnInvoice",
                table: "PriceChangeDetails");

            migrationBuilder.DropColumn(
                name: "EarlyPaymentDiscount",
                table: "PriceChangeDetails");

            migrationBuilder.DropColumn(
                name: "HeadOfficeOverhead",
                table: "PriceChangeDetails");

            migrationBuilder.DropColumn(
                name: "MRPExlusiveOfSalesTax",
                table: "PriceChangeDetails");

            migrationBuilder.DropColumn(
                name: "NetCost",
                table: "PriceChangeDetails");

            migrationBuilder.DropColumn(
                name: "Other1",
                table: "PriceChangeDetails");

            migrationBuilder.DropColumn(
                name: "Other2",
                table: "PriceChangeDetails");

            migrationBuilder.DropColumn(
                name: "SalesTax",
                table: "PriceChangeDetails");

            migrationBuilder.DropColumn(
                name: "SellInIncentive",
                table: "PriceChangeDetails");

            migrationBuilder.DropColumn(
                name: "SellOutIncentive",
                table: "PriceChangeDetails");

            migrationBuilder.DropColumn(
                name: "SlabDiscount",
                table: "PriceChangeDetails");

            migrationBuilder.DropColumn(
                name: "SpecialDiscount",
                table: "PriceChangeDetails");

            migrationBuilder.DropColumn(
                name: "Total",
                table: "PriceChangeDetails");

            migrationBuilder.DropColumn(
                name: "TotalDiscount",
                table: "PriceChangeDetails");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "fbe20511-d3c2-4ad0-bf05-b8fff29b58d6", "a7531e41-cf84-4047-88af-ab369511ca4c" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 9, 14, 12, 44, 17, 813, DateTimeKind.Utc).AddTicks(8366));
        }
    }
}
