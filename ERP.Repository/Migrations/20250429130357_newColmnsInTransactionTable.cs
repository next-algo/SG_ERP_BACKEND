using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class newColmnsInTransactionTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "Other3",
                table: "Transactions",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "Other4",
                table: "Transactions",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "Other5",
                table: "Transactions",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "QuarterDiscount",
                table: "Transactions",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "RebateDiscount",
                table: "Transactions",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "SalesmanCommission",
                table: "Transactions",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "TourDiscount",
                table: "Transactions",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Other3",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "Other4",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "Other5",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "QuarterDiscount",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "RebateDiscount",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "SalesmanCommission",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "TourDiscount",
                table: "Transactions");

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
    }
}
