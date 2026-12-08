using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class turnoverFieldsInDetail : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "BMTurnoverPercentage_Part1",
                table: "Details",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "BMTurnoverPercentage_Part2",
                table: "Details",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "SMTurnoverPercentage",
                table: "Details",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "14187efa-a427-4861-8c9f-6ea713b5383f", "34bb4671-799d-4c1b-8c1f-93d26786558f" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 4, 7, 9, 38, 34, 144, DateTimeKind.Utc).AddTicks(9459));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BMTurnoverPercentage_Part1",
                table: "Details");

            migrationBuilder.DropColumn(
                name: "BMTurnoverPercentage_Part2",
                table: "Details");

            migrationBuilder.DropColumn(
                name: "SMTurnoverPercentage",
                table: "Details");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "7c69ac56-4eaf-41e6-8b70-1fcbf5456877", "f297e085-c10d-4b99-9de2-8ef90776f3b3" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 4, 7, 5, 17, 56, 563, DateTimeKind.Utc).AddTicks(3947));
        }
    }
}
