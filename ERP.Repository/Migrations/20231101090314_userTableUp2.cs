using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class userTableUp2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Code",
                table: "UserPriviliges",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "UserPriviliges",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreationDate",
                table: "UserPriviliges",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "ModificationDate",
                table: "UserPriviliges",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModifiedBy",
                table: "UserPriviliges",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "UserPriviliges",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Code",
                table: "UserBranches",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "UserBranches",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreationDate",
                table: "UserBranches",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "ModificationDate",
                table: "UserBranches",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModifiedBy",
                table: "UserBranches",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "UserBranches",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "2e750a7e-c878-4045-a2cb-c5a08f80e068", "64980bd1-f5fe-4864-83dd-05fbac248f45" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 11, 1, 9, 3, 14, 188, DateTimeKind.Utc).AddTicks(2920));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Code",
                table: "UserPriviliges");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "UserPriviliges");

            migrationBuilder.DropColumn(
                name: "CreationDate",
                table: "UserPriviliges");

            migrationBuilder.DropColumn(
                name: "ModificationDate",
                table: "UserPriviliges");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                table: "UserPriviliges");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "UserPriviliges");

            migrationBuilder.DropColumn(
                name: "Code",
                table: "UserBranches");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "UserBranches");

            migrationBuilder.DropColumn(
                name: "CreationDate",
                table: "UserBranches");

            migrationBuilder.DropColumn(
                name: "ModificationDate",
                table: "UserBranches");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                table: "UserBranches");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "UserBranches");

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
    }
}
