using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class headerStoreCodeAddedup1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "StoreCode",
                table: "Headers",
                type: "character varying(2)",
                maxLength: 2,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "77fa71c2-fdcc-4e5f-bd33-dc636d1cb095", "fb638ee6-f4b8-4b1f-afee-8922f84916c6" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 12, 9, 14, 11, 13, 910, DateTimeKind.Utc).AddTicks(5481));

            migrationBuilder.CreateIndex(
                name: "IX_Headers_StoreCode",
                table: "Headers",
                column: "StoreCode");

            migrationBuilder.AddForeignKey(
                name: "FK_Headers_Stores_StoreCode",
                table: "Headers",
                column: "StoreCode",
                principalTable: "Stores",
                principalColumn: "Code");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Headers_Stores_StoreCode",
                table: "Headers");

            migrationBuilder.DropIndex(
                name: "IX_Headers_StoreCode",
                table: "Headers");

            migrationBuilder.DropColumn(
                name: "StoreCode",
                table: "Headers");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "34c18ec0-8afc-41f5-82a8-81f20cec1db0", "390ea4d9-cff1-4535-a7d3-ec82f270e2a4" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 12, 9, 13, 27, 46, 212, DateTimeKind.Utc).AddTicks(5611));
        }
    }
}
