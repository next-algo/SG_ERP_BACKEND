using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class JobPosting_Entity_Added : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "JobPostings",
                columns: table => new
                {
                    TransactionNumber = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    PositionTitle = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    DepartmentCode = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    BranchCode = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    GoDownCode = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    PostedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ApplicationDeadline = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    NumberOfVacancies = table.Column<int>(type: "integer", nullable: false),
                    PostingStatus = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    StatusChangeLogs = table.Column<string>(type: "text", nullable: true),
                    EligibilityInfo = table.Column<string>(type: "text", nullable: true),
                    RoleInfo = table.Column<string>(type: "text", nullable: true),
                    DetailInfo = table.Column<string>(type: "text", nullable: true),
                    ChangeLogs = table.Column<string>(type: "text", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    ModificationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobPostings", x => x.TransactionNumber);
                    table.ForeignKey(
                        name: "FK_JobPostings_Branches_BranchCode",
                        column: x => x.BranchCode,
                        principalTable: "Branches",
                        principalColumn: "Code");
                    table.ForeignKey(
                        name: "FK_JobPostings_Departments_DepartmentCode",
                        column: x => x.DepartmentCode,
                        principalTable: "Departments",
                        principalColumn: "Code");
                    table.ForeignKey(
                        name: "FK_JobPostings_Stores_GoDownCode",
                        column: x => x.GoDownCode,
                        principalTable: "Stores",
                        principalColumn: "Code");
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "c73f0f44-f60d-4051-ad5f-488e38b77598", "8b304a39-e28f-4f39-b197-20aaca99b292" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 6, 18, 6, 2, 19, 542, DateTimeKind.Utc).AddTicks(2770));

            migrationBuilder.CreateIndex(
                name: "IX_JobPostings_BranchCode",
                table: "JobPostings",
                column: "BranchCode");

            migrationBuilder.CreateIndex(
                name: "IX_JobPostings_DepartmentCode",
                table: "JobPostings",
                column: "DepartmentCode");

            migrationBuilder.CreateIndex(
                name: "IX_JobPostings_GoDownCode",
                table: "JobPostings",
                column: "GoDownCode");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "JobPostings");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "8d6a9ffa-58fa-4b3b-a9ee-0869564d0daf", "c494b795-b3b3-4d47-95fa-d0e69fe56ab3" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 6, 17, 5, 16, 32, 566, DateTimeKind.Utc).AddTicks(8075));
        }
    }
}
