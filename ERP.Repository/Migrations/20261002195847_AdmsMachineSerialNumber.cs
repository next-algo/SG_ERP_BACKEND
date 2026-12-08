using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class AdmsMachineSerialNumber : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ConnectionType",
                table: "Machines",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SerialNumber",
                table: "Machines",
                type: "text",
                nullable: true);

            // Every machine registered before ADMS support is a relay (laptop) machine.
            migrationBuilder.Sql("UPDATE \"Machines\" SET \"ConnectionType\" = 'Relay' WHERE \"ConnectionType\" IS NULL;");

            migrationBuilder.CreateIndex(
                name: "IX_Machines_SerialNumber",
                table: "Machines",
                column: "SerialNumber",
                unique: true,
                filter: "\"Status\" <> 5");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Machines_SerialNumber",
                table: "Machines");

            migrationBuilder.DropColumn(
                name: "ConnectionType",
                table: "Machines");

            migrationBuilder.DropColumn(
                name: "SerialNumber",
                table: "Machines");
        }
    }
}
