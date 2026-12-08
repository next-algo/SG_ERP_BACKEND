using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class DetailTableUpdate1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "ActualRate",
                table: "Details",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "FixRate",
                table: "Details",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "HalafRate",
                table: "Details",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ItemCode",
                table: "Details",
                type: "character varying(15)",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "LockRate",
                table: "Details",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "PurchaseRate",
                table: "Details",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Quantity",
                table: "Details",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<double>(
                name: "RetailRate",
                table: "Details",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "SaleRate",
                table: "Details",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "SalemanRate",
                table: "Details",
                type: "double precision",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "36a2ce44-643c-4eb1-9a3d-38455bb6b550", "0a95fbbf-b2b9-4e93-9d42-6fd70ec119af" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 3, 26, 21, 3, 23, 866, DateTimeKind.Utc).AddTicks(3734));

            migrationBuilder.CreateIndex(
                name: "IX_Details_ItemCode",
                table: "Details",
                column: "ItemCode");

            migrationBuilder.AddForeignKey(
                name: "FK_Details_Items_ItemCode",
                table: "Details",
                column: "ItemCode",
                principalTable: "Items",
                principalColumn: "ItemCode");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Details_Items_ItemCode",
                table: "Details");

            migrationBuilder.DropIndex(
                name: "IX_Details_ItemCode",
                table: "Details");

            migrationBuilder.DropColumn(
                name: "ActualRate",
                table: "Details");

            migrationBuilder.DropColumn(
                name: "FixRate",
                table: "Details");

            migrationBuilder.DropColumn(
                name: "HalafRate",
                table: "Details");

            migrationBuilder.DropColumn(
                name: "ItemCode",
                table: "Details");

            migrationBuilder.DropColumn(
                name: "LockRate",
                table: "Details");

            migrationBuilder.DropColumn(
                name: "PurchaseRate",
                table: "Details");

            migrationBuilder.DropColumn(
                name: "Quantity",
                table: "Details");

            migrationBuilder.DropColumn(
                name: "RetailRate",
                table: "Details");

            migrationBuilder.DropColumn(
                name: "SaleRate",
                table: "Details");

            migrationBuilder.DropColumn(
                name: "SalemanRate",
                table: "Details");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "bab18bd9-447f-43da-a99c-35eefc026f81", "426351cb-a6bb-48a7-ba1a-a89129bf7687" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 3, 25, 9, 49, 0, 440, DateTimeKind.Utc).AddTicks(3851));
        }
    }
}
