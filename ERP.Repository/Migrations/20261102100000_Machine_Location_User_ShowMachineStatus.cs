using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <summary>
    /// Attendance machines now belong to a work location (Machines.LocationId), and seeing them is
    /// a per-user switch that is off by default (ShowMachineStatus replaces HideMachineStatus).
    /// Users already picked on a machine keep their access: they get the switch on, unless an
    /// admin had hidden the machines for them.
    /// </summary>
    [DbContext(typeof(DbContext))]
    [Migration("20261102100000_Machine_Location_User_ShowMachineStatus")]
    public partial class Machine_Location_User_ShowMachineStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LocationId",
                table: "Machines",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Machines_LocationId",
                table: "Machines",
                column: "LocationId");

            migrationBuilder.AddForeignKey(
                name: "FK_Machines_BasicMaintenances_LocationId",
                table: "Machines",
                column: "LocationId",
                principalTable: "BasicMaintenances",
                principalColumn: "Id");

            migrationBuilder.AddColumn<bool>(
                name: "ShowMachineStatus",
                table: "AspNetUsers",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.Sql(@"
                UPDATE ""AspNetUsers""
                SET ""ShowMachineStatus"" = TRUE
                WHERE NOT ""HideMachineStatus""
                  AND ""Id"" IN (SELECT unnest(""DashboardUserIds"") FROM ""Machines"");");

            migrationBuilder.DropColumn(
                name: "HideMachineStatus",
                table: "AspNetUsers");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "HideMachineStatus",
                table: "AspNetUsers",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.DropColumn(
                name: "ShowMachineStatus",
                table: "AspNetUsers");

            migrationBuilder.DropForeignKey(
                name: "FK_Machines_BasicMaintenances_LocationId",
                table: "Machines");

            migrationBuilder.DropIndex(
                name: "IX_Machines_LocationId",
                table: "Machines");

            migrationBuilder.DropColumn(
                name: "LocationId",
                table: "Machines");
        }
    }
}
