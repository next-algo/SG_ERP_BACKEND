using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <summary>
    /// Adds the "HR" role: HR staff get the full Leave Approvals inbox (every pending request,
    /// including employees with no Report To) without the other Admin powers. The Id follows
    /// the fixed ids the User form uses for its role list.
    /// </summary>
    public partial class Role_HR : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                INSERT INTO ""AspNetRoles"" (""Id"", ""Name"", ""NormalizedName"", ""ConcurrencyStamp"")
                SELECT 'aab364b0-f7ce-4e55-a2e3-b907ea257h01', 'HR', 'HR', '659cb764-1f0b-458b-bh01-79e5c8257297'
                WHERE NOT EXISTS (SELECT 1 FROM ""AspNetRoles"" WHERE ""NormalizedName"" = 'HR');");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Users still on HR go back to User so no login is left with a missing role.
            migrationBuilder.Sql(@"
                UPDATE ""AspNetUsers"" SET ""IRoleId"" = 'aab364b0-f7ce-4e55-a2e3-b907ea257b45'
                WHERE ""IRoleId"" = 'aab364b0-f7ce-4e55-a2e3-b907ea257h01';
                DELETE FROM ""AspNetUserRoles"" WHERE ""RoleId"" = 'aab364b0-f7ce-4e55-a2e3-b907ea257h01';
                DELETE FROM ""AspNetRoles"" WHERE ""Id"" = 'aab364b0-f7ce-4e55-a2e3-b907ea257h01';");
        }
    }
}
