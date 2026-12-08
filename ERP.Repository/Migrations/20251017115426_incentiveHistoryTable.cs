using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class incentiveHistoryTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "IncentiveHistories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PurchaseField = table.Column<string>(type: "text", nullable: true),
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ItemCode = table.Column<string>(type: "character varying(15)", nullable: true),
                    CompanyCode = table.Column<string>(type: "character varying(4)", nullable: true),
                    PurchaseQuantity = table.Column<int>(type: "integer", nullable: false),
                    PurchaseAmount = table.Column<int>(type: "integer", nullable: false),
                    SaleQuantity = table.Column<int>(type: "integer", nullable: false),
                    SaleAmount = table.Column<int>(type: "integer", nullable: false),
                    EarlyPaymentDiscount = table.Column<double>(type: "double precision", nullable: false),
                    RebateDiscount = table.Column<double>(type: "double precision", nullable: false),
                    SpecialDiscount = table.Column<double>(type: "double precision", nullable: false),
                    SlabDiscount = table.Column<double>(type: "double precision", nullable: false),
                    SellInIncentive = table.Column<double>(type: "double precision", nullable: false),
                    QuarterDiscount = table.Column<double>(type: "double precision", nullable: false),
                    TourDiscount = table.Column<double>(type: "double precision", nullable: false),
                    Other1 = table.Column<double>(type: "double precision", nullable: false),
                    Other2 = table.Column<double>(type: "double precision", nullable: false),
                    Other3 = table.Column<double>(type: "double precision", nullable: false),
                    Other4 = table.Column<double>(type: "double precision", nullable: false),
                    Other5 = table.Column<double>(type: "double precision", nullable: false),
                    AnnualIncentive = table.Column<double>(type: "double precision", nullable: false),
                    SellOutIncentive = table.Column<double>(type: "double precision", nullable: false),
                    SalesmanCommission = table.Column<double>(type: "double precision", nullable: true),
                    ChangeLogs = table.Column<string>(type: "text", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    ModificationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IncentiveHistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IncentiveHistories_Companies_CompanyCode",
                        column: x => x.CompanyCode,
                        principalTable: "Companies",
                        principalColumn: "Code");
                    table.ForeignKey(
                        name: "FK_IncentiveHistories_Items_ItemCode",
                        column: x => x.ItemCode,
                        principalTable: "Items",
                        principalColumn: "ItemCode");
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "a6e60f52-fe69-4e37-a86a-acaf39c9d069", "01de2100-7728-4419-b09e-5962bf1e09d8" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2025, 10, 17, 11, 54, 24, 277, DateTimeKind.Utc).AddTicks(1863));

            migrationBuilder.CreateIndex(
                name: "IX_IncentiveHistories_CompanyCode",
                table: "IncentiveHistories",
                column: "CompanyCode");

            migrationBuilder.CreateIndex(
                name: "IX_IncentiveHistories_Date",
                table: "IncentiveHistories",
                column: "Date");

            migrationBuilder.CreateIndex(
                name: "IX_IncentiveHistories_ItemCode",
                table: "IncentiveHistories",
                column: "ItemCode");

            migrationBuilder.CreateIndex(
                name: "IX_IncentiveHistories_PurchaseField",
                table: "IncentiveHistories",
                column: "PurchaseField");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "IncentiveHistories");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "899978ef-b02a-4359-948a-5bec4b336c21", "5c44fc15-2a0a-4048-af7a-0fc13f4e5762" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2025, 8, 8, 5, 11, 16, 390, DateTimeKind.Utc).AddTicks(6661));
        }
    }
}
