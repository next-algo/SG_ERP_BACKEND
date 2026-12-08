using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class OdrTransUp2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "GSTAmount",
                table: "OrderHeaders",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "GSTPercentage",
                table: "OrderHeaders",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "IncomeTaxAmount",
                table: "OrderHeaders",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "IncomeTaxPercentage",
                table: "OrderHeaders",
                type: "double precision",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "06e6ed70-396b-41ab-aed9-632dd8828b35", "103ae962-7504-4c12-af42-4df5895031f6" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 12, 13, 16, 0, 19, 356, DateTimeKind.Utc).AddTicks(5461));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GSTAmount",
                table: "OrderHeaders");

            migrationBuilder.DropColumn(
                name: "GSTPercentage",
                table: "OrderHeaders");

            migrationBuilder.DropColumn(
                name: "IncomeTaxAmount",
                table: "OrderHeaders");

            migrationBuilder.DropColumn(
                name: "IncomeTaxPercentage",
                table: "OrderHeaders");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "d523dad8-9a03-4682-a2f8-733545207d01", "23401b38-e9bd-43f6-96ed-d990a433b044" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 12, 13, 15, 39, 6, 787, DateTimeKind.Utc).AddTicks(185));
        }
    }
}
