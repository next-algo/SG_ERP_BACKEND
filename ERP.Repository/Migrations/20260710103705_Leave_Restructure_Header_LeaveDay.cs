using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class Leave_Restructure_Header_LeaveDay : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // ---------- Preserve existing rows: rename instead of drop/add ----------
            migrationBuilder.RenameColumn(
                name: "EmployeeId",
                table: "Leaves",
                newName: "EmpNo");

            migrationBuilder.AlterColumn<int>(
                name: "EmpNo",
                table: "Leaves",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            // Legacy rows that don't match a MasterEmployee can't satisfy the new FK — null them.
            migrationBuilder.Sql(
                @"UPDATE ""Leaves"" SET ""EmpNo"" = NULL
                  WHERE ""EmpNo"" IS NOT NULL
                    AND ""EmpNo"" NOT IN (SELECT ""Id"" FROM ""MasterEmployees"");");

            migrationBuilder.AddColumn<int>(
                name: "ApproverEmpNo",
                table: "Leaves",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LeaveTypeId",
                table: "Leaves",
                type: "integer",
                nullable: true);

            // ---------- Backfill LeaveTypeId from the old enum int (Type) ----------
            // LeaveTypeEnum: 1 Annual, 2 ImmediateFamilyDeath, 3 Umrah, 4 Hajj, 5 Maternity,
            // 6 Marriage, 9 Unpaid — matched to the seeded LeaveType master rows by name.
            // 7 ShortLeave / 8 HalfDay have no master row (they become DayFraction) => stay null.
            migrationBuilder.Sql(
                @"UPDATE ""Leaves"" l SET ""LeaveTypeId"" = lt.""Id""
                  FROM ""LeaveTypes"" lt
                  WHERE UPPER(REPLACE(lt.""Name"", ' ', '')) = CASE l.""Type""
                        WHEN 1 THEN 'ANNUAL'
                        WHEN 2 THEN 'IMMEDIATEFAMILYDEATH'
                        WHEN 3 THEN 'UMRAH'
                        WHEN 4 THEN 'HAJJ'
                        WHEN 5 THEN 'MATERNITY'
                        WHEN 6 THEN 'MARRIAGE'
                        WHEN 9 THEN 'UNPAID'
                        ELSE NULL END;");

            migrationBuilder.CreateTable(
                name: "LeaveDays",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    LeaveId = table.Column<int>(type: "integer", nullable: false),
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DayStatus = table.Column<int>(type: "integer", nullable: false),
                    IsPaid = table.Column<bool>(type: "boolean", nullable: false),
                    DayFraction = table.Column<decimal>(type: "numeric", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    ModificationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LeaveDays", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LeaveDays_Leaves_LeaveId",
                        column: x => x.LeaveId,
                        principalTable: "Leaves",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            // ---------- Backfill day rows for existing requests ----------
            // One LeaveDay per calendar day of each existing request; day status mirrors the
            // header (enum ints align: Pending/Approved/Rejected/Cancelled), pay flag carries
            // over from the old header-level IsPaid.
            migrationBuilder.Sql(
                @"INSERT INTO ""LeaveDays"" (""LeaveId"", ""Date"", ""DayStatus"", ""IsPaid"", ""DayFraction"", ""CreationDate"", ""CreatedBy"", ""Status"")
                  SELECT l.""Id"",
                         gs.day,
                         CASE WHEN l.""LeaveStatus"" BETWEEN 1 AND 4 THEN l.""LeaveStatus"" ELSE 1 END,
                         l.""IsPaid"",
                         CASE WHEN l.""IsHalfDay"" THEN 0.5 ELSE 1.0 END,
                         NOW() AT TIME ZONE 'UTC',
                         'MIGRATION',
                         l.""Status""
                  FROM ""Leaves"" l
                  CROSS JOIN LATERAL generate_series(
                        date_trunc('day', l.""FromDate""),
                        date_trunc('day', COALESCE(l.""ToDate"", l.""FromDate"")),
                        interval '1 day') AS gs(day);");

            // ---------- Old header-level fields replaced by the day rows ----------
            migrationBuilder.DropColumn(
                name: "IsHalfDay",
                table: "Leaves");

            migrationBuilder.DropColumn(
                name: "IsPaid",
                table: "Leaves");

            migrationBuilder.DropColumn(
                name: "IsShortLeave",
                table: "Leaves");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "Leaves");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "6a1a91b4-bf95-41a1-a1bb-1fa7608bb5dd", "a57de858-faec-4e06-892e-dc8c348cc90f" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 7, 10, 10, 37, 4, 168, DateTimeKind.Utc).AddTicks(9539));

            migrationBuilder.CreateIndex(
                name: "IX_Leaves_ApproverEmpNo",
                table: "Leaves",
                column: "ApproverEmpNo");

            migrationBuilder.CreateIndex(
                name: "IX_Leaves_EmpNo",
                table: "Leaves",
                column: "EmpNo");

            migrationBuilder.CreateIndex(
                name: "IX_Leaves_LeaveTypeId",
                table: "Leaves",
                column: "LeaveTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_LeaveDays_LeaveId_Date",
                table: "LeaveDays",
                columns: new[] { "LeaveId", "Date" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Leaves_LeaveTypes_LeaveTypeId",
                table: "Leaves",
                column: "LeaveTypeId",
                principalTable: "LeaveTypes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Leaves_MasterEmployees_ApproverEmpNo",
                table: "Leaves",
                column: "ApproverEmpNo",
                principalTable: "MasterEmployees",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Leaves_MasterEmployees_EmpNo",
                table: "Leaves",
                column: "EmpNo",
                principalTable: "MasterEmployees",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Leaves_LeaveTypes_LeaveTypeId",
                table: "Leaves");

            migrationBuilder.DropForeignKey(
                name: "FK_Leaves_MasterEmployees_ApproverEmpNo",
                table: "Leaves");

            migrationBuilder.DropForeignKey(
                name: "FK_Leaves_MasterEmployees_EmpNo",
                table: "Leaves");

            migrationBuilder.DropTable(
                name: "LeaveDays");

            migrationBuilder.DropIndex(
                name: "IX_Leaves_ApproverEmpNo",
                table: "Leaves");

            migrationBuilder.DropIndex(
                name: "IX_Leaves_EmpNo",
                table: "Leaves");

            migrationBuilder.DropIndex(
                name: "IX_Leaves_LeaveTypeId",
                table: "Leaves");

            migrationBuilder.DropColumn(
                name: "ApproverEmpNo",
                table: "Leaves");

            migrationBuilder.DropColumn(
                name: "LeaveTypeId",
                table: "Leaves");

            // Reverse of the Up() rename — preserves the employee link on rollback.
            migrationBuilder.Sql(@"UPDATE ""Leaves"" SET ""EmpNo"" = 0 WHERE ""EmpNo"" IS NULL;");

            migrationBuilder.AlterColumn<int>(
                name: "EmpNo",
                table: "Leaves",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.RenameColumn(
                name: "EmpNo",
                table: "Leaves",
                newName: "EmployeeId");

            migrationBuilder.AddColumn<bool>(
                name: "IsHalfDay",
                table: "Leaves",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsPaid",
                table: "Leaves",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsShortLeave",
                table: "Leaves",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "Type",
                table: "Leaves",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "63282031-314b-4bc6-8af8-00f90d502edc", "201d574b-a1bb-4217-a78d-dff86968b059" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 7, 10, 10, 9, 37, 642, DateTimeKind.Utc).AddTicks(9157));
        }
    }
}
