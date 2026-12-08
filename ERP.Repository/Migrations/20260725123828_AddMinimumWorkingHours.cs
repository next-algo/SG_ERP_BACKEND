using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class AddMinimumWorkingHours : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "MinimumWorkingHours",
                table: "HRPolicies",
                type: "numeric",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MinimumWorkingHoursOutcome",
                table: "HRPolicies",
                type: "integer",
                nullable: false,
                defaultValue: 0);

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MinimumWorkingHours",
                table: "HRPolicies");

            migrationBuilder.DropColumn(
                name: "MinimumWorkingHoursOutcome",
                table: "HRPolicies");
        }
    }
}
