using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class OdrTransUp1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "CashCommission",
                table: "OrderTransactions",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "FixCommission",
                table: "OrderTransactions",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "FixRate",
                table: "OrderTransactions",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "HalafRate",
                table: "OrderTransactions",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "RetailRate",
                table: "OrderTransactions",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "SaleRate",
                table: "OrderTransactions",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "SalemanRate",
                table: "OrderTransactions",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Address1",
                table: "OrderHeaders",
                type: "character varying(40)",
                maxLength: 40,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Address2",
                table: "OrderHeaders",
                type: "character varying(40)",
                maxLength: 40,
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "CashReceived",
                table: "OrderHeaders",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CustomerName",
                table: "OrderHeaders",
                type: "character varying(40)",
                maxLength: 40,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmployeeCode",
                table: "OrderHeaders",
                type: "character varying(3)",
                maxLength: 3,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MobileNumber",
                table: "OrderHeaders",
                type: "character varying(11)",
                maxLength: 11,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PromiseDate",
                table: "OrderHeaders",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "d523dad8-9a03-4682-a2f8-733545207d01", "23401b38-e9bd-43f6-96ed-d990a433b044" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 12, 13, 15, 39, 6, 787, DateTimeKind.Utc).AddTicks(185));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CashCommission",
                table: "OrderTransactions");

            migrationBuilder.DropColumn(
                name: "FixCommission",
                table: "OrderTransactions");

            migrationBuilder.DropColumn(
                name: "FixRate",
                table: "OrderTransactions");

            migrationBuilder.DropColumn(
                name: "HalafRate",
                table: "OrderTransactions");

            migrationBuilder.DropColumn(
                name: "RetailRate",
                table: "OrderTransactions");

            migrationBuilder.DropColumn(
                name: "SaleRate",
                table: "OrderTransactions");

            migrationBuilder.DropColumn(
                name: "SalemanRate",
                table: "OrderTransactions");

            migrationBuilder.DropColumn(
                name: "Address1",
                table: "OrderHeaders");

            migrationBuilder.DropColumn(
                name: "Address2",
                table: "OrderHeaders");

            migrationBuilder.DropColumn(
                name: "CashReceived",
                table: "OrderHeaders");

            migrationBuilder.DropColumn(
                name: "CustomerName",
                table: "OrderHeaders");

            migrationBuilder.DropColumn(
                name: "EmployeeCode",
                table: "OrderHeaders");

            migrationBuilder.DropColumn(
                name: "MobileNumber",
                table: "OrderHeaders");

            migrationBuilder.DropColumn(
                name: "PromiseDate",
                table: "OrderHeaders");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "3af077db-6b10-4d0f-a070-0a8b6ed3e613", "cc2b4e0f-b384-4398-a088-e87f7603a5a4" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 12, 13, 14, 18, 4, 32, DateTimeKind.Utc).AddTicks(4474));
        }
    }
}
