using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class changeLogTableInCommission : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ChangeLogs",
                table: "CommissionHeaders",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ChangeLogs",
                table: "CommissionDetails",
                type: "text",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "5cfada70-976e-4b37-9edb-481f9206924d", "9ba8bc58-da77-48bf-92e4-d43f7b60f3c5" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 5, 10, 13, 43, 20, 730, DateTimeKind.Utc).AddTicks(3029));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ChangeLogs",
                table: "CommissionHeaders");

            migrationBuilder.DropColumn(
                name: "ChangeLogs",
                table: "CommissionDetails");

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
    }
}
