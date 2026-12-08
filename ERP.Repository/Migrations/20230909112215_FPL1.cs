using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class FPL1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FranchiseCode",
                table: "FranchisePriceChangeHeaders",
                type: "character varying(2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FranchiseCode",
                table: "FranchisePriceChangeDetails",
                type: "character varying(2)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "3fff7a5d-5bd8-44f6-8dbe-479d854e8c00", "36cd6303-6c81-48df-8865-0174dfe985c5" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 9, 9, 11, 22, 14, 831, DateTimeKind.Utc).AddTicks(5507));

            migrationBuilder.CreateIndex(
                name: "IX_FranchisePriceChangeHeaders_FranchiseCode",
                table: "FranchisePriceChangeHeaders",
                column: "FranchiseCode");

            migrationBuilder.CreateIndex(
                name: "IX_FranchisePriceChangeDetails_FranchiseCode",
                table: "FranchisePriceChangeDetails",
                column: "FranchiseCode");

            migrationBuilder.AddForeignKey(
                name: "FK_FranchisePriceChangeDetails_Franchises_FranchiseCode",
                table: "FranchisePriceChangeDetails",
                column: "FranchiseCode",
                principalTable: "Franchises",
                principalColumn: "Code");

            migrationBuilder.AddForeignKey(
                name: "FK_FranchisePriceChangeHeaders_Franchises_FranchiseCode",
                table: "FranchisePriceChangeHeaders",
                column: "FranchiseCode",
                principalTable: "Franchises",
                principalColumn: "Code");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FranchisePriceChangeDetails_Franchises_FranchiseCode",
                table: "FranchisePriceChangeDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_FranchisePriceChangeHeaders_Franchises_FranchiseCode",
                table: "FranchisePriceChangeHeaders");

            migrationBuilder.DropIndex(
                name: "IX_FranchisePriceChangeHeaders_FranchiseCode",
                table: "FranchisePriceChangeHeaders");

            migrationBuilder.DropIndex(
                name: "IX_FranchisePriceChangeDetails_FranchiseCode",
                table: "FranchisePriceChangeDetails");

            migrationBuilder.DropColumn(
                name: "FranchiseCode",
                table: "FranchisePriceChangeHeaders");

            migrationBuilder.DropColumn(
                name: "FranchiseCode",
                table: "FranchisePriceChangeDetails");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "19a6f7a9-3bd2-475d-a6af-30f1f7ead128", "e33faaae-d5db-4cfa-b2ee-bb5f1850a2cd" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 9, 9, 11, 10, 53, 303, DateTimeKind.Utc).AddTicks(6352));
        }
    }
}
