using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class addStoreInDetailTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "StoreCode",
                table: "Details",
                type: "character varying(2)",
                maxLength: 2,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "94953e52-6fb8-473e-9891-c910eed8ad03", "452eb789-401a-4530-94ee-39e9bd40dba3" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 4, 8, 10, 49, 19, 446, DateTimeKind.Utc).AddTicks(8367));

            migrationBuilder.CreateIndex(
                name: "IX_Details_StoreCode",
                table: "Details",
                column: "StoreCode");

            migrationBuilder.AddForeignKey(
                name: "FK_Details_Stores_StoreCode",
                table: "Details",
                column: "StoreCode",
                principalTable: "Stores",
                principalColumn: "Code");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Details_Stores_StoreCode",
                table: "Details");

            migrationBuilder.DropIndex(
                name: "IX_Details_StoreCode",
                table: "Details");

            migrationBuilder.DropColumn(
                name: "StoreCode",
                table: "Details");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "6e5e58ed-85ad-46ef-85be-0a81bb947f67", "43b60687-fa9a-4b99-b91a-6f2173003fc1" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 3, 28, 10, 25, 47, 627, DateTimeKind.Utc).AddTicks(6705));
        }
    }
}
