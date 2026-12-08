using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class quotationNewFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MobileNumber",
                table: "Quotation_Header",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NTN",
                table: "Quotation_Header",
                type: "text",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "d7956f3b-0169-4326-b94c-4b8ab8457daa", "6f2d33c8-e20c-4ad1-b2fa-526544c96c43" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 7, 5, 9, 42, 29, 361, DateTimeKind.Utc).AddTicks(6515));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MobileNumber",
                table: "Quotation_Header");

            migrationBuilder.DropColumn(
                name: "NTN",
                table: "Quotation_Header");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "50ca6096-2e85-4843-968f-69e846424509", "d565d6bc-a5a2-4b21-86a9-8f81e0ff8b7d" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 7, 2, 11, 3, 18, 457, DateTimeKind.Utc).AddTicks(4733));
        }
    }
}
