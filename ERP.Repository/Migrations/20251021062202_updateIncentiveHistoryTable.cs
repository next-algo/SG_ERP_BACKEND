using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class updateIncentiveHistoryTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_IncentiveHistories_Companies_CompanyCode",
                table: "IncentiveHistories");

            migrationBuilder.DropIndex(
                name: "IX_IncentiveHistories_CompanyCode",
                table: "IncentiveHistories");

            migrationBuilder.DropColumn(
                name: "CompanyCode",
                table: "IncentiveHistories");

            migrationBuilder.DropColumn(
                name: "PurchaseAmount",
                table: "IncentiveHistories");

            migrationBuilder.DropColumn(
                name: "PurchaseQuantity",
                table: "IncentiveHistories");

            migrationBuilder.DropColumn(
                name: "SaleAmount",
                table: "IncentiveHistories");

            migrationBuilder.RenameColumn(
                name: "SaleQuantity",
                table: "IncentiveHistories",
                newName: "Quantity");

            migrationBuilder.AddColumn<string>(
                name: "AccountCode",
                table: "IncentiveHistories",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "DiscountAmount",
                table: "IncentiveHistories",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<int>(
                name: "HeaderId",
                table: "IncentiveHistories",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "IncomeTax",
                table: "IncentiveHistories",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<DateTime>(
                name: "InvoiceDate",
                table: "IncentiveHistories",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "InvoiceNumber",
                table: "IncentiveHistories",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "PurchaseRate",
                table: "IncentiveHistories",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<string>(
                name: "RefOrDO",
                table: "IncentiveHistories",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "SaleRate",
                table: "IncentiveHistories",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "TaxAmount",
                table: "IncentiveHistories",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<DateTime>(
                name: "TransactionDate",
                table: "IncentiveHistories",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "TransactionNumber",
                table: "IncentiveHistories",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Type",
                table: "IncentiveHistories",
                type: "text",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "450e0598-1cd5-4f21-b2bd-d0fe745e76d5", "0cb04a56-d4f0-425f-87a2-8472a7d45cde" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2025, 10, 21, 6, 21, 59, 477, DateTimeKind.Utc).AddTicks(6523));

            migrationBuilder.CreateIndex(
                name: "IX_IncentiveHistories_HeaderId",
                table: "IncentiveHistories",
                column: "HeaderId");

            migrationBuilder.AddForeignKey(
                name: "FK_IncentiveHistories_Headers_HeaderId",
                table: "IncentiveHistories",
                column: "HeaderId",
                principalTable: "Headers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_IncentiveHistories_Headers_HeaderId",
                table: "IncentiveHistories");

            migrationBuilder.DropIndex(
                name: "IX_IncentiveHistories_HeaderId",
                table: "IncentiveHistories");

            migrationBuilder.DropColumn(
                name: "AccountCode",
                table: "IncentiveHistories");

            migrationBuilder.DropColumn(
                name: "DiscountAmount",
                table: "IncentiveHistories");

            migrationBuilder.DropColumn(
                name: "HeaderId",
                table: "IncentiveHistories");

            migrationBuilder.DropColumn(
                name: "IncomeTax",
                table: "IncentiveHistories");

            migrationBuilder.DropColumn(
                name: "InvoiceDate",
                table: "IncentiveHistories");

            migrationBuilder.DropColumn(
                name: "InvoiceNumber",
                table: "IncentiveHistories");

            migrationBuilder.DropColumn(
                name: "PurchaseRate",
                table: "IncentiveHistories");

            migrationBuilder.DropColumn(
                name: "RefOrDO",
                table: "IncentiveHistories");

            migrationBuilder.DropColumn(
                name: "SaleRate",
                table: "IncentiveHistories");

            migrationBuilder.DropColumn(
                name: "TaxAmount",
                table: "IncentiveHistories");

            migrationBuilder.DropColumn(
                name: "TransactionDate",
                table: "IncentiveHistories");

            migrationBuilder.DropColumn(
                name: "TransactionNumber",
                table: "IncentiveHistories");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "IncentiveHistories");

            migrationBuilder.RenameColumn(
                name: "Quantity",
                table: "IncentiveHistories",
                newName: "SaleQuantity");

            migrationBuilder.AddColumn<string>(
                name: "CompanyCode",
                table: "IncentiveHistories",
                type: "character varying(4)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PurchaseAmount",
                table: "IncentiveHistories",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PurchaseQuantity",
                table: "IncentiveHistories",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SaleAmount",
                table: "IncentiveHistories",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "4bab30e6-20f4-452e-a409-f006044fc586", "7eb44903-40e6-4461-a897-ee37a698d61b" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2025, 10, 20, 4, 21, 15, 720, DateTimeKind.Utc).AddTicks(2704));

            migrationBuilder.CreateIndex(
                name: "IX_IncentiveHistories_CompanyCode",
                table: "IncentiveHistories",
                column: "CompanyCode");

            migrationBuilder.AddForeignKey(
                name: "FK_IncentiveHistories_Companies_CompanyCode",
                table: "IncentiveHistories",
                column: "CompanyCode",
                principalTable: "Companies",
                principalColumn: "Code");
        }
    }
}
