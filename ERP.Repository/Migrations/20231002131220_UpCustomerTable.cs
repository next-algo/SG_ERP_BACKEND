using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class UpCustomerTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Customers_Areas_AreaCode",
                table: "Customers");

            migrationBuilder.DropForeignKey(
                name: "FK_Customers_Collectors_CollectorCode",
                table: "Customers");

            migrationBuilder.DropForeignKey(
                name: "FK_Customers_Groups_GroupCode",
                table: "Customers");

            migrationBuilder.DropForeignKey(
                name: "FK_Customers_Verifications_VerificationCode",
                table: "Customers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Customers",
                table: "Customers");

            migrationBuilder.AlterColumn<string>(
                name: "VerificationCode",
                table: "Customers",
                type: "character varying(4)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(4)");

            migrationBuilder.AlterColumn<string>(
                name: "GroupCode",
                table: "Customers",
                type: "character varying(4)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(4)");

            migrationBuilder.AlterColumn<string>(
                name: "FatherName",
                table: "Customers",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "CollectorCode",
                table: "Customers",
                type: "character varying(4)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(4)");

            migrationBuilder.AlterColumn<string>(
                name: "AreaCode",
                table: "Customers",
                type: "character varying(4)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(4)");

            migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "Customers",
                type: "integer",
                nullable: false,
                defaultValue: 0)
                .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Customers",
                table: "Customers",
                column: "Id");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "caedd98f-b772-4a10-a99d-4ec65cb93542", "348b4f5c-b32f-4fa8-930f-8511acfee287" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 10, 2, 13, 12, 20, 48, DateTimeKind.Utc).AddTicks(1966));

            migrationBuilder.AddForeignKey(
                name: "FK_Customers_Areas_AreaCode",
                table: "Customers",
                column: "AreaCode",
                principalTable: "Areas",
                principalColumn: "Code");

            migrationBuilder.AddForeignKey(
                name: "FK_Customers_Collectors_CollectorCode",
                table: "Customers",
                column: "CollectorCode",
                principalTable: "Collectors",
                principalColumn: "Code");

            migrationBuilder.AddForeignKey(
                name: "FK_Customers_Groups_GroupCode",
                table: "Customers",
                column: "GroupCode",
                principalTable: "Groups",
                principalColumn: "Code");

            migrationBuilder.AddForeignKey(
                name: "FK_Customers_Verifications_VerificationCode",
                table: "Customers",
                column: "VerificationCode",
                principalTable: "Verifications",
                principalColumn: "Code");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Customers_Areas_AreaCode",
                table: "Customers");

            migrationBuilder.DropForeignKey(
                name: "FK_Customers_Collectors_CollectorCode",
                table: "Customers");

            migrationBuilder.DropForeignKey(
                name: "FK_Customers_Groups_GroupCode",
                table: "Customers");

            migrationBuilder.DropForeignKey(
                name: "FK_Customers_Verifications_VerificationCode",
                table: "Customers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Customers",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "Customers");

            migrationBuilder.AlterColumn<string>(
                name: "VerificationCode",
                table: "Customers",
                type: "character varying(4)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "character varying(4)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "GroupCode",
                table: "Customers",
                type: "character varying(4)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "character varying(4)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FatherName",
                table: "Customers",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CollectorCode",
                table: "Customers",
                type: "character varying(4)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "character varying(4)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "AreaCode",
                table: "Customers",
                type: "character varying(4)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "character varying(4)",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Customers",
                table: "Customers",
                column: "Code");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "c47afb0b-99f3-418c-a782-9a2ef61a4efc", "f9dd3a0f-2f8a-4fb4-8eb3-281a8e792213" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 10, 2, 11, 51, 5, 964, DateTimeKind.Utc).AddTicks(2288));

            migrationBuilder.AddForeignKey(
                name: "FK_Customers_Areas_AreaCode",
                table: "Customers",
                column: "AreaCode",
                principalTable: "Areas",
                principalColumn: "Code",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Customers_Collectors_CollectorCode",
                table: "Customers",
                column: "CollectorCode",
                principalTable: "Collectors",
                principalColumn: "Code",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Customers_Groups_GroupCode",
                table: "Customers",
                column: "GroupCode",
                principalTable: "Groups",
                principalColumn: "Code",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Customers_Verifications_VerificationCode",
                table: "Customers",
                column: "VerificationCode",
                principalTable: "Verifications",
                principalColumn: "Code",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
