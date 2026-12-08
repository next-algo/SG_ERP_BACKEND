using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class newColsInPriceTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "BMTurnoverPercentage_Part1",
                table: "Transactions",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "BMTurnoverPercentage_Part2",
                table: "Transactions",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "SMTurnoverPercentage",
                table: "Transactions",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "BMTurnoverPercentage_Part1",
                table: "PriceChangeDetails",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "SMTurnoverPercentage",
                table: "PriceChangeDetails",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "BMTurnoverPercentage_Part1",
                table: "Items",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "SMTurnoverPercentage",
                table: "Items",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "BMTurnoverPercentage_Part2",
                table: "Branches",
                type: "double precision",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "0694d50f-fc12-4984-b510-355faedb6d5a", "21ef051c-0b33-4480-8e37-1101c9e8996c" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                columns: new[] { "BMTurnoverPercentage_Part2", "CreationDate" },
                values: new object[] { null, new DateTime(2026, 4, 3, 11, 42, 7, 637, DateTimeKind.Utc).AddTicks(7865) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BMTurnoverPercentage_Part1",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "BMTurnoverPercentage_Part2",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "SMTurnoverPercentage",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "BMTurnoverPercentage_Part1",
                table: "PriceChangeDetails");

            migrationBuilder.DropColumn(
                name: "SMTurnoverPercentage",
                table: "PriceChangeDetails");

            migrationBuilder.DropColumn(
                name: "BMTurnoverPercentage_Part1",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "SMTurnoverPercentage",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "BMTurnoverPercentage_Part2",
                table: "Branches");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "8edcf1d0-2652-4c0a-8882-75643003dcd7", "b8051cae-49f9-4440-92cd-4acc90b21616" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 3, 13, 5, 43, 5, 478, DateTimeKind.Utc).AddTicks(6256));
        }
    }
}
