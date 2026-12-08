using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class branchVisibilityColInItem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<List<string>>(
                name: "BranchVisibility",
                table: "Items",
                type: "text[]",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "e7b13c10-c2ed-4877-9097-ea1da5bd7e80", "5822e7ab-8e36-4447-a1cb-8f2b3d2f61dc" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 4, 22, 5, 12, 24, 813, DateTimeKind.Utc).AddTicks(5955));

            migrationBuilder.CreateIndex(
                name: "IX_Items_BranchVisibility",
                table: "Items",
                column: "BranchVisibility")
                .Annotation("Npgsql:IndexMethod", "gin");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Items_BranchVisibility",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "BranchVisibility",
                table: "Items");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "f0bfed07-1a5a-4006-92c0-1d9ecb1960c4", "1d2b6b72-33bc-4b5f-98be-a74211d8d20f" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 4, 11, 7, 3, 16, 77, DateTimeKind.Utc).AddTicks(994));
        }
    }
}
