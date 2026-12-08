using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class quotationTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Quotation_Header",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    BranchCode = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    TransactionNumber = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: true),
                    TransactionDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CustomerName = table.Column<string>(type: "text", nullable: true),
                    Address = table.Column<string>(type: "text", nullable: true),
                    EmployeeCode = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    GSTPercentage = table.Column<double>(type: "double precision", nullable: true),
                    GSTAmount = table.Column<double>(type: "double precision", nullable: true),
                    IncomeTaxPercentage = table.Column<double>(type: "double precision", nullable: true),
                    IncomeTaxAmount = table.Column<double>(type: "double precision", nullable: true),
                    Total = table.Column<double>(type: "double precision", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    ModificationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Quotation_Header", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Quotation_Header_Branches_BranchCode",
                        column: x => x.BranchCode,
                        principalTable: "Branches",
                        principalColumn: "Code");
                });

            migrationBuilder.CreateTable(
                name: "Quotation_Detail",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    HeaderId = table.Column<int>(type: "integer", nullable: true),
                    TransactionNumber = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: true),
                    TransactionDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    BranchCode = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    ItemCode = table.Column<string>(type: "character varying(15)", nullable: true),
                    Description = table.Column<string>(type: "text", nullable: true),
                    Quantity = table.Column<int>(type: "integer", nullable: false),
                    SaleRate = table.Column<double>(type: "double precision", nullable: true),
                    TotalAmount = table.Column<double>(type: "double precision", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    ModificationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Quotation_Detail", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Quotation_Detail_Branches_BranchCode",
                        column: x => x.BranchCode,
                        principalTable: "Branches",
                        principalColumn: "Code");
                    table.ForeignKey(
                        name: "FK_Quotation_Detail_Items_ItemCode",
                        column: x => x.ItemCode,
                        principalTable: "Items",
                        principalColumn: "ItemCode");
                    table.ForeignKey(
                        name: "FK_Quotation_Detail_Quotation_Header_HeaderId",
                        column: x => x.HeaderId,
                        principalTable: "Quotation_Header",
                        principalColumn: "Id");
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "ccf7f3b0-1bd5-453a-b181-ea82ce10b7b0", "4be854e8-354b-4b5c-bee6-8ec23307d619" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 3, 22, 9, 34, 7, 567, DateTimeKind.Utc).AddTicks(2030));

            migrationBuilder.CreateIndex(
                name: "IX_Quotation_Detail_BranchCode",
                table: "Quotation_Detail",
                column: "BranchCode");

            migrationBuilder.CreateIndex(
                name: "IX_Quotation_Detail_HeaderId",
                table: "Quotation_Detail",
                column: "HeaderId");

            migrationBuilder.CreateIndex(
                name: "IX_Quotation_Detail_ItemCode",
                table: "Quotation_Detail",
                column: "ItemCode");

            migrationBuilder.CreateIndex(
                name: "IX_Quotation_Header_BranchCode",
                table: "Quotation_Header",
                column: "BranchCode");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Quotation_Detail");

            migrationBuilder.DropTable(
                name: "Quotation_Header");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "41977548-a947-49eb-ac45-bffadabc1eab", "114d600b-b07d-4a97-9147-01e0f9468b03" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 3, 20, 11, 1, 36, 393, DateTimeKind.Utc).AddTicks(2327));
        }
    }
}
