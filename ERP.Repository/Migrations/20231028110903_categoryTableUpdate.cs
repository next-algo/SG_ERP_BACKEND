using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class categoryTableUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PCTCode",
                table: "Categories",
                type: "character varying(8)",
                maxLength: 8,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TypeCode",
                table: "Categories",
                type: "character varying(4)",
                maxLength: 4,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "1ce9e89e-7c3c-4ef0-b201-0e51c48549bd", "4f630c4b-fc69-4fe3-9a1b-c03aaa7f30e3" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 10, 28, 11, 9, 2, 734, DateTimeKind.Utc).AddTicks(7268));

            migrationBuilder.CreateIndex(
                name: "IX_Categories_TypeCode",
                table: "Categories",
                column: "TypeCode");

            migrationBuilder.AddForeignKey(
                name: "FK_Categories_Types_TypeCode",
                table: "Categories",
                column: "TypeCode",
                principalTable: "Types",
                principalColumn: "Code");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Categories_Types_TypeCode",
                table: "Categories");

            migrationBuilder.DropIndex(
                name: "IX_Categories_TypeCode",
                table: "Categories");

            migrationBuilder.DropColumn(
                name: "PCTCode",
                table: "Categories");

            migrationBuilder.DropColumn(
                name: "TypeCode",
                table: "Categories");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "cc506540-f522-47c2-9a00-4175c6aaf0f9", "eb68caba-1d24-4d45-97e8-c432a0dcfe45" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 10, 28, 9, 36, 34, 547, DateTimeKind.Utc).AddTicks(4779));
        }
    }
}
