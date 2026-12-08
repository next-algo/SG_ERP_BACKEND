using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class referenceTranColInHeader : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ReferenceTransactionId",
                table: "Headers",
                type: "integer",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "80931d4e-5636-4674-b855-04ae6c52fd60", "6f2c6ba6-8095-4187-8892-0c707dadb8d3" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 11, 28, 8, 10, 50, 667, DateTimeKind.Utc).AddTicks(7943));

            migrationBuilder.CreateIndex(
                name: "IX_Headers_ReferenceTransactionId",
                table: "Headers",
                column: "ReferenceTransactionId");

            migrationBuilder.AddForeignKey(
                name: "FK_Headers_Headers_ReferenceTransactionId",
                table: "Headers",
                column: "ReferenceTransactionId",
                principalTable: "Headers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Headers_Headers_ReferenceTransactionId",
                table: "Headers");

            migrationBuilder.DropIndex(
                name: "IX_Headers_ReferenceTransactionId",
                table: "Headers");

            migrationBuilder.DropColumn(
                name: "ReferenceTransactionId",
                table: "Headers");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "9a71e053-7584-4028-9aa5-f672721ab932", "1746ffc8-aca5-4604-a2ea-31c6d786fac7" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 11, 19, 13, 19, 11, 218, DateTimeKind.Utc).AddTicks(7780));
        }
    }
}
