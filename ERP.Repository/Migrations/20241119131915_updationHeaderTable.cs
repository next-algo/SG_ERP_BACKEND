using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class updationHeaderTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CashPaymentDetail",
                table: "Headers",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ChequePaymentDetail",
                table: "Headers",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreditCardPaymentDetail",
                table: "Headers",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OnlinePaymentDetail",
                table: "Headers",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TemporaryPaymentDetail",
                table: "Headers",
                type: "text",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "9a71e053-7584-4028-9aa5-f672721ab932", "1746ffc8-aca5-4604-a2ea-31c6d786fac7" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 11, 19, 13, 19, 11, 218, DateTimeKind.Utc).AddTicks(7780));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CashPaymentDetail",
                table: "Headers");

            migrationBuilder.DropColumn(
                name: "ChequePaymentDetail",
                table: "Headers");

            migrationBuilder.DropColumn(
                name: "CreditCardPaymentDetail",
                table: "Headers");

            migrationBuilder.DropColumn(
                name: "OnlinePaymentDetail",
                table: "Headers");

            migrationBuilder.DropColumn(
                name: "TemporaryPaymentDetail",
                table: "Headers");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "3ca24930-42e4-4f0e-9bd7-f3b6569a072f", "210d7d6d-d88c-4314-bba6-cb930650117e" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 11, 19, 9, 11, 1, 962, DateTimeKind.Utc).AddTicks(6280));
        }
    }
}
