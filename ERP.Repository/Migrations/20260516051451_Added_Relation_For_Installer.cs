using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class Added_Relation_For_Installer : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "InstallerId",
                table: "InstallerHeader",
                type: "integer",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "0bddda6f-87df-49f9-89f5-3f891309dcf9", "74c1f931-80d3-46ea-b0d6-02bad4f53153" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 5, 16, 5, 14, 45, 899, DateTimeKind.Utc).AddTicks(6749));

            migrationBuilder.CreateIndex(
                name: "IX_InstallerHeader_InstallerId",
                table: "InstallerHeader",
                column: "InstallerId");

            migrationBuilder.AddForeignKey(
                name: "FK_InstallerHeader_BasicMaintenances_InstallerId",
                table: "InstallerHeader",
                column: "InstallerId",
                principalTable: "BasicMaintenances",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InstallerHeader_BasicMaintenances_InstallerId",
                table: "InstallerHeader");

            migrationBuilder.DropIndex(
                name: "IX_InstallerHeader_InstallerId",
                table: "InstallerHeader");

            migrationBuilder.DropColumn(
                name: "InstallerId",
                table: "InstallerHeader");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "56252943-69dc-491d-8d4e-66e90dbe2159", "6e43a011-4795-4a39-abe6-d1948bab27e1" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 5, 14, 11, 20, 45, 962, DateTimeKind.Utc).AddTicks(715));
        }
    }
}
