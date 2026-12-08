using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class calculatedActualRateColInTransUp3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "CalculatedActualRate",
                table: "Transactions",
                type: "double precision",
                nullable: false,
                computedColumnSql: "\"PurchaseRate\" + \"HeadOfficeOverhead\" - (\"EarlyPaymentDiscount\" + \"SpecialDiscount\" + \"SlabDiscount\" + \"SellInIncentive\" + \"SellOutIncentive\" + \"Other1\" + \"Other2\" + \"AnnualIncentive\")",
                stored: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "86096dce-1d34-4d5b-9122-2657ebe70889", "a280ed84-3cca-43f4-a4aa-e866a28f89c9" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2025, 3, 7, 11, 27, 11, 148, DateTimeKind.Utc).AddTicks(8517));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CalculatedActualRate",
                table: "Transactions");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "f3947a9e-f700-4599-bf40-c8aa19eeaea4", "321eecd0-1aae-46f7-9f98-5be4bf4b7d18" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2025, 3, 7, 11, 21, 16, 672, DateTimeKind.Utc).AddTicks(2951));
        }
    }
}
