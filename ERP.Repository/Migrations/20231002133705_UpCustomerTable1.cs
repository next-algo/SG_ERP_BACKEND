using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class UpCustomerTable1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Customers_Areas_AreaCode",
                table: "Customers");

            migrationBuilder.DropIndex(
                name: "IX_Customers_AreaCode",
                table: "Customers");

            migrationBuilder.AlterColumn<string>(
                name: "AreaCode",
                table: "Customers",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(4)",
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "a416bc81-a9a7-472e-80fe-8460d37d02f6", "533f5c7f-3a01-466d-af4a-e269837407a5" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 10, 2, 13, 37, 5, 637, DateTimeKind.Utc).AddTicks(7560));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "AreaCode",
                table: "Customers",
                type: "character varying(4)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "caedd98f-b772-4a10-a99d-4ec65cb93542", "348b4f5c-b32f-4fa8-930f-8511acfee287" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 10, 2, 13, 12, 20, 48, DateTimeKind.Utc).AddTicks(1966));

            migrationBuilder.CreateIndex(
                name: "IX_Customers_AreaCode",
                table: "Customers",
                column: "AreaCode");

            migrationBuilder.AddForeignKey(
                name: "FK_Customers_Areas_AreaCode",
                table: "Customers",
                column: "AreaCode",
                principalTable: "Areas",
                principalColumn: "Code");
        }
    }
}
