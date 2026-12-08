using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class customerTableBookingUp1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Remarks",
                table: "CustomerBookings",
                newName: "BookingRemarks");

            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "CustomerBookings",
                type: "character varying(40)",
                maxLength: 40,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CustomerRemarks",
                table: "CustomerBookings",
                type: "character varying(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<TimeOnly>(
                name: "StatusTime",
                table: "CustomerBookings",
                type: "time without time zone",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "6fc33902-c5c2-4566-9c41-cc2ca01a6bea", "a78d7215-8b0a-4ef5-8490-bc6257c118ee" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 10, 29, 7, 26, 16, 934, DateTimeKind.Utc).AddTicks(1599));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Address",
                table: "CustomerBookings");

            migrationBuilder.DropColumn(
                name: "CustomerRemarks",
                table: "CustomerBookings");

            migrationBuilder.DropColumn(
                name: "StatusTime",
                table: "CustomerBookings");

            migrationBuilder.RenameColumn(
                name: "BookingRemarks",
                table: "CustomerBookings",
                newName: "Remarks");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "59571d48-909a-4032-bb1f-f395ac895dd8", "d5ebfec6-0656-4044-89d8-8a29a2f2c2b3" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 10, 29, 7, 7, 26, 302, DateTimeKind.Utc).AddTicks(4404));
        }
    }
}
