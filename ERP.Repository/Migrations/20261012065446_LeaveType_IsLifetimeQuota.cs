using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class LeaveType_IsLifetimeQuota : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // false = fresh quota per request (Death, Maternity); HR switches it on for
            // types whose quota is a total for the whole job (Umrah).
            migrationBuilder.AddColumn<bool>(
                name: "IsLifetimeQuota",
                table: "LeaveTypes",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsLifetimeQuota",
                table: "LeaveTypes");
        }
    }
}
