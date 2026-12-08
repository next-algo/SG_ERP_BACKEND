using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class costFieldsInItem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "AdvanceIncomeTax",
                table: "Items",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "AnnualIncentive",
                table: "Items",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "DiscountOnInvoice",
                table: "Items",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "EarlyPaymentDiscount",
                table: "Items",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "HeadOfficeOverhead",
                table: "Items",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "MRPExlusiveOfSalesTax",
                table: "Items",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "NetCost",
                table: "Items",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Other1",
                table: "Items",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Other2",
                table: "Items",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "SalesTax",
                table: "Items",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "SellInIncentive",
                table: "Items",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "SellOutIncentive",
                table: "Items",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "SlabDiscount",
                table: "Items",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "SpecialDiscount",
                table: "Items",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Total",
                table: "Items",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "TotalDiscount",
                table: "Items",
                type: "double precision",
                nullable: true);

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AdvanceIncomeTax",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "AnnualIncentive",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "DiscountOnInvoice",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "EarlyPaymentDiscount",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "HeadOfficeOverhead",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "MRPExlusiveOfSalesTax",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "NetCost",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "Other1",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "Other2",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "SalesTax",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "SellInIncentive",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "SellOutIncentive",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "SlabDiscount",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "SpecialDiscount",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "Total",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "TotalDiscount",
                table: "Items");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "31e96c0f-168a-4c69-bea7-28892576ee98", "6e2cc840-dfb5-48df-9ce3-edd3289c9815" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 9, 4, 11, 47, 17, 216, DateTimeKind.Utc).AddTicks(2977));
        }
    }
}
