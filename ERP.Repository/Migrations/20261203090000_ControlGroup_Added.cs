using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class ControlGroup_Added : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ControlGroupCode",
                table: "Controls",
                type: "character varying(4)",
                maxLength: 4,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ControlGroups",
                columns: table => new
                {
                    Code = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: false),
                    Name = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    CreationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    ModificationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ControlGroups", x => x.Code);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Controls_ControlGroupCode",
                table: "Controls",
                column: "ControlGroupCode");

            migrationBuilder.AddForeignKey(
                name: "FK_Controls_ControlGroups_ControlGroupCode",
                table: "Controls",
                column: "ControlGroupCode",
                principalTable: "ControlGroups",
                principalColumn: "Code");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Controls_ControlGroups_ControlGroupCode",
                table: "Controls");

            migrationBuilder.DropTable(
                name: "ControlGroups");

            migrationBuilder.DropIndex(
                name: "IX_Controls_ControlGroupCode",
                table: "Controls");

            migrationBuilder.DropColumn(
                name: "ControlGroupCode",
                table: "Controls");
        }
    }
}
