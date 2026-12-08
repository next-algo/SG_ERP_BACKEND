using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class WeeklyOff_HalfDayEndTime : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<TimeSpan>(
                name: "HalfDayEndTime",
                table: "HRPolicyWeeklyOffs",
                type: "interval",
                nullable: true);

            migrationBuilder.AddColumn<TimeSpan>(
                name: "HalfDayEndTime",
                table: "HRPolicySeasonalWindowOffs",
                type: "interval",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HalfDayEndTime",
                table: "HRPolicyWeeklyOffs");

            migrationBuilder.DropColumn(
                name: "HalfDayEndTime",
                table: "HRPolicySeasonalWindowOffs");
        }
    }
}
