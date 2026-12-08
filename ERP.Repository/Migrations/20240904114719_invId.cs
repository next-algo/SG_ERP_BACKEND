using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class invId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "InvoiceId",
                table: "Headers",
                type: "integer",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "31e96c0f-168a-4c69-bea7-28892576ee98", "6e2cc840-dfb5-48df-9ce3-edd3289c9815" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 9, 4, 11, 47, 17, 216, DateTimeKind.Utc).AddTicks(2977));

            migrationBuilder.CreateIndex(
                name: "IX_Headers_InvoiceId",
                table: "Headers",
                column: "InvoiceId");

            migrationBuilder.AddForeignKey(
                name: "FK_Headers_Headers_InvoiceId",
                table: "Headers",
                column: "InvoiceId",
                principalTable: "Headers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Headers_Headers_InvoiceId",
                table: "Headers");

            migrationBuilder.DropIndex(
                name: "IX_Headers_InvoiceId",
                table: "Headers");

            migrationBuilder.DropColumn(
                name: "InvoiceId",
                table: "Headers");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "1195c945-1dc6-42d6-9071-7a4e1ad9ccbb", "771c6176-1bfb-4ae7-aac6-cd5bc90883e6" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 8, 30, 9, 12, 23, 194, DateTimeKind.Utc).AddTicks(4351));
        }
    }
}
