using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class spellCorrection : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Headers_Branches_CompanyCode",
                table: "Headers");

            migrationBuilder.RenameColumn(
                name: "RefrenceCode",
                table: "Transactions",
                newName: "ReferenceCode");

            migrationBuilder.RenameColumn(
                name: "CompanyCode",
                table: "Headers",
                newName: "BranchCode");

            migrationBuilder.RenameIndex(
                name: "IX_Headers_CompanyCode",
                table: "Headers",
                newName: "IX_Headers_BranchCode");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "ea491c6c-cd12-4217-9ada-4c6bc630485b", "bb5f8c2c-a605-4b2d-81c3-13bc1c8767b7" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 8, 7, 8, 5, 40, 565, DateTimeKind.Utc).AddTicks(5481));

            migrationBuilder.AddForeignKey(
                name: "FK_Headers_Branches_BranchCode",
                table: "Headers",
                column: "BranchCode",
                principalTable: "Branches",
                principalColumn: "Code");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Headers_Branches_BranchCode",
                table: "Headers");

            migrationBuilder.RenameColumn(
                name: "ReferenceCode",
                table: "Transactions",
                newName: "RefrenceCode");

            migrationBuilder.RenameColumn(
                name: "BranchCode",
                table: "Headers",
                newName: "CompanyCode");

            migrationBuilder.RenameIndex(
                name: "IX_Headers_BranchCode",
                table: "Headers",
                newName: "IX_Headers_CompanyCode");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "69adee7a-76bd-487d-ac34-e2b6f2bc735e", "ed9d3ee2-70fe-45ea-993e-da110645578b" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 8, 3, 12, 41, 56, 521, DateTimeKind.Utc).AddTicks(3839));

            migrationBuilder.AddForeignKey(
                name: "FK_Headers_Branches_CompanyCode",
                table: "Headers",
                column: "CompanyCode",
                principalTable: "Branches",
                principalColumn: "Code");
        }
    }
}
