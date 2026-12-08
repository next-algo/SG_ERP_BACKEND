using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class mobileDirectoryUpdate2 : Migration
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

            migrationBuilder.AlterColumn<string>(
                name: "BranchCode",
                table: "CustomerMobileDirectories",
                type: "character varying(4)",
                maxLength: 4,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(4)",
                oldMaxLength: 4);

            migrationBuilder.AlterColumn<string>(
                name: "MobileNumber",
                table: "CustomerMobileDirectories",
                type: "character varying(11)",
                maxLength: 11,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(11)",
                oldMaxLength: 11);

            migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "CustomerMobileDirectories",
                type: "integer",
                nullable: false,
                defaultValue: 0)
                .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.AddPrimaryKey(
                name: "PK_CustomerMobileDirectories",
                table: "CustomerMobileDirectories",
                column: "Id");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "bfeb87c9-8a8b-4aae-975f-28729a95f0f2", "d57fa0ec-c65f-4ea9-a98f-7ba690268544" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 4, 26, 2, 48, 22, 712, DateTimeKind.Utc).AddTicks(4319));

            migrationBuilder.CreateIndex(
                name: "IX_CustomerMobileDirectories_MobileNumber_BranchCode",
                table: "CustomerMobileDirectories",
                columns: new[] { "MobileNumber", "BranchCode" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_CustomerMobileDirectories_Branches_BranchCode",
                table: "CustomerMobileDirectories",
                column: "BranchCode",
                principalTable: "Branches",
                principalColumn: "Code");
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

            migrationBuilder.DropIndex(
                name: "IX_CustomerMobileDirectories_MobileNumber_BranchCode",
                table: "CustomerMobileDirectories");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "CustomerMobileDirectories");

            migrationBuilder.AlterColumn<string>(
                name: "MobileNumber",
                table: "CustomerMobileDirectories",
                type: "character varying(11)",
                maxLength: 11,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "character varying(11)",
                oldMaxLength: 11,
                oldNullable: true);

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

            migrationBuilder.AddPrimaryKey(
                name: "PK_CustomerMobileDirectories",
                table: "CustomerMobileDirectories",
                columns: new[] { "MobileNumber", "BranchCode" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "1746dfcb-cdd9-4278-86b0-fff6fc0e7f96", "59652457-5ee1-47da-a400-2b65a4f41248" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 4, 25, 17, 29, 45, 14, DateTimeKind.Utc).AddTicks(3281));

            migrationBuilder.AddForeignKey(
                name: "FK_CustomerMobileDirectories_Branches_BranchCode",
                table: "CustomerMobileDirectories",
                column: "BranchCode",
                principalTable: "Branches",
                principalColumn: "Code",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
