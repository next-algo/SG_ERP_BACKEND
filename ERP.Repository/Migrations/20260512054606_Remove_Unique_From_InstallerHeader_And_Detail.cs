using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class Remove_Unique_From_InstallerHeader_And_Detail : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_InstallerHeader_TransactionNumber",
                table: "InstallerHeader");

            migrationBuilder.DropIndex(
                name: "IX_InstallerDetails_TransactionNumber",
                table: "InstallerDetails");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "df43618e-3af8-40ce-8d7c-58f848550583", "020aac34-3d34-4142-a0e7-f8752ff2abd1" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 5, 12, 5, 46, 4, 144, DateTimeKind.Utc).AddTicks(7762));

            migrationBuilder.CreateIndex(
                name: "IX_InstallerHeader_TransactionNumber",
                table: "InstallerHeader",
                column: "TransactionNumber");

            migrationBuilder.CreateIndex(
                name: "IX_InstallerDetails_TransactionNumber",
                table: "InstallerDetails",
                column: "TransactionNumber");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_InstallerHeader_TransactionNumber",
                table: "InstallerHeader");

            migrationBuilder.DropIndex(
                name: "IX_InstallerDetails_TransactionNumber",
                table: "InstallerDetails");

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
                name: "IX_InstallerHeader_TransactionNumber",
                table: "InstallerHeader",
                column: "TransactionNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_InstallerDetails_TransactionNumber",
                table: "InstallerDetails",
                column: "TransactionNumber",
                unique: true);
        }
    }
}
