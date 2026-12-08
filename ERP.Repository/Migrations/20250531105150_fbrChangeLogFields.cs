using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class fbrChangeLogFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FBRLogs",
                table: "Headers",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RetryCount",
                table: "Headers",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "RetryDate",
                table: "Headers",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "SendToFBR",
                table: "Headers",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "04d653db-3522-41fb-820f-c0e0873f6c8d", "96869e51-bfd6-4cc8-8e9f-8eca0f1c534d" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2025, 5, 31, 10, 51, 48, 124, DateTimeKind.Utc).AddTicks(1900));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FBRLogs",
                table: "Headers");

            migrationBuilder.DropColumn(
                name: "RetryCount",
                table: "Headers");

            migrationBuilder.DropColumn(
                name: "RetryDate",
                table: "Headers");

            migrationBuilder.DropColumn(
                name: "SendToFBR",
                table: "Headers");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "404285a1-f748-47bd-9500-f6aa12fff21a", "9978ccd2-768a-472c-9e40-0c2e2acfb76e" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2025, 5, 27, 11, 30, 12, 419, DateTimeKind.Utc).AddTicks(2778));
        }
    }
}
