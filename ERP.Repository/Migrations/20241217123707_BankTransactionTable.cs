using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class BankTransactionTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BankTransactions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Amount = table.Column<double>(type: "double precision", nullable: true),
                    ReferenceNumber = table.Column<string>(type: "text", nullable: true),
                    AccountTitle = table.Column<string>(type: "text", nullable: true),
                    FromBank = table.Column<string>(type: "text", nullable: true),
                    ToBank = table.Column<string>(type: "text", nullable: true),
                    TransactionDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    InvoiceId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BankTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BankTransactions_Headers_InvoiceId",
                        column: x => x.InvoiceId,
                        principalTable: "Headers",
                        principalColumn: "Id");
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "4ac1295e-db0a-4809-baa1-b361b2fa0ffe", "4bd03e11-00ce-4e15-ac93-c228d4330161" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 12, 17, 12, 37, 5, 15, DateTimeKind.Utc).AddTicks(3733));

            migrationBuilder.CreateIndex(
                name: "IX_BankTransactions_AccountTitle",
                table: "BankTransactions",
                column: "AccountTitle");

            migrationBuilder.CreateIndex(
                name: "IX_BankTransactions_Amount",
                table: "BankTransactions",
                column: "Amount");

            migrationBuilder.CreateIndex(
                name: "IX_BankTransactions_FromBank",
                table: "BankTransactions",
                column: "FromBank");

            migrationBuilder.CreateIndex(
                name: "IX_BankTransactions_InvoiceId",
                table: "BankTransactions",
                column: "InvoiceId");

            migrationBuilder.CreateIndex(
                name: "IX_BankTransactions_ReferenceNumber",
                table: "BankTransactions",
                column: "ReferenceNumber");

            migrationBuilder.CreateIndex(
                name: "IX_BankTransactions_ToBank",
                table: "BankTransactions",
                column: "ToBank");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BankTransactions");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "3912e744-7814-4d01-b5b5-cb2320161df1", "aae86090-d592-4a75-9b87-af1e236b3a65" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 11, 28, 13, 40, 4, 587, DateTimeKind.Utc).AddTicks(7678));
        }
    }
}
