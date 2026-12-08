using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class Machine_DashboardUserIds_User_HideMachineStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Users who see the machine on their dashboard; existing machines start with nobody picked.
            migrationBuilder.AddColumn<List<string>>(
                name: "DashboardUserIds",
                table: "Machines",
                type: "text[]",
                nullable: false,
                defaultValueSql: "'{}'");

            migrationBuilder.AddColumn<bool>(
                name: "HideMachineStatus",
                table: "AspNetUsers",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DashboardUserIds",
                table: "Machines");

            migrationBuilder.DropColumn(
                name: "HideMachineStatus",
                table: "AspNetUsers");
        }
    }
}
