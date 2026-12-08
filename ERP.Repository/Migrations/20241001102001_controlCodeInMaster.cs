using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class controlCodeInMaster : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "ControlCode",
                table: "Masters",
                type: "character varying(4)",
                maxLength: 4,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(3)",
                oldMaxLength: 3,
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "6b9c928b-b2ec-4c31-949a-2756e14510bb", "d951fc63-22d8-4605-a6cc-8ba0e8233ddb" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 10, 1, 10, 19, 59, 628, DateTimeKind.Utc).AddTicks(6600));

            migrationBuilder.CreateIndex(
                name: "IX_Masters_ControlCode",
                table: "Masters",
                column: "ControlCode");

            migrationBuilder.AddForeignKey(
                name: "FK_Masters_Controls_ControlCode",
                table: "Masters",
                column: "ControlCode",
                principalTable: "Controls",
                principalColumn: "Code");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Masters_Controls_ControlCode",
                table: "Masters");

            migrationBuilder.DropIndex(
                name: "IX_Masters_ControlCode",
                table: "Masters");

            migrationBuilder.AlterColumn<string>(
                name: "ControlCode",
                table: "Masters",
                type: "character varying(3)",
                maxLength: 3,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(4)",
                oldMaxLength: 4,
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "6b8b346f-10a7-4da6-8795-b5fff4b89e55", "97ec72ae-5083-4773-a78c-909f7e007927" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 10, 1, 9, 49, 6, 632, DateTimeKind.Utc).AddTicks(4162));
        }
    }
}
