using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class updatePriceOnField : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatePricesOn",
                table: "PriceChangeHeaders",
                type: "timestamp with time zone",
                nullable: true)
                .Annotation("Relational:ColumnOrder", 6);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "3d2246af-fb42-4ea6-8912-78aaf675f962", "b0f03f45-22db-44e1-b466-8c65e1acd879" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 8, 16, 13, 9, 24, 288, DateTimeKind.Utc).AddTicks(3335));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UpdatePricesOn",
                table: "PriceChangeHeaders");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "9204ecf5-8cbc-46fb-b888-6b230dd59c24", "36900c64-0d10-4240-9d23-3b51741bc1fa" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 8, 15, 13, 22, 42, 608, DateTimeKind.Utc).AddTicks(5546));
        }
    }
}
