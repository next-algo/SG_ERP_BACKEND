using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class updateTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "DiscountAmount",
                table: "Transactions",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "FurtherTax",
                table: "Transactions",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "IncludingTax",
                table: "Transactions",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<DateTime>(
                name: "OrderDate",
                table: "Transactions",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OrderNumber",
                table: "Transactions",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "TaxAmount",
                table: "Transactions",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<int>(
                name: "CreditDay",
                table: "Headers",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GSTInv",
                table: "Headers",
                type: "character varying(40)",
                maxLength: 40,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "InvDate",
                table: "Headers",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "OrderDate",
                table: "Headers",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OrderNumber",
                table: "Headers",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReferenceDescription",
                table: "Headers",
                type: "character varying(40)",
                maxLength: 40,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "STN",
                table: "Headers",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "a71d476b-bc16-4cfa-a743-d6bc3d1c3c09", "7d0835fa-20a6-4a2c-9b65-8b950721f2a3" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 12, 13, 6, 17, 4, 924, DateTimeKind.Utc).AddTicks(9546));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DiscountAmount",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "FurtherTax",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "IncludingTax",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "OrderDate",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "OrderNumber",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "TaxAmount",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "CreditDay",
                table: "Headers");

            migrationBuilder.DropColumn(
                name: "GSTInv",
                table: "Headers");

            migrationBuilder.DropColumn(
                name: "InvDate",
                table: "Headers");

            migrationBuilder.DropColumn(
                name: "OrderDate",
                table: "Headers");

            migrationBuilder.DropColumn(
                name: "OrderNumber",
                table: "Headers");

            migrationBuilder.DropColumn(
                name: "ReferenceDescription",
                table: "Headers");

            migrationBuilder.DropColumn(
                name: "STN",
                table: "Headers");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "8437d80f-610d-4b1f-a7ff-81baa4fcc129", "dc7fa963-67a4-4452-90c9-79f3738493e6" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 12, 12, 7, 53, 24, 43, DateTimeKind.Utc).AddTicks(700));
        }
    }
}
