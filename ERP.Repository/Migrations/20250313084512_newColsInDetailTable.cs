using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class newColsInDetailTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "AnnualIncentive",
                table: "Details",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "EarlyPaymentDiscount",
                table: "Details",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "HeadOfficeOverhead",
                table: "Details",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "Other1",
                table: "Details",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "Other2",
                table: "Details",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "SellInIncentive",
                table: "Details",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "SellOutIncentive",
                table: "Details",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "SlabDiscount",
                table: "Details",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "SpecialDiscount",
                table: "Details",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "d9b43ec5-9507-47f9-b215-82797730905e", "4dfcd643-df33-41b3-aa2a-3d8d21ee18d4" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2025, 3, 13, 8, 45, 6, 700, DateTimeKind.Utc).AddTicks(4824));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AnnualIncentive",
                table: "Details");

            migrationBuilder.DropColumn(
                name: "EarlyPaymentDiscount",
                table: "Details");

            migrationBuilder.DropColumn(
                name: "HeadOfficeOverhead",
                table: "Details");

            migrationBuilder.DropColumn(
                name: "Other1",
                table: "Details");

            migrationBuilder.DropColumn(
                name: "Other2",
                table: "Details");

            migrationBuilder.DropColumn(
                name: "SellInIncentive",
                table: "Details");

            migrationBuilder.DropColumn(
                name: "SellOutIncentive",
                table: "Details");

            migrationBuilder.DropColumn(
                name: "SlabDiscount",
                table: "Details");

            migrationBuilder.DropColumn(
                name: "SpecialDiscount",
                table: "Details");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "86096dce-1d34-4d5b-9122-2657ebe70889", "a280ed84-3cca-43f4-a4aa-e866a28f89c9" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2025, 3, 7, 11, 27, 11, 148, DateTimeKind.Utc).AddTicks(8517));
        }
    }
}
