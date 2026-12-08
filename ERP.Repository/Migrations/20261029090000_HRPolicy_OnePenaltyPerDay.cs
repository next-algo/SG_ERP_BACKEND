using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <summary>
    /// HRPolicy.OnePenaltyPerDay - when the arrival is already penalised, the departure side that
    /// day (short / early leave, missing clock-out) is not counted. Existing policies get it ON:
    /// HR asked for one penalty per day company-wide.
    /// </summary>
    [DbContext(typeof(DbContext))]
    [Migration("20261029090000_HRPolicy_OnePenaltyPerDay")]
    public partial class HRPolicy_OnePenaltyPerDay : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "OnePenaltyPerDay",
                table: "HRPolicies",
                type: "boolean",
                nullable: false,
                defaultValue: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OnePenaltyPerDay",
                table: "HRPolicies");
        }
    }
}
