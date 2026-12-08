using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class controlCodeInCompanyTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ControlCode",
                table: "Companies",
                type: "character varying(4)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "cc506540-f522-47c2-9a00-4175c6aaf0f9", "eb68caba-1d24-4d45-97e8-c432a0dcfe45" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 10, 28, 9, 36, 34, 547, DateTimeKind.Utc).AddTicks(4779));

            migrationBuilder.CreateIndex(
                name: "IX_Companies_ControlCode",
                table: "Companies",
                column: "ControlCode");

            migrationBuilder.AddForeignKey(
                name: "FK_Companies_Controls_ControlCode",
                table: "Companies",
                column: "ControlCode",
                principalTable: "Controls",
                principalColumn: "Code");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Companies_Controls_ControlCode",
                table: "Companies");

            migrationBuilder.DropIndex(
                name: "IX_Companies_ControlCode",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "ControlCode",
                table: "Companies");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "48e2c3a7-a3d7-421b-8294-5d7ae7d35ff0", "a440a0df-b977-4ce9-9f67-accdb524d973" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 10, 25, 12, 19, 14, 551, DateTimeKind.Utc).AddTicks(4402));
        }
    }
}
