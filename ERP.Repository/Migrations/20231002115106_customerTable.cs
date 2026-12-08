using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class customerTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    Code = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: false),
                    BranchCode = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    FatherName = table.Column<string>(type: "text", nullable: false),
                    Address = table.Column<string>(type: "text", nullable: true),
                    PermanentAddress = table.Column<string>(type: "text", nullable: true),
                    PhoneNumber = table.Column<string>(type: "text", nullable: true),
                    MobileNumber = table.Column<string>(type: "text", nullable: true),
                    EmailAddress = table.Column<string>(type: "text", nullable: true),
                    Profession = table.Column<string>(type: "text", nullable: true),
                    CNIC = table.Column<string>(type: "text", nullable: true),
                    GuarantorName = table.Column<string>(type: "text", nullable: true),
                    GuarantorAddress = table.Column<string>(type: "text", nullable: true),
                    GuarantorPhoneNumber = table.Column<string>(type: "text", nullable: true),
                    GuarantorMobileNumber = table.Column<string>(type: "text", nullable: true),
                    EngineNumber = table.Column<string>(type: "text", nullable: true),
                    ChassisNumber = table.Column<string>(type: "text", nullable: true),
                    RegistrationNumber = table.Column<string>(type: "text", nullable: true),
                    Remarks = table.Column<string>(type: "text", nullable: true),
                    EmployeeCode = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    AreaCode = table.Column<string>(type: "character varying(4)", nullable: false),
                    CollectorCode = table.Column<string>(type: "character varying(4)", nullable: false),
                    GroupCode = table.Column<string>(type: "character varying(4)", nullable: false),
                    VerificationCode = table.Column<string>(type: "character varying(4)", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    ModificationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.Code);
                    table.ForeignKey(
                        name: "FK_Customers_Areas_AreaCode",
                        column: x => x.AreaCode,
                        principalTable: "Areas",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Customers_Branches_BranchCode",
                        column: x => x.BranchCode,
                        principalTable: "Branches",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Customers_Collectors_CollectorCode",
                        column: x => x.CollectorCode,
                        principalTable: "Collectors",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Customers_Groups_GroupCode",
                        column: x => x.GroupCode,
                        principalTable: "Groups",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Customers_Verifications_VerificationCode",
                        column: x => x.VerificationCode,
                        principalTable: "Verifications",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "c47afb0b-99f3-418c-a782-9a2ef61a4efc", "f9dd3a0f-2f8a-4fb4-8eb3-281a8e792213" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 10, 2, 11, 51, 5, 964, DateTimeKind.Utc).AddTicks(2288));

            migrationBuilder.CreateIndex(
                name: "IX_Customers_AreaCode",
                table: "Customers",
                column: "AreaCode");

            migrationBuilder.CreateIndex(
                name: "IX_Customers_BranchCode",
                table: "Customers",
                column: "BranchCode");

            migrationBuilder.CreateIndex(
                name: "IX_Customers_CollectorCode",
                table: "Customers",
                column: "CollectorCode");

            migrationBuilder.CreateIndex(
                name: "IX_Customers_GroupCode",
                table: "Customers",
                column: "GroupCode");

            migrationBuilder.CreateIndex(
                name: "IX_Customers_VerificationCode",
                table: "Customers",
                column: "VerificationCode");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "7249e791-3e5d-495d-9b24-07191ca859b0", "1429fca1-14e0-42ed-9885-09431ce99d55" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 10, 2, 10, 45, 48, 767, DateTimeKind.Utc).AddTicks(2283));
        }
    }
}
