using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <summary>
    /// Attendance machines are now shown purely by location (the User form's Location Access plus
    /// the machine's "Also show to" list), so the per-user Show Machine Status switch is gone.
    /// </summary>
    [DbContext(typeof(DbContext))]
    [Migration("20261103090000_User_Drop_ShowMachineStatus")]
    public partial class User_Drop_ShowMachineStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ShowMachineStatus",
                table: "AspNetUsers");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "ShowMachineStatus",
                table: "AspNetUsers",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }
    }
}
