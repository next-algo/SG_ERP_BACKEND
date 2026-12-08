using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class InstallerPriceList_Table_Added : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "InstallerPriceList",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    InstallerId = table.Column<int>(type: "integer", nullable: true),
                    CompanyCode = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    Rate = table.Column<double>(type: "double precision", nullable: true),
                    ChangeLogs = table.Column<string>(type: "text", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    ModificationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InstallerPriceList", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InstallerPriceList_BasicMaintenances_InstallerId",
                        column: x => x.InstallerId,
                        principalTable: "BasicMaintenances",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_InstallerPriceList_Companies_CompanyCode",
                        column: x => x.CompanyCode,
                        principalTable: "Companies",
                        principalColumn: "Code");
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "dda839d3-456c-421f-a10f-219209d56c1e", "8fe37c7e-ce13-4962-8229-ec61e5a71ad3" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 5, 19, 11, 51, 15, 103, DateTimeKind.Utc).AddTicks(8756));

            migrationBuilder.CreateIndex(
                name: "IX_InstallerPriceList_CompanyCode",
                table: "InstallerPriceList",
                column: "CompanyCode");

            migrationBuilder.CreateIndex(
                name: "IX_InstallerPriceList_InstallerId",
                table: "InstallerPriceList",
                column: "InstallerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InstallerPriceList");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "df5829aa-7fef-4775-8680-1437be7516f2", "f9142fad-780c-443a-9fae-6273a81959f7" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 5, 18, 6, 14, 43, 446, DateTimeKind.Utc).AddTicks(2438));
        }
    }
}
