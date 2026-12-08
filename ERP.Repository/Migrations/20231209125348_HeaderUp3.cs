using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class HeaderUp3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateOnly>(
                name: "IssueDate",
                table: "Headers",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IssueNumber",
                table: "Headers",
                type: "character varying(6)",
                maxLength: 6,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "03609d3d-23d7-4df0-b5f5-d8079a0e426f", "17b59fd0-bd76-4f60-938d-10f18ef77a58" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 12, 9, 12, 53, 48, 305, DateTimeKind.Utc).AddTicks(4750));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IssueDate",
                table: "Headers");

            migrationBuilder.DropColumn(
                name: "IssueNumber",
                table: "Headers");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "28d54d20-34cb-41ab-9a8a-2cccf7bbc79c", "a1c588f0-f8b6-45a1-b6af-d0fe0554dc5a" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 12, 8, 15, 39, 21, 455, DateTimeKind.Utc).AddTicks(8697));
        }
    }
}
