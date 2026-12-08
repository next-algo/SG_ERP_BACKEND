using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class incentiveWork : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "IncentiveAbbreviation",
                table: "Companies",
                type: "character varying(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IncentiveCreditCode",
                table: "Companies",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IncentiveDebitCode",
                table: "Companies",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IncentiveAbbreviation",
                table: "Categories",
                type: "character varying(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "a138f1bd-fc67-4aca-a584-7e8985c0cbd3", "06bd1f52-940b-4e49-a6ad-e9aea5bcc6db" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2025, 6, 17, 9, 6, 10, 218, DateTimeKind.Utc).AddTicks(9181));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IncentiveAbbreviation",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "IncentiveCreditCode",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "IncentiveDebitCode",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "IncentiveAbbreviation",
                table: "Categories");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "06f4983a-61ae-4da2-ba81-6ad3e16c137e", "85fcc5d6-2d9d-4372-88f1-6cb10bbbde25" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2025, 6, 4, 12, 2, 11, 922, DateTimeKind.Utc).AddTicks(4244));
        }
    }
}
