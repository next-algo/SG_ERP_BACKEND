using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class InstallmentTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Installment_Headers",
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
                    EmployeeCode = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    CustomerName = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    ReferenceDescription = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    GSTInv = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    InvDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreditDay = table.Column<int>(type: "integer", nullable: true),
                    OrderNumber = table.Column<string>(type: "text", nullable: true),
                    OrderDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Address1 = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    Address2 = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    MobileNumber = table.Column<string>(type: "character varying(11)", maxLength: 11, nullable: true),
                    CashReceived = table.Column<double>(type: "double precision", nullable: true),
                    TotalInstallments = table.Column<double>(type: "double precision", nullable: true),
                    InstallmentAmount = table.Column<double>(type: "double precision", nullable: true),
                    PromiseDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ChequeNumber = table.Column<string>(type: "character varying(25)", maxLength: 25, nullable: true),
                    ChequeDate = table.Column<DateOnly>(type: "date", nullable: true),
                    IssueDate = table.Column<DateOnly>(type: "date", nullable: true),
                    IssueNumber = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: true),
                    HOCode = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: true),
                    TrnId = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    CNIC = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    NTN = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    STN = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    SalaryCode = table.Column<string>(type: "text", nullable: true),
                    SalaryType = table.Column<string>(type: "text", nullable: true),
                    StoreCode = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    CreationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    ModificationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Installment_Headers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Installment_Headers_Branches_BranchCode",
                        column: x => x.BranchCode,
                        principalTable: "Branches",
                        principalColumn: "Code");
                    table.ForeignKey(
                        name: "FK_Installment_Headers_Stores_StoreCode",
                        column: x => x.StoreCode,
                        principalTable: "Stores",
                        principalColumn: "Code");
                });

            migrationBuilder.CreateTable(
                name: "Installment_Details",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TransactionNumber = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: true),
                    CompanyCode = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    TransactionYear = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: true),
                    Type = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    AccountCode = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: true),
                    ReferenceCode = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: true),
                    Description = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    DebitAmount = table.Column<double>(type: "double precision", nullable: false),
                    CreditAmount = table.Column<double>(type: "double precision", nullable: false),
                    HeaderId = table.Column<int>(type: "integer", nullable: true),
                    TransactionDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    TaxAmount = table.Column<double>(type: "double precision", nullable: false),
                    FurtherTax = table.Column<double>(type: "double precision", nullable: false),
                    IncomeTax = table.Column<double>(type: "double precision", nullable: false),
                    DiscountAmount = table.Column<double>(type: "double precision", nullable: false),
                    OrderNumber = table.Column<string>(type: "text", nullable: true),
                    OrderDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ItemCode = table.Column<string>(type: "character varying(15)", nullable: true),
                    Quantity = table.Column<int>(type: "integer", nullable: false),
                    EmployeeCode = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    PurchaseRate = table.Column<double>(type: "double precision", nullable: true),
                    SaleRate = table.Column<double>(type: "double precision", nullable: true),
                    SalemanRate = table.Column<double>(type: "double precision", nullable: true),
                    FixRate = table.Column<double>(type: "double precision", nullable: true),
                    ActualRate = table.Column<double>(type: "double precision", nullable: true),
                    AverageRate = table.Column<double>(type: "double precision", nullable: true),
                    HalafRate = table.Column<double>(type: "double precision", nullable: true),
                    LockRate = table.Column<double>(type: "double precision", nullable: true),
                    RetailRate = table.Column<double>(type: "double precision", nullable: true),
                    CashCommission = table.Column<double>(type: "double precision", nullable: true),
                    FixCommission = table.Column<double>(type: "double precision", nullable: true),
                    StoreCode = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    InstallmentCode = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: true),
                    InstallmentAmount = table.Column<double>(type: "double precision", nullable: true),
                    Installment_HeaderId = table.Column<int>(type: "integer", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    ModificationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Installment_Details", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Installment_Details_Branches_CompanyCode",
                        column: x => x.CompanyCode,
                        principalTable: "Branches",
                        principalColumn: "Code");
                    table.ForeignKey(
                        name: "FK_Installment_Details_Headers_HeaderId",
                        column: x => x.HeaderId,
                        principalTable: "Headers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Installment_Details_Installment_Headers_Installment_HeaderId",
                        column: x => x.Installment_HeaderId,
                        principalTable: "Installment_Headers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Installment_Details_Items_ItemCode",
                        column: x => x.ItemCode,
                        principalTable: "Items",
                        principalColumn: "ItemCode");
                    table.ForeignKey(
                        name: "FK_Installment_Details_Stores_StoreCode",
                        column: x => x.StoreCode,
                        principalTable: "Stores",
                        principalColumn: "Code");
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "b0f106cd-5e51-4353-a902-7fcb994ea04c", "0c0c572d-8200-462d-89d9-1964dbaf8c84" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 12, 23, 11, 43, 8, 672, DateTimeKind.Utc).AddTicks(5010));

            migrationBuilder.CreateIndex(
                name: "IX_Installment_Details_CompanyCode",
                table: "Installment_Details",
                column: "CompanyCode");

            migrationBuilder.CreateIndex(
                name: "IX_Installment_Details_EmployeeCode",
                table: "Installment_Details",
                column: "EmployeeCode");

            migrationBuilder.CreateIndex(
                name: "IX_Installment_Details_HeaderId",
                table: "Installment_Details",
                column: "HeaderId");

            migrationBuilder.CreateIndex(
                name: "IX_Installment_Details_Installment_HeaderId",
                table: "Installment_Details",
                column: "Installment_HeaderId");

            migrationBuilder.CreateIndex(
                name: "IX_Installment_Details_InstallmentCode",
                table: "Installment_Details",
                column: "InstallmentCode");

            migrationBuilder.CreateIndex(
                name: "IX_Installment_Details_ItemCode",
                table: "Installment_Details",
                column: "ItemCode");

            migrationBuilder.CreateIndex(
                name: "IX_Installment_Details_ReferenceCode",
                table: "Installment_Details",
                column: "ReferenceCode");

            migrationBuilder.CreateIndex(
                name: "IX_Installment_Details_StoreCode",
                table: "Installment_Details",
                column: "StoreCode");

            migrationBuilder.CreateIndex(
                name: "IX_Installment_Details_TransactionDate",
                table: "Installment_Details",
                column: "TransactionDate");

            migrationBuilder.CreateIndex(
                name: "IX_Installment_Details_TransactionYear",
                table: "Installment_Details",
                column: "TransactionYear");

            migrationBuilder.CreateIndex(
                name: "IX_Installment_Details_Type",
                table: "Installment_Details",
                column: "Type");

            migrationBuilder.CreateIndex(
                name: "IX_Installment_Headers_BranchCode",
                table: "Installment_Headers",
                column: "BranchCode");

            migrationBuilder.CreateIndex(
                name: "IX_Installment_Headers_ReferenceCode",
                table: "Installment_Headers",
                column: "ReferenceCode");

            migrationBuilder.CreateIndex(
                name: "IX_Installment_Headers_StoreCode",
                table: "Installment_Headers",
                column: "StoreCode");

            migrationBuilder.CreateIndex(
                name: "IX_Installment_Headers_TransactionDate",
                table: "Installment_Headers",
                column: "TransactionDate");

            migrationBuilder.CreateIndex(
                name: "IX_Installment_Headers_TransactionYear",
                table: "Installment_Headers",
                column: "TransactionYear");

            migrationBuilder.CreateIndex(
                name: "IX_Installment_Headers_Type",
                table: "Installment_Headers",
                column: "Type");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Installment_Details");

            migrationBuilder.DropTable(
                name: "Installment_Headers");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "378380e8-f016-4bdf-8edc-e3e7c65aeb78", "c6adf320-5f5d-4793-8cfc-6d368befb323" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 12, 22, 12, 51, 2, 941, DateTimeKind.Utc).AddTicks(7031));
        }
    }
}
