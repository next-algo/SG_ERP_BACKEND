using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class ComplaintTypes_Junction_table : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            
            migrationBuilder.DropForeignKey(
                name: "FK_CustomerComplaints_BasicMaintenances_TechnicianId",
                table: "CustomerComplaints");

            migrationBuilder.CreateTable(
                name: "ComplaintComplaintTypes",
                columns: table => new
                {
                    ComplaintId = table.Column<int>(type: "integer", nullable: false),
                    ComplaintTypeId = table.Column<int>(type: "integer", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    ModificationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ComplaintComplaintTypes", x => new { x.ComplaintId, x.ComplaintTypeId });
                    table.ForeignKey(
                        name: "FK_ComplaintComplaintTypes_BasicMaintenances_ComplaintTypeId",
                        column: x => x.ComplaintTypeId,
                        principalTable: "BasicMaintenances",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ComplaintComplaintTypes_CustomerComplaints_ComplaintId",
                        column: x => x.ComplaintId,
                        principalTable: "CustomerComplaints",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "676a5c4e-ed3a-4820-a64b-ba80863ac3f7", "873033ec-73fd-4ac8-9b62-bbfd68819d04" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 8, 25, 11, 8, 6, 437, DateTimeKind.Utc).AddTicks(3126));

            migrationBuilder.CreateIndex(
                name: "IX_ComplaintComplaintTypes_ComplaintTypeId",
                table: "ComplaintComplaintTypes",
                column: "ComplaintTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_CustomerComplaints_BasicMaintenances_TechnicianId",
                table: "CustomerComplaints",
                column: "TechnicianId",
                principalTable: "BasicMaintenances",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CustomerComplaints_BasicMaintenances_TechnicianId",
                table: "CustomerComplaints");

            migrationBuilder.DropTable(
                name: "ComplaintComplaintTypes");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "488f37c9-4d29-49f9-9a03-52895de4c8bb", "f7253e5f-b788-4e22-8d08-bb0ba906e7ab" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 8, 20, 10, 29, 24, 735, DateTimeKind.Utc).AddTicks(3582));

            migrationBuilder.AddForeignKey(
                name: "FK_CustomerComplaints_BasicMaintenances_TechnicianId",
                table: "CustomerComplaints",
                column: "TechnicianId",
                principalTable: "BasicMaintenances",
                principalColumn: "Id");
        }
    }
}
