using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class customerComplaintTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CustomerComplaints",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TransactionNumber = table.Column<string>(type: "text", nullable: true),
                    TransactionDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CustomerName = table.Column<string>(type: "text", nullable: true),
                    CustomerAddress = table.Column<string>(type: "text", nullable: true),
                    MobileNumber = table.Column<string>(type: "text", nullable: true),
                    WhatsAppNumber = table.Column<string>(type: "text", nullable: true),
                    InvoiceId = table.Column<int>(type: "integer", nullable: true),
                    BranchCode = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    ItemCode = table.Column<string>(type: "character varying(15)", nullable: true),
                    SerialNumber = table.Column<string>(type: "text", nullable: true),
                    Warranty = table.Column<string>(type: "text", nullable: true),
                    Remarks = table.Column<string>(type: "text", nullable: true),
                    TechnicianRemarks = table.Column<string>(type: "text", nullable: true),
                    ComplaintId = table.Column<string>(type: "text", nullable: true),
                    TechnicianId = table.Column<string>(type: "text", nullable: true),
                    CompanyComplaintNumber = table.Column<string>(type: "text", nullable: true),
                    ForwardOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    AttendedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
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
                    ComplaintStatus = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("PK_CustomerComplaints", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CustomerComplaints_Branches_BranchCode",
                        column: x => x.BranchCode,
                        principalTable: "Branches",
                        principalColumn: "Code");
                    table.ForeignKey(
                        name: "FK_CustomerComplaints_Headers_InvoiceId",
                        column: x => x.InvoiceId,
                        principalTable: "Headers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CustomerComplaints_Items_ItemCode",
                        column: x => x.ItemCode,
                        principalTable: "Items",
                        principalColumn: "ItemCode");
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "f7d1f9c9-81cb-4c85-8708-8d73bd313684", "88074fbe-0f2f-4e34-b3b3-2c7955c4b0d8" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 5, 6, 8, 17, 41, 15, DateTimeKind.Utc).AddTicks(2462));

            migrationBuilder.CreateIndex(
                name: "IX_CustomerComplaints_BranchCode",
                table: "CustomerComplaints",
                column: "BranchCode");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerComplaints_InvoiceId",
                table: "CustomerComplaints",
                column: "InvoiceId");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerComplaints_ItemCode",
                table: "CustomerComplaints",
                column: "ItemCode");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CustomerComplaints");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "778fc9dd-7e11-4990-ad71-dc244ee54eb3", "cfcd4b80-6e12-4e21-af76-a060f9ad0914" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 4, 22, 18, 44, 29, 335, DateTimeKind.Utc).AddTicks(1684));
        }
    }
}
