using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class areaTableUpdate1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "RegionalManagerCode",
                table: "Areas",
                type: "character varying(4)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "1d916db5-b00b-4395-97de-47013b5f17ce", "833685f3-4462-4050-95c2-51e0b6e244bf" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 10, 28, 15, 14, 19, 779, DateTimeKind.Utc).AddTicks(1162));

            migrationBuilder.CreateIndex(
                name: "IX_Areas_RegionalManagerCode",
                table: "Areas",
                column: "RegionalManagerCode");

            migrationBuilder.AddForeignKey(
                name: "FK_Areas_RegionalManagers_RegionalManagerCode",
                table: "Areas",
                column: "RegionalManagerCode",
                principalTable: "RegionalManagers",
                principalColumn: "Code");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Areas_RegionalManagers_RegionalManagerCode",
                table: "Areas");

            migrationBuilder.DropIndex(
                name: "IX_Areas_RegionalManagerCode",
                table: "Areas");

            migrationBuilder.DropColumn(
                name: "RegionalManagerCode",
                table: "Areas");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "68f243b7-77e0-4303-9225-982eda09e1f2", "5ccc372d-e0a3-4520-a224-fe5be5a42789" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 10, 28, 14, 46, 51, 415, DateTimeKind.Utc).AddTicks(614));
        }
    }
}
