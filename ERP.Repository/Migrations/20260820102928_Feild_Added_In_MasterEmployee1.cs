using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class Feild_Added_In_MasterEmployee1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DocumentVM");

            migrationBuilder.AddColumn<string>(
                name: "Documents",
                table: "MasterEmployees",
                type: "text",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "488f37c9-4d29-49f9-9a03-52895de4c8bb", "f7253e5f-b788-4e22-8d08-bb0ba906e7ab" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 8, 20, 10, 29, 24, 735, DateTimeKind.Utc).AddTicks(3582));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Documents",
                table: "MasterEmployees");

            migrationBuilder.CreateTable(
                name: "DocumentVM",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    DocName = table.Column<string>(type: "text", nullable: true),
                    DocURL = table.Column<string>(type: "text", nullable: true),
                    MasterEmployeeId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DocumentVM", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DocumentVM_MasterEmployees_MasterEmployeeId",
                        column: x => x.MasterEmployeeId,
                        principalTable: "MasterEmployees",
                        principalColumn: "Id");
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "1a771ef1-9195-4720-a6dd-d5a8a29ed661", "85908dfd-c305-45a4-a4b2-cf68a2c54813" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 8, 20, 9, 35, 56, 991, DateTimeKind.Utc).AddTicks(2311));

            migrationBuilder.CreateIndex(
                name: "IX_DocumentVM_MasterEmployeeId",
                table: "DocumentVM",
                column: "MasterEmployeeId");
        }
    }
}
