using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class welfareAmtInHeader : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "GroupId",
                table: "Headers",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "WelfareAmount",
                table: "Headers",
                type: "double precision",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "b2bcf8d1-b010-4922-b620-8759bb36a1e7", "2314a2e6-cb00-4563-8854-ab149df7f31a" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 3, 7, 10, 45, 3, 563, DateTimeKind.Utc).AddTicks(5813));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GroupId",
                table: "Headers");

            migrationBuilder.DropColumn(
                name: "WelfareAmount",
                table: "Headers");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "d84a2b8d-0926-47ef-9cba-39007bd53cef", "dce6c30f-ed40-4bf9-a624-3ce8c6e026f9" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 3, 6, 11, 32, 36, 82, DateTimeKind.Utc).AddTicks(4966));
        }
    }
}
