using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class commisionTableUp1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FinalDate",
                table: "CommissionHeaders");

            migrationBuilder.DropColumn(
                name: "InitialDate",
                table: "CommissionHeaders");

            migrationBuilder.DropColumn(
                name: "FinalDate",
                table: "CommissionDetails");

            migrationBuilder.DropColumn(
                name: "InitialDate",
                table: "CommissionDetails");

            migrationBuilder.DropColumn(
                name: "Percentage",
                table: "CommissionDetails");

            migrationBuilder.AddColumn<string>(
                name: "TransactionYear",
                table: "CommissionHeaders",
                type: "character varying(9)",
                maxLength: 9,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TransactionYear",
                table: "CommissionDetails",
                type: "character varying(9)",
                maxLength: 9,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "9982fe62-8af2-4986-98b2-ed2632b9a98d", "a133bb45-9bf2-4cfd-951c-d123641d717b" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 10, 29, 12, 30, 22, 358, DateTimeKind.Utc).AddTicks(9902));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TransactionYear",
                table: "CommissionHeaders");

            migrationBuilder.DropColumn(
                name: "TransactionYear",
                table: "CommissionDetails");

            migrationBuilder.AddColumn<DateTime>(
                name: "FinalDate",
                table: "CommissionHeaders",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "InitialDate",
                table: "CommissionHeaders",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FinalDate",
                table: "CommissionDetails",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "InitialDate",
                table: "CommissionDetails",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Percentage",
                table: "CommissionDetails",
                type: "double precision",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "3ed5d25e-c01e-4e29-87aa-c0410274f884", "8c592855-8d0e-420b-bb9d-ce2664679a3b" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 10, 29, 12, 15, 50, 419, DateTimeKind.Utc).AddTicks(9025));
        }
    }
}
