using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class updateInCalculatedCol : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<double>(
                name: "CalculatedActualRate",
                table: "Transactions",
                type: "double precision",
                nullable: false,
                computedColumnSql: "\"PurchaseRate\" + \"HeadOfficeOverhead\" - (\"EarlyPaymentDiscount\" + \"RebateDiscount\" + \"SpecialDiscount\" + \"SlabDiscount\" + \"SellInIncentive\" + \"SellOutIncentive\" + \"QuarterDiscount\" + \"TourDiscount\" + \"Other1\" + \"Other2\" + \"Other3\" + \"Other4\" + \"Other5\" + \"AnnualIncentive\")",
                stored: true,
                oldClrType: typeof(double),
                oldType: "double precision",
                oldComputedColumnSql: "\"PurchaseRate\" + \"HeadOfficeOverhead\" - (\"EarlyPaymentDiscount\" + \"SpecialDiscount\" + \"SlabDiscount\" + \"SellInIncentive\" + \"SellOutIncentive\" + \"Other1\" + \"Other2\" + \"AnnualIncentive\")",
                oldStored: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "0a0db9c3-296b-4c59-a36c-4a931a888ac3", "a22474c1-029c-47c0-b8c8-367ad0207549" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2025, 4, 29, 13, 9, 1, 670, DateTimeKind.Utc).AddTicks(2997));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<double>(
                name: "CalculatedActualRate",
                table: "Transactions",
                type: "double precision",
                nullable: false,
                computedColumnSql: "\"PurchaseRate\" + \"HeadOfficeOverhead\" - (\"EarlyPaymentDiscount\" + \"SpecialDiscount\" + \"SlabDiscount\" + \"SellInIncentive\" + \"SellOutIncentive\" + \"Other1\" + \"Other2\" + \"AnnualIncentive\")",
                stored: true,
                oldClrType: typeof(double),
                oldType: "double precision",
                oldComputedColumnSql: "\"PurchaseRate\" + \"HeadOfficeOverhead\" - (\"EarlyPaymentDiscount\" + \"RebateDiscount\" + \"SpecialDiscount\" + \"SlabDiscount\" + \"SellInIncentive\" + \"SellOutIncentive\" + \"QuarterDiscount\" + \"TourDiscount\" + \"Other1\" + \"Other2\" + \"Other3\" + \"Other4\" + \"Other5\" + \"AnnualIncentive\")",
                oldStored: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "bd128826-64ca-4880-b7d2-89e92b66b69f", "12878bf0-7558-4d3c-a801-563a4b99d633" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2025, 4, 29, 13, 3, 54, 353, DateTimeKind.Utc).AddTicks(5329));
        }
    }
}
