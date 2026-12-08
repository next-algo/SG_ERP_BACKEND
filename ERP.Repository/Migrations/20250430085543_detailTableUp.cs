using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class detailTableUp : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "Other3",
                table: "Details",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "Other4",
                table: "Details",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "Other5",
                table: "Details",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "QuarterDiscount",
                table: "Details",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "RebateDiscount",
                table: "Details",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "SalesmanCommission",
                table: "Details",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "TourDiscount",
                table: "Details",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Other3",
                table: "Details");

            migrationBuilder.DropColumn(
                name: "Other4",
                table: "Details");

            migrationBuilder.DropColumn(
                name: "Other5",
                table: "Details");

            migrationBuilder.DropColumn(
                name: "QuarterDiscount",
                table: "Details");

            migrationBuilder.DropColumn(
                name: "RebateDiscount",
                table: "Details");

            migrationBuilder.DropColumn(
                name: "SalesmanCommission",
                table: "Details");

            migrationBuilder.DropColumn(
                name: "TourDiscount",
                table: "Details");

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
    }
}
