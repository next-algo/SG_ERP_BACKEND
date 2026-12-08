using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class customerTableAreaUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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
                values: new object[] { "4b69b717-0cc3-4cd1-a683-8a358f31b0d1", "11019909-451d-4cff-909c-cd74562b8c9d" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 10, 3, 9, 8, 49, 653, DateTimeKind.Utc).AddTicks(1363));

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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
                values: new object[] { "7a7f3dfc-7ca8-4494-8320-eceee1d0d6b0", "1049db32-5870-48f6-9709-554ab1a702a2" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 10, 3, 7, 27, 41, 7, DateTimeKind.Utc).AddTicks(5594));
        }
    }
}
