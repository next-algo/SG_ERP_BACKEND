using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class discountColumnsInTransaction : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "AnnualIncentive",
                table: "Transactions",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "EarlyPaymentDiscount",
                table: "Transactions",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "HeadOfficeOverhead",
                table: "Transactions",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "Other1",
                table: "Transactions",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "Other2",
                table: "Transactions",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "SellInIncentive",
                table: "Transactions",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "SellOutIncentive",
                table: "Transactions",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "SlabDiscount",
                table: "Transactions",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "SpecialDiscount",
                table: "Transactions",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "a64aaf6e-b595-4112-86c4-9e05059a00b4", "f61592fe-a650-4e43-8162-5074e1827c42" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2025, 3, 3, 9, 17, 30, 809, DateTimeKind.Utc).AddTicks(2571));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AnnualIncentive",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "EarlyPaymentDiscount",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "HeadOfficeOverhead",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "Other1",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "Other2",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "SellInIncentive",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "SellOutIncentive",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "SlabDiscount",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "SpecialDiscount",
                table: "Transactions");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "fd0b76a1-4138-4986-b22b-483f74539404", "c2cf216b-b132-462d-b0a6-3340f6384cc3" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2025, 1, 7, 12, 10, 48, 450, DateTimeKind.Utc).AddTicks(776));
        }
    }
}
