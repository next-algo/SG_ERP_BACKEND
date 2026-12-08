using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class detailable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Details",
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
                    AccountCode = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: true),
                    ReferenceCode = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: true),
                    Description = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    DebitAmount = table.Column<double>(type: "double precision", nullable: false),
                    CreditAmount = table.Column<double>(type: "double precision", nullable: false),
                    TaxAmount = table.Column<double>(type: "double precision", nullable: false),
                    NetAmount = table.Column<double>(type: "double precision", nullable: false),
                    EmployeeCode = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    EmployeeDay = table.Column<double>(type: "double precision", nullable: true),
                    SalaryAmount = table.Column<double>(type: "double precision", nullable: true),
                    IncentiveAmount = table.Column<double>(type: "double precision", nullable: true),
                    OverTime = table.Column<double>(type: "double precision", nullable: true),
                    GrossAmount = table.Column<double>(type: "double precision", nullable: true),
                    EOBAmount = table.Column<double>(type: "double precision", nullable: true),
                    LoanDeduction = table.Column<double>(type: "double precision", nullable: true),
                    AdvanceAmount = table.Column<double>(type: "double precision", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    ModificationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Details", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Details_Branches_BranchCode",
                        column: x => x.BranchCode,
                        principalTable: "Branches",
                        principalColumn: "Code");
                    table.ForeignKey(
                        name: "FK_Details_Headers_HeaderId",
                        column: x => x.HeaderId,
                        principalTable: "Headers",
                        principalColumn: "Id");
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "6d75cbf4-02b8-4c11-adca-8db4dac49466", "9557604c-3174-42f0-b3b4-7ffcca3e1f42" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 2, 15, 12, 4, 42, 464, DateTimeKind.Utc).AddTicks(2904));

            migrationBuilder.CreateIndex(
                name: "IX_Details_AccountCode",
                table: "Details",
                column: "AccountCode");

            migrationBuilder.CreateIndex(
                name: "IX_Details_BranchCode",
                table: "Details",
                column: "BranchCode");

            migrationBuilder.CreateIndex(
                name: "IX_Details_EmployeeCode",
                table: "Details",
                column: "EmployeeCode");

            migrationBuilder.CreateIndex(
                name: "IX_Details_HeaderId",
                table: "Details",
                column: "HeaderId");

            migrationBuilder.CreateIndex(
                name: "IX_Details_ReferenceCode",
                table: "Details",
                column: "ReferenceCode");

            migrationBuilder.CreateIndex(
                name: "IX_Details_TransactionDate",
                table: "Details",
                column: "TransactionDate");

            migrationBuilder.CreateIndex(
                name: "IX_Details_TransactionYear",
                table: "Details",
                column: "TransactionYear");

            migrationBuilder.CreateIndex(
                name: "IX_Details_Type",
                table: "Details",
                column: "Type");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Details");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "6a16eebd-2cd2-4a39-a8c8-1a3b0c03a292", "e8e41c77-5fa9-4428-a2c0-c35c3ac8914c" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 2, 15, 11, 17, 10, 859, DateTimeKind.Utc).AddTicks(9713));
        }
    }
}
