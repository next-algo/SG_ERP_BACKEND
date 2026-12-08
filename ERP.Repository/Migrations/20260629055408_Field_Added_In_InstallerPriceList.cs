using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class Field_Added_In_InstallerPriceList : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CategoryCode",
                table: "InstallerPriceList",
                type: "character varying(4)",
                maxLength: 4,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "d4e46fc7-1f1f-46d2-bad6-3edd35353f4a", "0c568024-7bd0-425a-b0e5-89c33592bc6f" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 6, 29, 5, 54, 5, 302, DateTimeKind.Utc).AddTicks(886));

            migrationBuilder.CreateIndex(
                name: "IX_InstallerPriceList_CategoryCode",
                table: "InstallerPriceList",
                column: "CategoryCode");

            migrationBuilder.AddForeignKey(
                name: "FK_InstallerPriceList_Categories_CategoryCode",
                table: "InstallerPriceList",
                column: "CategoryCode",
                principalTable: "Categories",
                principalColumn: "Code");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InstallerPriceList_Categories_CategoryCode",
                table: "InstallerPriceList");

            migrationBuilder.DropIndex(
                name: "IX_InstallerPriceList_CategoryCode",
                table: "InstallerPriceList");

            migrationBuilder.DropColumn(
                name: "CategoryCode",
                table: "InstallerPriceList");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "475aa860-edf0-4cda-8d2e-28dd1ae10fa2", "f108228c-d314-4cb5-b1ef-375f1849d9fa" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 6, 29, 5, 15, 37, 323, DateTimeKind.Utc).AddTicks(7377));
        }
    }
}
