using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <summary>
    /// Overtime eligibility moves to the employee (Master Employee "Overtime Allowed" tick); the
    /// HR Policy only supplies the overtime rules. Day-one value is copied from each employee's
    /// policy in force (assigned + active, else the default), counting an attendance-exempt policy
    /// as no overtime, so the Overtime Report shows the same people on the day of deploy.
    /// </summary>
    public partial class MasterEmployee_OvertimeAllowed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "OvertimeAllowed",
                table: "MasterEmployees",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.Sql(@"
                UPDATE ""MasterEmployees"" m
                SET ""OvertimeAllowed"" = COALESCE(
                    (SELECT p.""OvertimeAllowed"" AND p.""AttendanceRequired""
                       FROM ""HRPolicies"" p
                      WHERE p.""Id"" = m.""PolicyId"" AND p.""IsActive""),
                    (SELECT p.""OvertimeAllowed"" AND p.""AttendanceRequired""
                       FROM ""HRPolicies"" p
                      WHERE p.""IsDefault""
                      ORDER BY p.""Id"" LIMIT 1),
                    false);");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OvertimeAllowed",
                table: "MasterEmployees");
        }
    }
}
