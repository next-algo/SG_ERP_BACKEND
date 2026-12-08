using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class JobApplication_Entity_Added : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "JobApplications",
                columns: table => new
                {
                    FormNo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    ApplyDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    JobPostingNumber = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    DepartmentCode = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    BranchCode = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    GoDownCode = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    Attachment = table.Column<string>(type: "text", nullable: true),
                    StatusChangeLogs = table.Column<string>(type: "text", nullable: true),
                    PersonalInfo = table.Column<string>(type: "text", nullable: true),
                    ExperienceInfo = table.Column<string>(type: "text", nullable: true),
                    ReferenceInfo = table.Column<string>(type: "text", nullable: true),
                    ChangeLogs = table.Column<string>(type: "text", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    ModificationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobApplications", x => x.FormNo);
                    table.ForeignKey(
                        name: "FK_JobApplications_Branches_BranchCode",
                        column: x => x.BranchCode,
                        principalTable: "Branches",
                        principalColumn: "Code");
                    table.ForeignKey(
                        name: "FK_JobApplications_Departments_DepartmentCode",
                        column: x => x.DepartmentCode,
                        principalTable: "Departments",
                        principalColumn: "Code");
                    table.ForeignKey(
                        name: "FK_JobApplications_JobPostings_JobPostingNumber",
                        column: x => x.JobPostingNumber,
                        principalTable: "JobPostings",
                        principalColumn: "TransactionNumber");
                    table.ForeignKey(
                        name: "FK_JobApplications_Stores_GoDownCode",
                        column: x => x.GoDownCode,
                        principalTable: "Stores",
                        principalColumn: "Code");
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "ab86d716-08bb-42f5-9b12-574ffb3d2b3f", "d6cb9943-a9c9-4a9e-aec2-047dc91c622a" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 6, 19, 7, 5, 46, 934, DateTimeKind.Utc).AddTicks(8838));

            migrationBuilder.CreateIndex(
                name: "IX_JobApplications_BranchCode",
                table: "JobApplications",
                column: "BranchCode");

            migrationBuilder.CreateIndex(
                name: "IX_JobApplications_DepartmentCode",
                table: "JobApplications",
                column: "DepartmentCode");

            migrationBuilder.CreateIndex(
                name: "IX_JobApplications_GoDownCode",
                table: "JobApplications",
                column: "GoDownCode");

            migrationBuilder.CreateIndex(
                name: "IX_JobApplications_JobPostingNumber",
                table: "JobApplications",
                column: "JobPostingNumber");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "JobApplications");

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
        }
    }
}
