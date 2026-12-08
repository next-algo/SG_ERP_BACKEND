using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class Branch_NTN_STRN_Added : Migration
    {
        //Scaffolding also emitted UpdateData for the seeded ADMIN user and branch 001.
        //Those come from HasData (DateTime.UtcNow / regenerated Identity stamps), not from
        //this change, and re-applying them would reset the admin's SecurityStamp and
        //overwrite branch 001's CreationDate. Removed on purpose.

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "NTN",
                table: "Branches",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "STRN",
                table: "Branches",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NTN",
                table: "Branches");

            migrationBuilder.DropColumn(
                name: "STRN",
                table: "Branches");
        }
    }
}
