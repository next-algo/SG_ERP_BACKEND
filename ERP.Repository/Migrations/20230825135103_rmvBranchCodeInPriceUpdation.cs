using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class rmvBranchCodeInPriceUpdation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "fc05f09c-0be1-407d-9f4d-ff03f95a7eae", "6645c196-be97-4ef0-a887-8145a3c1a2d6" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 8, 25, 13, 51, 3, 321, DateTimeKind.Utc).AddTicks(9750));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "e7fe0863-7399-45c8-89b6-5fbbcb59c689", "a342c755-0306-4de8-acc1-ecc9d96d6ab1" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 8, 23, 13, 11, 17, 576, DateTimeKind.Utc).AddTicks(1587));
        }
    }
}
