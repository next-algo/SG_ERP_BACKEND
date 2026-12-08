using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class ComplaintTypeId_Added_again_For_Data_Security : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"ALTER TABLE ""CustomerComplaints"" ADD COLUMN IF NOT EXISTS ""ComplaintTypeId"" integer;");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "c35cb254-dc65-43e2-961d-486e18296ee9", "34a2e6a7-5afd-4efa-8ff4-434bf64801ea" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 8, 27, 8, 16, 31, 115, DateTimeKind.Utc).AddTicks(1824));

            migrationBuilder.Sql(@"CREATE INDEX IF NOT EXISTS ""IX_CustomerComplaints_ComplaintTypeId"" ON ""CustomerComplaints"" (""ComplaintTypeId"");");

            migrationBuilder.Sql(@"
                DO $$ BEGIN
                    ALTER TABLE ""CustomerComplaints""
                    ADD CONSTRAINT ""FK_CustomerComplaints_BasicMaintenances_ComplaintTypeId""
                    FOREIGN KEY (""ComplaintTypeId"") REFERENCES ""BasicMaintenances"" (""Id"");
                EXCEPTION WHEN duplicate_object THEN NULL; END $$;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
  

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "676a5c4e-ed3a-4820-a64b-ba80863ac3f7", "873033ec-73fd-4ac8-9b62-bbfd68819d04" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 8, 25, 11, 8, 6, 437, DateTimeKind.Utc).AddTicks(3126));
        }
    }
}
