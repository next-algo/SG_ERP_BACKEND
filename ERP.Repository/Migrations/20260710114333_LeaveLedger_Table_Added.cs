using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class LeaveLedger_Table_Added : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LeaveLedgers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    MasterEmployeeId = table.Column<int>(type: "integer", nullable: false),
                    LeaveTypeId = table.Column<int>(type: "integer", nullable: false),
                    Year = table.Column<int>(type: "integer", nullable: false),
                    EntryType = table.Column<int>(type: "integer", nullable: false),
                    Days = table.Column<decimal>(type: "numeric", nullable: false),
                    RefLeaveId = table.Column<int>(type: "integer", nullable: true),
                    Remarks = table.Column<string>(type: "text", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    ModificationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LeaveLedgers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LeaveLedgers_LeaveTypes_LeaveTypeId",
                        column: x => x.LeaveTypeId,
                        principalTable: "LeaveTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LeaveLedgers_Leaves_RefLeaveId",
                        column: x => x.RefLeaveId,
                        principalTable: "Leaves",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_LeaveLedgers_MasterEmployees_MasterEmployeeId",
                        column: x => x.MasterEmployeeId,
                        principalTable: "MasterEmployees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "7e036fc8-264b-418f-8556-65186be82d54", "0b38ae8b-779d-4c36-aae0-824cd4f4a297" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 7, 10, 11, 43, 31, 835, DateTimeKind.Utc).AddTicks(9142));

            migrationBuilder.CreateIndex(
                name: "IX_LeaveLedgers_LeaveTypeId",
                table: "LeaveLedgers",
                column: "LeaveTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_LeaveLedgers_MasterEmployeeId_LeaveTypeId_Year_EntryType",
                table: "LeaveLedgers",
                columns: new[] { "MasterEmployeeId", "LeaveTypeId", "Year", "EntryType" },
                unique: true,
                filter: "\"EntryType\" IN (1, 2)");

            migrationBuilder.CreateIndex(
                name: "IX_LeaveLedgers_RefLeaveId",
                table: "LeaveLedgers",
                column: "RefLeaveId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LeaveLedgers");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "b633967a-e8a6-4cea-9c04-493b535abaa5", "7e7eb675-fc8c-4ee6-bdc5-4fe0d2ebffc5" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 7, 10, 11, 6, 4, 49, DateTimeKind.Utc).AddTicks(2897));
        }
    }
}
