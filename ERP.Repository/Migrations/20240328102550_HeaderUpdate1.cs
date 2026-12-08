using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class HeaderUpdate1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Address1",
                table: "Headers");

            migrationBuilder.DropColumn(
                name: "Address2",
                table: "Headers");

            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "Headers",
                type: "text",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "6e5e58ed-85ad-46ef-85be-0a81bb947f67", "43b60687-fa9a-4b99-b91a-6f2173003fc1" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 3, 28, 10, 25, 47, 627, DateTimeKind.Utc).AddTicks(6705));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Address",
                table: "Headers");

            migrationBuilder.AddColumn<string>(
                name: "Address1",
                table: "Headers",
                type: "character varying(40)",
                maxLength: 40,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Address2",
                table: "Headers",
                type: "character varying(40)",
                maxLength: 40,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "36a2ce44-643c-4eb1-9a3d-38455bb6b550", "0a95fbbf-b2b9-4e93-9d42-6fd70ec119af" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 3, 26, 21, 3, 23, 866, DateTimeKind.Utc).AddTicks(3734));
        }
    }
}
