using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class updationInUserTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "WebCode",
                table: "UserPriviliges",
                type: "character varying(10)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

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

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Menu",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ChangeLogs",
                table: "AspNetUsers",
                type: "text",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ChangeLogs", "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "[]", "3684d312-bc49-4f4a-af8e-11d19d223d3a", "acac9373-b2f4-44b2-adea-e749abceae67" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 5, 24, 11, 17, 16, 670, DateTimeKind.Utc).AddTicks(5290));

            migrationBuilder.CreateIndex(
                name: "IX_UserPriviliges_WebCode",
                table: "UserPriviliges",
                column: "WebCode");

            migrationBuilder.AddForeignKey(
                name: "FK_UserPriviliges_Menu_WebCode",
                table: "UserPriviliges",
                column: "WebCode",
                principalTable: "Menu",
                principalColumn: "MCode");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserPriviliges_Menu_WebCode",
                table: "UserPriviliges");

            migrationBuilder.DropIndex(
                name: "IX_UserPriviliges_WebCode",
                table: "UserPriviliges");

            migrationBuilder.DropColumn(
                name: "ChangeLogs",
                table: "UserPriviliges");

            migrationBuilder.DropColumn(
                name: "ChangeLogs",
                table: "UserBranches");

            migrationBuilder.DropColumn(
                name: "ChangeLogs",
                table: "AspNetUsers");

            migrationBuilder.AlterColumn<string>(
                name: "WebCode",
                table: "UserPriviliges",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(10)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Menu",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "86b10c7e-eca1-4e45-ab6e-76052ee3fcd0", "34fee85d-e576-447c-a7c4-ce4a74e6717a" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 5, 23, 12, 4, 59, 976, DateTimeKind.Utc).AddTicks(6497));
        }
    }
}
