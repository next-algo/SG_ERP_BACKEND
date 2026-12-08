using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class addOneToManyInHeader : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "RefrenceCode",
                table: "Headers",
                newName: "ReferenceCode");

            migrationBuilder.AddColumn<int>(
                name: "HeaderId",
                table: "Transactions",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "HeaderId",
                table: "Ledgers",
                type: "integer",
                nullable: true);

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

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_HeaderId",
                table: "Transactions",
                column: "HeaderId");

            migrationBuilder.CreateIndex(
                name: "IX_Ledgers_HeaderId",
                table: "Ledgers",
                column: "HeaderId");

            migrationBuilder.AddForeignKey(
                name: "FK_Ledgers_Headers_HeaderId",
                table: "Ledgers",
                column: "HeaderId",
                principalTable: "Headers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Transactions_Headers_HeaderId",
                table: "Transactions",
                column: "HeaderId",
                principalTable: "Headers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Ledgers_Headers_HeaderId",
                table: "Ledgers");

            migrationBuilder.DropForeignKey(
                name: "FK_Transactions_Headers_HeaderId",
                table: "Transactions");

            migrationBuilder.DropIndex(
                name: "IX_Transactions_HeaderId",
                table: "Transactions");

            migrationBuilder.DropIndex(
                name: "IX_Ledgers_HeaderId",
                table: "Ledgers");

            migrationBuilder.DropColumn(
                name: "HeaderId",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "HeaderId",
                table: "Ledgers");

            migrationBuilder.RenameColumn(
                name: "ReferenceCode",
                table: "Headers",
                newName: "RefrenceCode");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "ec7fb350-1a5b-49cc-aaf8-98d963ae72eb", "49283e84-d0a2-4c81-b244-dd18e55abca4" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 8, 2, 11, 3, 35, 477, DateTimeKind.Utc).AddTicks(1076));
        }
    }
}
