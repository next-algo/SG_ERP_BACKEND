using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class InstallmentCustomerRequiredDocsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "InstallmentCustomerRequiredDocs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    BranchCode = table.Column<string>(type: "character varying(3)", nullable: false),
                    AccountCode = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: false),
                    InstallmentDocumentCode = table.Column<string>(type: "character varying(2)", nullable: false),
                    DocumentUrl = table.Column<string>(type: "text", nullable: true),
                    ChangeLogs = table.Column<string>(type: "text", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    ModificationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InstallmentCustomerRequiredDocs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InstallmentCustomerRequiredDocs_Branches_BranchCode",
                        column: x => x.BranchCode,
                        principalTable: "Branches",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_InstallmentCustomerRequiredDocs_InstallmentDocuments_Instal~",
                        column: x => x.InstallmentDocumentCode,
                        principalTable: "InstallmentDocuments",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "e4165bc9-41d2-4107-b013-d55f79b36437", "d13f7ad9-0948-4687-9958-13dcd04fa765" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2025, 5, 14, 7, 31, 13, 84, DateTimeKind.Utc).AddTicks(2440));

            migrationBuilder.CreateIndex(
                name: "IX_InstallmentCustomerRequiredDocs_BranchCode",
                table: "InstallmentCustomerRequiredDocs",
                column: "BranchCode");

            migrationBuilder.CreateIndex(
                name: "IX_InstallmentCustomerRequiredDocs_InstallmentDocumentCode",
                table: "InstallmentCustomerRequiredDocs",
                column: "InstallmentDocumentCode");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InstallmentCustomerRequiredDocs");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "996d71eb-5706-4fa8-95df-691cc00774d1", "982b314b-bed6-4ee0-a014-9710c2c6c94c" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2025, 5, 12, 12, 12, 7, 107, DateTimeKind.Utc).AddTicks(3388));
        }
    }
}
