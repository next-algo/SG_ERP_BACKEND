using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class changeLogTableInQuotation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ChangeLogs",
                table: "Quotation_Header",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ChangeLogs",
                table: "Quotation_Detail",
                type: "text",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "d17104d6-fb0d-4945-a702-a3d123f6ff35", "769ed25a-1d3e-48d3-9398-85af0ba4d92d" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 5, 10, 11, 51, 17, 106, DateTimeKind.Utc).AddTicks(9417));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ChangeLogs",
                table: "Quotation_Header");

            migrationBuilder.DropColumn(
                name: "ChangeLogs",
                table: "Quotation_Detail");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "dff560d8-5d36-4eb2-b015-00d7d432aec4", "042488cc-b3e9-4ccd-9e4b-47833eb8c854" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 5, 9, 9, 34, 54, 780, DateTimeKind.Utc).AddTicks(2840));
        }
    }
}
