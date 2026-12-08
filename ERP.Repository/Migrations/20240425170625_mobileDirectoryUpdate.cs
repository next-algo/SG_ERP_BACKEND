using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class mobileDirectoryUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CustomerMobileDirectories_Branches_BranchCode",
                table: "CustomerMobileDirectories");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CustomerMobileDirectories",
                table: "CustomerMobileDirectories");

            migrationBuilder.DropColumn(
                name: "Address1",
                table: "CustomerMobileDirectories");

            migrationBuilder.DropColumn(
                name: "Address2",
                table: "CustomerMobileDirectories");

            migrationBuilder.AlterColumn<string>(
                name: "BranchCode",
                table: "CustomerMobileDirectories",
                type: "character varying(4)",
                maxLength: 4,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "character varying(4)",
                oldMaxLength: 4,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "CustomerMobileDirectories",
                type: "text",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_CustomerMobileDirectories",
                table: "CustomerMobileDirectories",
                columns: new[] { "MobileNumber", "BranchCode" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "ef655dca-45e2-43bc-9078-3cbe6a9996ff", "ee664b86-8d3e-45bd-914b-12327edf5d1f" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 4, 25, 17, 6, 23, 824, DateTimeKind.Utc).AddTicks(9373));

            migrationBuilder.AddForeignKey(
                name: "FK_CustomerMobileDirectories_Branches_BranchCode",
                table: "CustomerMobileDirectories",
                column: "BranchCode",
                principalTable: "Branches",
                principalColumn: "Code",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CustomerMobileDirectories_Branches_BranchCode",
                table: "CustomerMobileDirectories");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CustomerMobileDirectories",
                table: "CustomerMobileDirectories");

            migrationBuilder.DropColumn(
                name: "Address",
                table: "CustomerMobileDirectories");

            migrationBuilder.AlterColumn<string>(
                name: "BranchCode",
                table: "CustomerMobileDirectories",
                type: "character varying(4)",
                maxLength: 4,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(4)",
                oldMaxLength: 4);

            migrationBuilder.AddColumn<string>(
                name: "Address1",
                table: "CustomerMobileDirectories",
                type: "character varying(40)",
                maxLength: 40,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Address2",
                table: "CustomerMobileDirectories",
                type: "character varying(40)",
                maxLength: 40,
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_CustomerMobileDirectories",
                table: "CustomerMobileDirectories",
                column: "MobileNumber");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "4f6690d9-2012-41a0-9834-32ddafa9b05a", "900885a9-1d3e-4829-a7eb-caa396eb23a1" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 4, 25, 11, 48, 17, 901, DateTimeKind.Utc).AddTicks(1860));

            migrationBuilder.AddForeignKey(
                name: "FK_CustomerMobileDirectories_Branches_BranchCode",
                table: "CustomerMobileDirectories",
                column: "BranchCode",
                principalTable: "Branches",
                principalColumn: "Code");
        }
    }
}
