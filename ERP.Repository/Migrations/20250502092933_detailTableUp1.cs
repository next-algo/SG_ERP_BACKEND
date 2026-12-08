using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class detailTableUp1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "CashCommission",
                table: "Details",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "FixCommission",
                table: "Details",
                type: "double precision",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "ab3d3e29-b6d1-408a-b311-ade22c3787c2", "098f056c-bebd-4b7a-8afa-2fad1c82932c" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2025, 5, 2, 9, 29, 30, 575, DateTimeKind.Utc).AddTicks(5662));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CashCommission",
                table: "Details");

            migrationBuilder.DropColumn(
                name: "FixCommission",
                table: "Details");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "28b4ae09-eea9-4e8f-ba49-53227c797770", "3db1acbc-67a0-4f79-bd08-a89324dc6b4e" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2025, 4, 30, 8, 55, 39, 327, DateTimeKind.Utc).AddTicks(4609));
        }
    }
}
