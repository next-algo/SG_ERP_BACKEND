using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class UpdateComplaintCols : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ComplaintTypeId",
                table: "CustomerComplaints",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TechnicianId",
                table: "CustomerComplaints",
                type: "integer",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "afeefd60-69d0-4d61-98c7-0f3355364212", "74399e88-67dd-4fe3-b54b-3b477749c778" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 5, 7, 12, 45, 10, 420, DateTimeKind.Utc).AddTicks(2183));

            migrationBuilder.CreateIndex(
                name: "IX_CustomerComplaints_ComplaintTypeId",
                table: "CustomerComplaints",
                column: "ComplaintTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerComplaints_TechnicianId",
                table: "CustomerComplaints",
                column: "TechnicianId");

            migrationBuilder.AddForeignKey(
                name: "FK_CustomerComplaints_BasicMaintenances_ComplaintTypeId",
                table: "CustomerComplaints",
                column: "ComplaintTypeId",
                principalTable: "BasicMaintenances",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CustomerComplaints_BasicMaintenances_TechnicianId",
                table: "CustomerComplaints",
                column: "TechnicianId",
                principalTable: "BasicMaintenances",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CustomerComplaints_BasicMaintenances_ComplaintTypeId",
                table: "CustomerComplaints");

            migrationBuilder.DropForeignKey(
                name: "FK_CustomerComplaints_BasicMaintenances_TechnicianId",
                table: "CustomerComplaints");

            migrationBuilder.DropIndex(
                name: "IX_CustomerComplaints_ComplaintTypeId",
                table: "CustomerComplaints");

            migrationBuilder.DropIndex(
                name: "IX_CustomerComplaints_TechnicianId",
                table: "CustomerComplaints");

            migrationBuilder.DropColumn(
                name: "ComplaintTypeId",
                table: "CustomerComplaints");

            migrationBuilder.DropColumn(
                name: "TechnicianId",
                table: "CustomerComplaints");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "262f9eb7-473f-4600-9a38-af345386a7f0", "e9f471a7-2298-400b-a3c6-6d7aa3ec0d37" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 5, 7, 12, 41, 51, 938, DateTimeKind.Utc).AddTicks(4342));
        }
    }
}
