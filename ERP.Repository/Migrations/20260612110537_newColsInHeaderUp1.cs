using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class newColsInHeaderUp1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AccountTitle",
                table: "Headers",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FromBankName",
                table: "Headers",
                type: "text",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "4f84151f-e15c-411e-bcef-2fb39aab7db1", "f7f6570e-ffdf-473a-a918-44c394f800d4" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 6, 12, 11, 5, 35, 394, DateTimeKind.Utc).AddTicks(256));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AccountTitle",
                table: "Headers");

            migrationBuilder.DropColumn(
                name: "FromBankName",
                table: "Headers");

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
    }
}
