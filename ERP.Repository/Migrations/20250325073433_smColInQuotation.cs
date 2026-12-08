using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class smColInQuotation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "LockRate",
                table: "Quotation_Detail",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "SalemanRate",
                table: "Quotation_Detail",
                type: "double precision",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "23cab153-dbe5-4c01-a177-a417c4f47f5b", "fcfe40f8-845f-4b4c-ac5b-c5af0f7f7e70" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2025, 3, 25, 7, 34, 31, 172, DateTimeKind.Utc).AddTicks(1744));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LockRate",
                table: "Quotation_Detail");

            migrationBuilder.DropColumn(
                name: "SalemanRate",
                table: "Quotation_Detail");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "847ab353-efd4-4ccd-927e-14fb0742574c", "6faf0d73-5e6f-43a9-9440-47eb96e20d97" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2025, 3, 17, 9, 47, 0, 88, DateTimeKind.Utc).AddTicks(4780));
        }
    }
}
