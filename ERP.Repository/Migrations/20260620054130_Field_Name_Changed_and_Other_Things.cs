using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class Field_Name_Changed_and_Other_Things : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ApplyDate",
                table: "JobApplications",
                newName: "TransactionDate");

            migrationBuilder.RenameColumn(
                name: "FormNo",
                table: "JobApplications",
                newName: "TransactionNumber");

            migrationBuilder.AddColumn<string>(
                name: "ApplicationStatus",
                table: "JobApplications",
                type: "text",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "61d87edb-ec96-4f20-8ce7-c2d81dd83aed", "4860d635-768f-402b-8be3-e122986ed6f8" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 6, 20, 5, 41, 24, 377, DateTimeKind.Utc).AddTicks(3514));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ApplicationStatus",
                table: "JobApplications");

            migrationBuilder.RenameColumn(
                name: "TransactionDate",
                table: "JobApplications",
                newName: "ApplyDate");

            migrationBuilder.RenameColumn(
                name: "TransactionNumber",
                table: "JobApplications",
                newName: "FormNo");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "511df6b4-f21e-4885-b247-4c362cf5d90c", "4572c535-9d32-4c1a-a527-e613b98f19fe" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 6, 19, 12, 24, 30, 120, DateTimeKind.Utc).AddTicks(8293));
        }
    }
}
