using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class Fields_Added_In_InstallerHeaderAndDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BranchCode",
                table: "InstallerDetails",
                type: "character varying(4)",
                maxLength: 4,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "TransactionDate",
                table: "InstallerDetails",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "TransactionNumber",
                table: "InstallerDetails",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "b22505df-0f46-4381-8989-f6e2a2bd885b", "f0f97d4c-1c5a-4fdb-bf13-011533ba4d69" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 5, 11, 11, 55, 29, 900, DateTimeKind.Utc).AddTicks(3023));

            migrationBuilder.CreateIndex(
                name: "IX_InstallerDetails_BranchCode",
                table: "InstallerDetails",
                column: "BranchCode");

            migrationBuilder.CreateIndex(
                name: "IX_InstallerDetails_TransactionNumber",
                table: "InstallerDetails",
                column: "TransactionNumber",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_InstallerDetails_Branches_BranchCode",
                table: "InstallerDetails",
                column: "BranchCode",
                principalTable: "Branches",
                principalColumn: "Code");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InstallerDetails_Branches_BranchCode",
                table: "InstallerDetails");

            migrationBuilder.DropIndex(
                name: "IX_InstallerDetails_BranchCode",
                table: "InstallerDetails");

            migrationBuilder.DropIndex(
                name: "IX_InstallerDetails_TransactionNumber",
                table: "InstallerDetails");

            migrationBuilder.DropColumn(
                name: "BranchCode",
                table: "InstallerDetails");

            migrationBuilder.DropColumn(
                name: "TransactionDate",
                table: "InstallerDetails");

            migrationBuilder.DropColumn(
                name: "TransactionNumber",
                table: "InstallerDetails");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "789b64ca-51a2-4c8f-aa6f-858085ef1d9c", "4c37329c-e094-4fa2-b976-042cbdf18b28" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 5, 11, 9, 59, 47, 794, DateTimeKind.Utc).AddTicks(6056));
        }
    }
}
