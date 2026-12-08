using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class branchTableUpdate1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BranchAccount",
                table: "Branches",
                type: "text",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "57460a0f-494f-4015-839f-82e0fe98509c", "2f3c2dd0-7131-4ca1-b50f-54288568a96c" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                columns: new[] { "BranchAccount", "CreationDate" },
                values: new object[] { null, new DateTime(2024, 1, 20, 7, 46, 25, 878, DateTimeKind.Utc).AddTicks(1760) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BranchAccount",
                table: "Branches");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "0beff5f7-fb08-42c5-9c3a-15c394aec92e", "c4ad0dd9-8cdc-4e03-9e98-436040e9afa5" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 1, 20, 7, 44, 32, 706, DateTimeKind.Utc).AddTicks(8384));
        }
    }
}
