using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class customerTableBooking : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CustomerBookings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TransactionNumber = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: true),
                    TransactionDate = table.Column<DateOnly>(type: "date", nullable: true),
                    Name = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    FatherName = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    MobileNumber = table.Column<string>(type: "character varying(11)", maxLength: 11, nullable: true),
                    CNIC = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    BranchCode = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    Remarks = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    ItemDescription = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    ItemRate = table.Column<double>(type: "double precision", nullable: true),
                    AdvanceAmount = table.Column<double>(type: "double precision", nullable: true),
                    InstallmentAmount = table.Column<double>(type: "double precision", nullable: true),
                    InstallmentNumber = table.Column<double>(type: "double precision", nullable: true),
                    BookingNumber = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    EmployeeCode = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    VerificationCode = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    CustomerStatus = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true),
                    StatusDate = table.Column<DateOnly>(type: "date", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    ModificationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustomerBookings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CustomerBookings_Branches_BranchCode",
                        column: x => x.BranchCode,
                        principalTable: "Branches",
                        principalColumn: "Code");
                    table.ForeignKey(
                        name: "FK_CustomerBookings_Verifications_VerificationCode",
                        column: x => x.VerificationCode,
                        principalTable: "Verifications",
                        principalColumn: "Code");
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "59571d48-909a-4032-bb1f-f395ac895dd8", "d5ebfec6-0656-4044-89d8-8a29a2f2c2b3" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 10, 29, 7, 7, 26, 302, DateTimeKind.Utc).AddTicks(4404));

            migrationBuilder.CreateIndex(
                name: "IX_CustomerBookings_BranchCode",
                table: "CustomerBookings",
                column: "BranchCode");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerBookings_VerificationCode",
                table: "CustomerBookings",
                column: "VerificationCode");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CustomerBookings");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "31996a0d-ecd8-4a60-b3c3-a3da08506d53", "afb90bce-d9cd-4c0f-a409-561e4a182869" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 10, 28, 16, 57, 34, 707, DateTimeKind.Utc).AddTicks(8768));
        }
    }
}
