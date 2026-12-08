using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class HRPolicy_SeasonalWindows : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "HRPolicySeasonalWindows",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: true),
                    Description = table.Column<string>(type: "text", nullable: true),
                    PolicyId = table.Column<int>(type: "integer", nullable: true),
                    FromDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ToDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ShiftStartTime = table.Column<TimeSpan>(type: "interval", nullable: true),
                    ShiftEndTime = table.Column<TimeSpan>(type: "interval", nullable: true),
                    LateGraceMinutes = table.Column<int>(type: "integer", nullable: true),
                    ChangeLogs = table.Column<string>(type: "text", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    ModificationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HRPolicySeasonalWindows", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HRPolicySeasonalWindows_HRPolicies_PolicyId",
                        column: x => x.PolicyId,
                        principalTable: "HRPolicies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HRPolicySeasonalWindowOffs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    WindowId = table.Column<int>(type: "integer", nullable: false),
                    DayOfWeek = table.Column<int>(type: "integer", nullable: false),
                    OffType = table.Column<int>(type: "integer", nullable: false),
                    WeekPattern = table.Column<int>(type: "integer", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    ModificationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HRPolicySeasonalWindowOffs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HRPolicySeasonalWindowOffs_HRPolicySeasonalWindows_WindowId",
                        column: x => x.WindowId,
                        principalTable: "HRPolicySeasonalWindows",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "e62c7ded-8319-4161-b63a-898954e9fc2d", "1bc1f90f-3a44-4ee5-8262-8231551e2340" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 7, 11, 8, 45, 48, 28, DateTimeKind.Utc).AddTicks(3968));

            migrationBuilder.CreateIndex(
                name: "IX_HRPolicySeasonalWindowOffs_WindowId",
                table: "HRPolicySeasonalWindowOffs",
                column: "WindowId");

            migrationBuilder.CreateIndex(
                name: "IX_HRPolicySeasonalWindows_PolicyId",
                table: "HRPolicySeasonalWindows",
                column: "PolicyId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HRPolicySeasonalWindowOffs");

            migrationBuilder.DropTable(
                name: "HRPolicySeasonalWindows");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "a3f78569-2e9f-4ff0-a1e2-9954ffb2fbec", "5d501ca8-46c8-45b6-9953-ace31e169941" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 7, 11, 6, 29, 40, 16, DateTimeKind.Utc).AddTicks(460));
        }
    }
}
