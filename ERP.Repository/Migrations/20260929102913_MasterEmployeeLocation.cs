using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class MasterEmployeeLocation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LocationId",
                table: "MasterEmployees",
                type: "integer",
                nullable: true);


            migrationBuilder.CreateIndex(
                name: "IX_MasterEmployees_LocationId",
                table: "MasterEmployees",
                column: "LocationId");

            migrationBuilder.AddForeignKey(
                name: "FK_MasterEmployees_BasicMaintenances_LocationId",
                table: "MasterEmployees",
                column: "LocationId",
                principalTable: "BasicMaintenances",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MasterEmployees_BasicMaintenances_LocationId",
                table: "MasterEmployees");

            migrationBuilder.DropIndex(
                name: "IX_MasterEmployees_LocationId",
                table: "MasterEmployees");

            migrationBuilder.DropColumn(
                name: "LocationId",
                table: "MasterEmployees");

        }
    }
}
