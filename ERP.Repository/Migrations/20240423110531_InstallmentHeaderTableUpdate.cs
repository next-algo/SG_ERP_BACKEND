using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class InstallmentHeaderTableUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Installment_Headers_Stores_StoreCode",
                table: "Installment_Headers");

            migrationBuilder.DropIndex(
                name: "IX_Installment_Headers_StoreCode",
                table: "Installment_Headers");

            migrationBuilder.DropColumn(
                name: "Address1",
                table: "Installment_Headers");

            migrationBuilder.DropColumn(
                name: "Address2",
                table: "Installment_Headers");

            migrationBuilder.DropColumn(
                name: "CNIC",
                table: "Installment_Headers");

            migrationBuilder.DropColumn(
                name: "ChequeDate",
                table: "Installment_Headers");

            migrationBuilder.DropColumn(
                name: "ChequeNumber",
                table: "Installment_Headers");

            migrationBuilder.DropColumn(
                name: "CreditDay",
                table: "Installment_Headers");

            migrationBuilder.DropColumn(
                name: "GSTInv",
                table: "Installment_Headers");

            migrationBuilder.DropColumn(
                name: "HOCode",
                table: "Installment_Headers");

            migrationBuilder.DropColumn(
                name: "InvDate",
                table: "Installment_Headers");

            migrationBuilder.DropColumn(
                name: "IssueDate",
                table: "Installment_Headers");

            migrationBuilder.DropColumn(
                name: "IssueNumber",
                table: "Installment_Headers");

            migrationBuilder.DropColumn(
                name: "NTN",
                table: "Installment_Headers");

            migrationBuilder.DropColumn(
                name: "OrderDate",
                table: "Installment_Headers");

            migrationBuilder.DropColumn(
                name: "OrderNumber",
                table: "Installment_Headers");

            migrationBuilder.DropColumn(
                name: "ReferenceDescription",
                table: "Installment_Headers");

            migrationBuilder.DropColumn(
                name: "STN",
                table: "Installment_Headers");

            migrationBuilder.DropColumn(
                name: "SalaryCode",
                table: "Installment_Headers");

            migrationBuilder.DropColumn(
                name: "StoreCode",
                table: "Installment_Headers");

            migrationBuilder.DropColumn(
                name: "TrnId",
                table: "Installment_Headers");

            migrationBuilder.DropColumn(
                name: "AverageRate",
                table: "Installment_Details");

            migrationBuilder.RenameColumn(
                name: "SalaryType",
                table: "Installment_Headers",
                newName: "Address");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "4a6f3d83-c7ec-4849-b700-f5003e08dee0", "c7b3025f-9baa-4c3d-a16c-90b62e7fb828" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 4, 23, 11, 5, 28, 572, DateTimeKind.Utc).AddTicks(8140));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Address",
                table: "Installment_Headers",
                newName: "SalaryType");

            migrationBuilder.AddColumn<string>(
                name: "Address1",
                table: "Installment_Headers",
                type: "character varying(40)",
                maxLength: 40,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Address2",
                table: "Installment_Headers",
                type: "character varying(40)",
                maxLength: 40,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CNIC",
                table: "Installment_Headers",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "ChequeDate",
                table: "Installment_Headers",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ChequeNumber",
                table: "Installment_Headers",
                type: "character varying(25)",
                maxLength: 25,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CreditDay",
                table: "Installment_Headers",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GSTInv",
                table: "Installment_Headers",
                type: "character varying(40)",
                maxLength: 40,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HOCode",
                table: "Installment_Headers",
                type: "character varying(9)",
                maxLength: 9,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "InvDate",
                table: "Installment_Headers",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "IssueDate",
                table: "Installment_Headers",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IssueNumber",
                table: "Installment_Headers",
                type: "character varying(6)",
                maxLength: 6,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NTN",
                table: "Installment_Headers",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "OrderDate",
                table: "Installment_Headers",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OrderNumber",
                table: "Installment_Headers",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReferenceDescription",
                table: "Installment_Headers",
                type: "character varying(40)",
                maxLength: 40,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "STN",
                table: "Installment_Headers",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SalaryCode",
                table: "Installment_Headers",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StoreCode",
                table: "Installment_Headers",
                type: "character varying(2)",
                maxLength: 2,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TrnId",
                table: "Installment_Headers",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "AverageRate",
                table: "Installment_Details",
                type: "double precision",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "49620a64-8459-4d21-9f52-34ccaf6c79c3", "04f20ae0-2544-4e88-bee2-a1bfdedc8646" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 4, 23, 9, 48, 49, 926, DateTimeKind.Utc).AddTicks(8127));

            migrationBuilder.CreateIndex(
                name: "IX_Installment_Headers_StoreCode",
                table: "Installment_Headers",
                column: "StoreCode");

            migrationBuilder.AddForeignKey(
                name: "FK_Installment_Headers_Stores_StoreCode",
                table: "Installment_Headers",
                column: "StoreCode",
                principalTable: "Stores",
                principalColumn: "Code");
        }
    }
}
