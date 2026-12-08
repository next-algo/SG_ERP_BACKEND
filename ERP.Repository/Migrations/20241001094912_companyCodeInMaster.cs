using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class companyCodeInMaster : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ChangeLogs",
                table: "Masters",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CompanyCode",
                table: "Masters",
                type: "character varying(4)",
                maxLength: 4,
                nullable: true);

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

            migrationBuilder.CreateIndex(
                name: "IX_Masters_CompanyCode",
                table: "Masters",
                column: "CompanyCode");

            migrationBuilder.AddForeignKey(
                name: "FK_Masters_Companies_CompanyCode",
                table: "Masters",
                column: "CompanyCode",
                principalTable: "Companies",
                principalColumn: "Code");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Masters_Companies_CompanyCode",
                table: "Masters");

            migrationBuilder.DropIndex(
                name: "IX_Masters_CompanyCode",
                table: "Masters");

            migrationBuilder.DropColumn(
                name: "ChangeLogs",
                table: "Masters");

            migrationBuilder.DropColumn(
                name: "CompanyCode",
                table: "Masters");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "59e6df99-8890-471b-b7f5-ae3582831778", "dcd9e648-0618-4894-a63f-54040b09fa4b" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 9, 16, 10, 19, 51, 528, DateTimeKind.Utc).AddTicks(7100));
        }
    }
}
