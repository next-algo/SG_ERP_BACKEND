using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class installmentDocHeader : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "InstallmentDocumentHeaders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TransactionNumber = table.Column<string>(type: "text", nullable: true),
                    TransactionType = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    TransactionDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    BranchCode = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    AccountCode = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: true),
                    CustomerName = table.Column<string>(type: "text", nullable: true),
                    Remarks = table.Column<string>(type: "text", nullable: true),
                    Total = table.Column<double>(type: "double precision", nullable: false),
                    ChangeLogs = table.Column<string>(type: "text", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    ModificationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InstallmentDocumentHeaders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InstallmentDocumentHeaders_Branches_BranchCode",
                        column: x => x.BranchCode,
                        principalTable: "Branches",
                        principalColumn: "Code");
                });

            migrationBuilder.CreateTable(
                name: "InstallmentDocumentTransactions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    InstallmentDocumentHeaderId = table.Column<int>(type: "integer", nullable: true),
                    InstallmentDocumentCode = table.Column<string>(type: "character varying(2)", nullable: false),
                    Quantity = table.Column<int>(type: "integer", nullable: false),
                    InstallmentStoreCode = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    ChangeLogs = table.Column<string>(type: "text", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    ModificationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InstallmentDocumentTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InstallmentDocumentTransactions_InstallmentDocumentHeaders_~",
                        column: x => x.InstallmentDocumentHeaderId,
                        principalTable: "InstallmentDocumentHeaders",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_InstallmentDocumentTransactions_InstallmentDocuments_Instal~",
                        column: x => x.InstallmentDocumentCode,
                        principalTable: "InstallmentDocuments",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_InstallmentDocumentTransactions_InstallmentStores_Installme~",
                        column: x => x.InstallmentStoreCode,
                        principalTable: "InstallmentStores",
                        principalColumn: "Code");
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "b2bcd23f-8238-4dcc-a210-325312b7a262", "b4cca094-bd0d-419c-92f5-06333ac840a3" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2025, 5, 16, 10, 37, 46, 906, DateTimeKind.Utc).AddTicks(2887));

            migrationBuilder.CreateIndex(
                name: "IX_InstallmentDocumentHeaders_AccountCode",
                table: "InstallmentDocumentHeaders",
                column: "AccountCode");

            migrationBuilder.CreateIndex(
                name: "IX_InstallmentDocumentHeaders_BranchCode",
                table: "InstallmentDocumentHeaders",
                column: "BranchCode");

            migrationBuilder.CreateIndex(
                name: "IX_InstallmentDocumentHeaders_TransactionType_TransactionNumber",
                table: "InstallmentDocumentHeaders",
                columns: new[] { "TransactionType", "TransactionNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_InstallmentDocumentTransactions_InstallmentDocumentCode",
                table: "InstallmentDocumentTransactions",
                column: "InstallmentDocumentCode");

            migrationBuilder.CreateIndex(
                name: "IX_InstallmentDocumentTransactions_InstallmentDocumentHeaderId",
                table: "InstallmentDocumentTransactions",
                column: "InstallmentDocumentHeaderId");

            migrationBuilder.CreateIndex(
                name: "IX_InstallmentDocumentTransactions_InstallmentStoreCode",
                table: "InstallmentDocumentTransactions",
                column: "InstallmentStoreCode");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InstallmentDocumentTransactions");

            migrationBuilder.DropTable(
                name: "InstallmentDocumentHeaders");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "e2e7e63f-3d09-46ff-a0c1-b8de0d1a96bf", "a4e6415a-7053-433b-b0e1-6ece654c75e6" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2025, 5, 14, 10, 12, 27, 123, DateTimeKind.Utc).AddTicks(5896));
        }
    }
}
