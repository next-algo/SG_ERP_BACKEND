using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class CustMobDirectory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CustomerMobileDirectories",
                columns: table => new
                {
                    MobileNumber = table.Column<string>(type: "character varying(11)", maxLength: 11, nullable: false),
                    CustomerName = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    Address1 = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    Address2 = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    CNIC = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    NTN = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    BranchCode = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    EmployeeCode = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    Date = table.Column<DateOnly>(type: "date", maxLength: 3, nullable: true),
                    CreationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    ModificationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustomerMobileDirectories", x => x.MobileNumber);
                    table.ForeignKey(
                        name: "FK_CustomerMobileDirectories_Branches_BranchCode",
                        column: x => x.BranchCode,
                        principalTable: "Branches",
                        principalColumn: "Code");
                });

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
                name: "IX_CustomerMobileDirectories_BranchCode",
                table: "CustomerMobileDirectories",
                column: "BranchCode");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CustomerMobileDirectories");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "77fa71c2-fdcc-4e5f-bd33-dc636d1cb095", "fb638ee6-f4b8-4b1f-afee-8922f84916c6" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 12, 9, 14, 11, 13, 910, DateTimeKind.Utc).AddTicks(5481));
        }
    }
}
