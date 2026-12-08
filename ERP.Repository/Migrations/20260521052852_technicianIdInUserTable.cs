using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class technicianIdInUserTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TechnicianId",
                table: "AspNetUsers",
                type: "integer",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp", "TechnicianId" },
                values: new object[] { "455c0ba5-b457-4ec0-b16e-834601bfd10d", "15229fd1-6225-4290-b011-c49bc58780d3", null });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 5, 21, 5, 28, 49, 749, DateTimeKind.Utc).AddTicks(1446));

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_TechnicianId",
                table: "AspNetUsers",
                column: "TechnicianId");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_BasicMaintenances_TechnicianId",
                table: "AspNetUsers",
                column: "TechnicianId",
                principalTable: "BasicMaintenances",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_BasicMaintenances_TechnicianId",
                table: "AspNetUsers");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_TechnicianId",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "TechnicianId",
                table: "AspNetUsers");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "dda839d3-456c-421f-a10f-219209d56c1e", "8fe37c7e-ce13-4962-8229-ec61e5a71ad3" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 5, 19, 11, 51, 15, 103, DateTimeKind.Utc).AddTicks(8756));
        }
    }
}
