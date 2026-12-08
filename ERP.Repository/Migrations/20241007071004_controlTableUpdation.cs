using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class controlTableUpdation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CompanyCode",
                table: "Controls",
                type: "character varying(4)",
                maxLength: 4,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "853b66dd-ea10-4a6e-8947-377683e0f431", "00bb5d8a-efae-47ee-b50e-b6a22ec13cce" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 10, 7, 7, 10, 1, 79, DateTimeKind.Utc).AddTicks(6059));

            migrationBuilder.CreateIndex(
                name: "IX_Controls_CompanyCode",
                table: "Controls",
                column: "CompanyCode");

            migrationBuilder.AddForeignKey(
                name: "FK_Controls_Companies_CompanyCode",
                table: "Controls",
                column: "CompanyCode",
                principalTable: "Companies",
                principalColumn: "Code");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Controls_Companies_CompanyCode",
                table: "Controls");

            migrationBuilder.DropIndex(
                name: "IX_Controls_CompanyCode",
                table: "Controls");

            migrationBuilder.DropColumn(
                name: "CompanyCode",
                table: "Controls");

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
        }
    }
}
