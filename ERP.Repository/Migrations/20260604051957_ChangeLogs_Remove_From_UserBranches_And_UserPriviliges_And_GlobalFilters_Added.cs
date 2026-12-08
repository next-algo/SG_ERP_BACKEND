using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class ChangeLogs_Remove_From_UserBranches_And_UserPriviliges_And_GlobalFilters_Added : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ChangeLogs",
                table: "UserPriviliges");

            migrationBuilder.DropColumn(
                name: "ChangeLogs",
                table: "UserBranches");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "305a3be9-511d-4a8d-9201-2bcd9fc4f5a9", "6d244213-7527-4453-bee4-bf647f6a24e8" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 6, 4, 5, 19, 51, 174, DateTimeKind.Utc).AddTicks(9138));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ChangeLogs",
                table: "UserPriviliges",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ChangeLogs",
                table: "UserBranches",
                type: "text",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "3684d312-bc49-4f4a-af8e-11d19d223d3a", "acac9373-b2f4-44b2-adea-e749abceae67" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 5, 24, 11, 17, 16, 670, DateTimeKind.Utc).AddTicks(5290));
        }
    }
}
