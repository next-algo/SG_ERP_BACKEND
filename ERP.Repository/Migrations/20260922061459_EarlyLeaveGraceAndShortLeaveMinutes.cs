using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class EarlyLeaveGraceAndShortLeaveMinutes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ShortLeaveFractionOfShift",
                table: "HRPolicies");

            migrationBuilder.AddColumn<int>(
                name: "EarlyLeaveGraceMinutes",
                table: "HRPolicies",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ShortLeaveMinutes",
                table: "HRPolicies",
                type: "integer",
                nullable: false,
                defaultValue: 30);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EarlyLeaveGraceMinutes",
                table: "HRPolicies");

            migrationBuilder.DropColumn(
                name: "ShortLeaveMinutes",
                table: "HRPolicies");

            migrationBuilder.AddColumn<decimal>(
                name: "ShortLeaveFractionOfShift",
                table: "HRPolicies",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);
        }
    }
}
