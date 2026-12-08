using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class branchTableUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Branches_Masters_BranchAccountInHeadOfficeId",
                table: "Branches");

            migrationBuilder.DropIndex(
                name: "IX_Branches_BranchAccountInHeadOfficeId",
                table: "Branches");

            migrationBuilder.DropColumn(
                name: "BranchAccountInHeadOfficeId",
                table: "Branches");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "0beff5f7-fb08-42c5-9c3a-15c394aec92e", "c4ad0dd9-8cdc-4e03-9e98-436040e9afa5" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 1, 20, 7, 44, 32, 706, DateTimeKind.Utc).AddTicks(8384));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BranchAccountInHeadOfficeId",
                table: "Branches",
                type: "integer",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "8b09aadb-39c6-4648-8239-33979342f914", "ab2bc10a-547c-49cf-bc4e-300af1317727" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                columns: new[] { "BranchAccountInHeadOfficeId", "CreationDate" },
                values: new object[] { null, new DateTime(2024, 1, 19, 9, 56, 32, 999, DateTimeKind.Utc).AddTicks(1850) });

            migrationBuilder.CreateIndex(
                name: "IX_Branches_BranchAccountInHeadOfficeId",
                table: "Branches",
                column: "BranchAccountInHeadOfficeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Branches_Masters_BranchAccountInHeadOfficeId",
                table: "Branches",
                column: "BranchAccountInHeadOfficeId",
                principalTable: "Masters",
                principalColumn: "Id");
        }
    }
}
