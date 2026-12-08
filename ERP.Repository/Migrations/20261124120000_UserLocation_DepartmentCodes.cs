using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <summary>
    /// Department Access inside each Location Access row (STM-1390). "ALL" = every department,
    /// otherwise comma-separated Department codes; blank = nothing from that location.
    /// Existing rows keep their access ("ALL"), except HEAD OFFICE (LOC 001): there an admin
    /// picks each user's departments, until then that user sees nobody from Head Office.
    /// </summary>
    public partial class UserLocation_DepartmentCodes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DepartmentCodes",
                table: "UserLocations",
                type: "text",
                nullable: true);

            migrationBuilder.Sql(@"
                UPDATE ""UserLocations"" ul
                SET ""DepartmentCodes"" = 'ALL'
                WHERE ul.""LocationId"" IS NULL
                   OR ul.""LocationId"" NOT IN (
                        SELECT l.""Id"" FROM ""BasicMaintenances"" l
                        WHERE l.""Type"" = 'LOC' AND l.""Code"" = '001');");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DepartmentCodes",
                table: "UserLocations");
        }
    }
}
