using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class applicableDateInPriceHeader : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateOnly>(
                name: "ApplicableFrom",
                table: "PriceChangeHeaders",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "ApplicableTo",
                table: "PriceChangeHeaders",
                type: "date",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "65bdf3a8-4a21-41b8-b2e3-151d6369d904", "54cc050e-82e3-4859-8914-816199f5d10d" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 12, 30, 11, 45, 55, 888, DateTimeKind.Utc).AddTicks(9585));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ApplicableFrom",
                table: "PriceChangeHeaders");

            migrationBuilder.DropColumn(
                name: "ApplicableTo",
                table: "PriceChangeHeaders");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "8ccd6810-ed09-4ec3-ac4d-b8ec726dec3e", "19b5c74b-9626-4a87-97e3-64668f4d75d6" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 12, 23, 11, 49, 53, 456, DateTimeKind.Utc).AddTicks(5880));
        }
    }
}
