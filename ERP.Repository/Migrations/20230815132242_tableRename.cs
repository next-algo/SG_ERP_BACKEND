using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class tableRename : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PriceChangeDetails_PriceChangeHeader_PriceChangeHeaderId",
                table: "PriceChangeDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_PriceChangeHeader_Branches_BranchCode",
                table: "PriceChangeHeader");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PriceChangeHeader",
                table: "PriceChangeHeader");

            migrationBuilder.RenameTable(
                name: "PriceChangeHeader",
                newName: "PriceChangeHeaders");

            migrationBuilder.RenameIndex(
                name: "IX_PriceChangeHeader_BranchCode",
                table: "PriceChangeHeaders",
                newName: "IX_PriceChangeHeaders_BranchCode");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PriceChangeHeaders",
                table: "PriceChangeHeaders",
                column: "Id");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "9204ecf5-8cbc-46fb-b888-6b230dd59c24", "36900c64-0d10-4240-9d23-3b51741bc1fa" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 8, 15, 13, 22, 42, 608, DateTimeKind.Utc).AddTicks(5546));

            migrationBuilder.AddForeignKey(
                name: "FK_PriceChangeDetails_PriceChangeHeaders_PriceChangeHeaderId",
                table: "PriceChangeDetails",
                column: "PriceChangeHeaderId",
                principalTable: "PriceChangeHeaders",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PriceChangeHeaders_Branches_BranchCode",
                table: "PriceChangeHeaders",
                column: "BranchCode",
                principalTable: "Branches",
                principalColumn: "Code");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PriceChangeDetails_PriceChangeHeaders_PriceChangeHeaderId",
                table: "PriceChangeDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_PriceChangeHeaders_Branches_BranchCode",
                table: "PriceChangeHeaders");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PriceChangeHeaders",
                table: "PriceChangeHeaders");

            migrationBuilder.RenameTable(
                name: "PriceChangeHeaders",
                newName: "PriceChangeHeader");

            migrationBuilder.RenameIndex(
                name: "IX_PriceChangeHeaders_BranchCode",
                table: "PriceChangeHeader",
                newName: "IX_PriceChangeHeader_BranchCode");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PriceChangeHeader",
                table: "PriceChangeHeader",
                column: "Id");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "a5442dca-910f-46b2-b671-529887957089", "b589c4c7-e28d-4127-9dac-2c3f47908186" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 8, 15, 12, 44, 21, 486, DateTimeKind.Utc).AddTicks(3937));

            migrationBuilder.AddForeignKey(
                name: "FK_PriceChangeDetails_PriceChangeHeader_PriceChangeHeaderId",
                table: "PriceChangeDetails",
                column: "PriceChangeHeaderId",
                principalTable: "PriceChangeHeader",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PriceChangeHeader_Branches_BranchCode",
                table: "PriceChangeHeader",
                column: "BranchCode",
                principalTable: "Branches",
                principalColumn: "Code");
        }
    }
}
