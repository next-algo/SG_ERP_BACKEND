using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class Installer_Header_And_Installer_Details : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "InstallerHeader",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TransactionNumber = table.Column<string>(type: "text", nullable: false),
                    TransactionDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CustomerName = table.Column<string>(type: "text", nullable: true),
                    CustomerAddress = table.Column<string>(type: "text", nullable: true),
                    MobileNumber = table.Column<string>(type: "text", nullable: true),
                    SalesMan = table.Column<string>(type: "text", nullable: true),
                    InvoiceId = table.Column<int>(type: "integer", nullable: true),
                    BranchCode = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    Remarks = table.Column<string>(type: "text", nullable: true),
                    ForwardOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CompletedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ChangeLogs = table.Column<string>(type: "text", nullable: true),
                    FollowUp1Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    FollowUp1Remarks = table.Column<string>(type: "text", nullable: true),
                    FollowUp2Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    FollowUp2Remarks = table.Column<string>(type: "text", nullable: true),
                    FollowUp3Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    FollowUp3Remarks = table.Column<string>(type: "text", nullable: true),
                    FollowUp4Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    FollowUp4Remarks = table.Column<string>(type: "text", nullable: true),
                    InstallerStatus = table.Column<string>(type: "text", nullable: true),
                    StatusChangeLogs = table.Column<string>(type: "text", nullable: true),
                    IsCustomerSatisfied = table.Column<bool>(type: "boolean", nullable: true),
                    CustomerRemarks = table.Column<string>(type: "text", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    ModificationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InstallerHeader", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InstallerHeader_Branches_BranchCode",
                        column: x => x.BranchCode,
                        principalTable: "Branches",
                        principalColumn: "Code");
                    table.ForeignKey(
                        name: "FK_InstallerHeader_Headers_InvoiceId",
                        column: x => x.InvoiceId,
                        principalTable: "Headers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "InstallerDetails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    HeaderId = table.Column<int>(type: "integer", nullable: true),
                    ItemCode = table.Column<string>(type: "character varying(15)", nullable: true),
                    Description = table.Column<string>(type: "text", nullable: true),
                    Quantity = table.Column<int>(type: "integer", nullable: true),
                    Amount = table.Column<double>(type: "double precision", nullable: true),
                    ChangeLogs = table.Column<string>(type: "text", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    ModificationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InstallerDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InstallerDetails_InstallerHeader_HeaderId",
                        column: x => x.HeaderId,
                        principalTable: "InstallerHeader",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_InstallerDetails_Items_ItemCode",
                        column: x => x.ItemCode,
                        principalTable: "Items",
                        principalColumn: "ItemCode");
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "789b64ca-51a2-4c8f-aa6f-858085ef1d9c", "4c37329c-e094-4fa2-b976-042cbdf18b28" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 5, 11, 9, 59, 47, 794, DateTimeKind.Utc).AddTicks(6056));

            migrationBuilder.CreateIndex(
                name: "IX_InstallerDetails_HeaderId",
                table: "InstallerDetails",
                column: "HeaderId");

            migrationBuilder.CreateIndex(
                name: "IX_InstallerDetails_ItemCode",
                table: "InstallerDetails",
                column: "ItemCode");

            migrationBuilder.CreateIndex(
                name: "IX_InstallerHeader_BranchCode",
                table: "InstallerHeader",
                column: "BranchCode");

            migrationBuilder.CreateIndex(
                name: "IX_InstallerHeader_InvoiceId",
                table: "InstallerHeader",
                column: "InvoiceId");

            migrationBuilder.CreateIndex(
                name: "IX_InstallerHeader_TransactionNumber",
                table: "InstallerHeader",
                column: "TransactionNumber",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InstallerDetails");

            migrationBuilder.DropTable(
                name: "InstallerHeader");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "9a0f3433-0a72-4a98-b40f-717c7f5b82c9", "f661eb4b-298b-4d1e-96d4-be249ee20b22" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 5, 11, 9, 35, 17, 72, DateTimeKind.Utc).AddTicks(5461));
        }
    }
}
