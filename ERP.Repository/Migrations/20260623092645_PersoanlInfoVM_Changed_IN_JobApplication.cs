using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class PersoanlInfoVM_Changed_IN_JobApplication : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // PostgreSQL cannot implicitly cast text -> jsonb, so an explicit USING clause is required.
            // NULLIF guards any empty-string rows (which are not valid JSON) by turning them into NULL.
            migrationBuilder.Sql(
                @"ALTER TABLE ""JobApplications"" ALTER COLUMN ""PersonalInfo"" TYPE jsonb USING NULLIF(""PersonalInfo"", '')::jsonb;");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "b03f10a9-99af-4be3-a73c-9396a9659390", "8060c0c6-67b5-4338-bed5-83c6779c390e" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 6, 23, 9, 26, 40, 259, DateTimeKind.Utc).AddTicks(5646));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "PersonalInfo",
                table: "JobApplications",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "jsonb",
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "8cae8e3d-e615-4275-910d-5378a29ad06f", "26091ebf-a17b-4a94-afd9-25f0d5128acb" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 6, 23, 4, 52, 18, 234, DateTimeKind.Utc).AddTicks(3175));
        }
    }
}
