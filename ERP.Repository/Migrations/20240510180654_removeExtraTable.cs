using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class removeExtraTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrderTransactions");

            migrationBuilder.DropTable(
                name: "OrderHeaders");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "11a5c60b-4317-4357-bd89-c0f6f5d39f3d", "c65d217f-8197-4dc8-8393-0b6082369401" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 5, 10, 18, 6, 53, 867, DateTimeKind.Utc).AddTicks(7678));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OrderHeaders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    BranchCode = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    Address1 = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    Address2 = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    CashReceived = table.Column<double>(type: "double precision", nullable: true),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CustomerName = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    EmployeeCode = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    GSTAmount = table.Column<double>(type: "double precision", nullable: true),
                    GSTPercentage = table.Column<double>(type: "double precision", nullable: true),
                    IncomeTaxAmount = table.Column<double>(type: "double precision", nullable: true),
                    IncomeTaxPercentage = table.Column<double>(type: "double precision", nullable: true),
                    MobileNumber = table.Column<string>(type: "character varying(11)", maxLength: 11, nullable: true),
                    ModificationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<string>(type: "text", nullable: true),
                    PromiseDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ReferenceCode = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: true),
                    Remarks = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    Total = table.Column<double>(type: "double precision", nullable: false),
                    TransactionDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    TransactionNumber = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: true),
                    TransactionYear = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: true),
                    Type = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true)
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
                    BranchCode = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    HeaderId = table.Column<int>(type: "integer", nullable: true),
                    ItemCode = table.Column<string>(type: "character varying(15)", nullable: true),
                    ActualRate = table.Column<double>(type: "double precision", nullable: true),
                    CashCommission = table.Column<double>(type: "double precision", nullable: true),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreditAmount = table.Column<double>(type: "double precision", nullable: false),
                    DebitAmount = table.Column<double>(type: "double precision", nullable: false),
                    Description = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    FixCommission = table.Column<double>(type: "double precision", nullable: true),
                    FixRate = table.Column<double>(type: "double precision", nullable: true),
                    HalafRate = table.Column<double>(type: "double precision", nullable: true),
                    ModificationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<string>(type: "text", nullable: true),
                    OrderNumber = table.Column<string>(type: "text", nullable: true),
                    PurchaseRate = table.Column<double>(type: "double precision", nullable: true),
                    Quantity = table.Column<int>(type: "integer", nullable: false),
                    ReferenceCode = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: true),
                    RetailRate = table.Column<double>(type: "double precision", nullable: true),
                    SaleRate = table.Column<double>(type: "double precision", nullable: true),
                    SalemanRate = table.Column<double>(type: "double precision", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    TransactionDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    TransactionNumber = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: true),
                    TransactionYear = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: true),
                    Type = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true)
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
                values: new object[] { "794dac9e-ac4f-4576-b91b-6d8cb2284b34", "2fc2cb8e-1ab9-4e15-b92b-4b3d393fe61c" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 5, 10, 17, 47, 18, 880, DateTimeKind.Utc).AddTicks(5814));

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
    }
}
