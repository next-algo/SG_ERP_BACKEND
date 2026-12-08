using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class branchAccCodeInBranch : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Installment_Details_Installment_Headers_Installment_HeaderId",
                table: "Installment_Details");

            migrationBuilder.DropIndex(
                name: "IX_Installment_Details_Installment_HeaderId",
                table: "Installment_Details");

            migrationBuilder.DropColumn(
                name: "Installment_HeaderId",
                table: "Installment_Details");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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

            migrationBuilder.AddColumn<int>(
                name: "Installment_HeaderId",
                table: "Installment_Details",
                type: "integer",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "ebb07901-b87a-43ae-968d-c248df25a999", "76f8643e-2b1b-43a0-9a0b-af049b284dc2" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 12, 23, 12, 38, 14, 755, DateTimeKind.Utc).AddTicks(4579));

            migrationBuilder.CreateIndex(
                name: "IX_Installment_Details_Installment_HeaderId",
                table: "Installment_Details",
                column: "Installment_HeaderId");

            migrationBuilder.AddForeignKey(
                name: "FK_Installment_Details_Installment_Headers_Installment_HeaderId",
                table: "Installment_Details",
                column: "Installment_HeaderId",
                principalTable: "Installment_Headers",
                principalColumn: "Id");
        }
    }
}
