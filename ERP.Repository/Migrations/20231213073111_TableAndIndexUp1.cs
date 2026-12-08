using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class TableAndIndexUp1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Transactions_AccountCode",
                table: "Transactions");

            migrationBuilder.CreateTable(
                name: "OrderHeaders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    BranchCode = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    TransactionNumber = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: true),
                    TransactionDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Type = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    TransactionYear = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: true),
                    ReferenceCode = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: true),
                    Remarks = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    Total = table.Column<double>(type: "double precision", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    ModificationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderHeaders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrderHeaders_Branches_BranchCode",
                        column: x => x.BranchCode,
                        principalTable: "Branches",
                        principalColumn: "Code");
                });

            migrationBuilder.CreateTable(
                name: "OrderTransactions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    HeaderId = table.Column<int>(type: "integer", nullable: true),
                    TransactionNumber = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: true),
                    TransactionDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    BranchCode = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    TransactionYear = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: true),
                    Type = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    ReferenceCode = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: true),
                    Description = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    DebitAmount = table.Column<double>(type: "double precision", nullable: false),
                    CreditAmount = table.Column<double>(type: "double precision", nullable: false),
                    OrderNumber = table.Column<string>(type: "text", nullable: true),
                    ItemCode = table.Column<string>(type: "character varying(15)", nullable: true),
                    Quantity = table.Column<int>(type: "integer", nullable: false),
                    PurchaseRate = table.Column<double>(type: "double precision", nullable: true),
                    ActualRate = table.Column<double>(type: "double precision", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    ModificationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrderTransactions_Branches_BranchCode",
                        column: x => x.BranchCode,
                        principalTable: "Branches",
                        principalColumn: "Code");
                    table.ForeignKey(
                        name: "FK_OrderTransactions_Items_ItemCode",
                        column: x => x.ItemCode,
                        principalTable: "Items",
                        principalColumn: "ItemCode");
                    table.ForeignKey(
                        name: "FK_OrderTransactions_OrderHeaders_HeaderId",
                        column: x => x.HeaderId,
                        principalTable: "OrderHeaders",
                        principalColumn: "Id");
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "103d1cad-9c02-4510-bbec-8f9944feb8f1", "64559cc6-4cea-4451-b4d4-bd6fd63e253d" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 12, 13, 7, 31, 11, 219, DateTimeKind.Utc).AddTicks(3608));

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_ReferenceCode",
                table: "Transactions",
                column: "ReferenceCode");

            migrationBuilder.CreateIndex(
                name: "IX_Ledgers_ReferenceCode",
                table: "Ledgers",
                column: "ReferenceCode");

            migrationBuilder.CreateIndex(
                name: "IX_OrderHeaders_BranchCode",
                table: "OrderHeaders",
                column: "BranchCode");

            migrationBuilder.CreateIndex(
                name: "IX_OrderTransactions_BranchCode",
                table: "OrderTransactions",
                column: "BranchCode");

            migrationBuilder.CreateIndex(
                name: "IX_OrderTransactions_HeaderId",
                table: "OrderTransactions",
                column: "HeaderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderTransactions_ItemCode",
                table: "OrderTransactions",
                column: "ItemCode");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrderTransactions");

            migrationBuilder.DropTable(
                name: "OrderHeaders");

            migrationBuilder.DropIndex(
                name: "IX_Transactions_ReferenceCode",
                table: "Transactions");

            migrationBuilder.DropIndex(
                name: "IX_Ledgers_ReferenceCode",
                table: "Ledgers");

            migrationBuilder.DropColumn(
                name: "DiscountAmount",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "FurtherTax",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "IncludingTax",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "OrderDate",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "OrderNumber",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "TaxAmount",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "CreditDay",
                table: "Headers");

            migrationBuilder.DropColumn(
                name: "GSTInv",
                table: "Headers");

            migrationBuilder.DropColumn(
                name: "InvDate",
                table: "Headers");

            migrationBuilder.DropColumn(
                name: "OrderDate",
                table: "Headers");

            migrationBuilder.DropColumn(
                name: "OrderNumber",
                table: "Headers");

            migrationBuilder.DropColumn(
                name: "ReferenceDescription",
                table: "Headers");

            migrationBuilder.DropColumn(
                name: "STN",
                table: "Headers");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "8437d80f-610d-4b1f-a7ff-81baa4fcc129", "dc7fa963-67a4-4452-90c9-79f3738493e6" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 12, 12, 7, 53, 24, 43, DateTimeKind.Utc).AddTicks(700));

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_AccountCode",
                table: "Transactions",
                column: "AccountCode");
        }
    }
}
