using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class PriceChangeHeader : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PriceChangeHeaderId",
                table: "PriceChangeDetails",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "PriceChangeHeader",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TransactionNumber = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: true),
                    BranchCode = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    TransactionYear = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: true),
                    Description = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    CreationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    ModificationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PriceChangeHeader", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PriceChangeHeader_Branches_BranchCode",
                        column: x => x.BranchCode,
                        principalTable: "Branches",
                        principalColumn: "Code");
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "a5442dca-910f-46b2-b671-529887957089", "b589c4c7-e28d-4127-9dac-2c3f47908186" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 8, 15, 12, 44, 21, 486, DateTimeKind.Utc).AddTicks(3937));

            migrationBuilder.CreateIndex(
                name: "IX_PriceChangeDetails_PriceChangeHeaderId",
                table: "PriceChangeDetails",
                column: "PriceChangeHeaderId");

            migrationBuilder.CreateIndex(
                name: "IX_PriceChangeHeader_BranchCode",
                table: "PriceChangeHeader",
                column: "BranchCode");

            migrationBuilder.AddForeignKey(
                name: "FK_PriceChangeDetails_PriceChangeHeader_PriceChangeHeaderId",
                table: "PriceChangeDetails",
                column: "PriceChangeHeaderId",
                principalTable: "PriceChangeHeader",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PriceChangeDetails_PriceChangeHeader_PriceChangeHeaderId",
                table: "PriceChangeDetails");

            migrationBuilder.DropTable(
                name: "PriceChangeHeader");

            migrationBuilder.DropIndex(
                name: "IX_PriceChangeDetails_PriceChangeHeaderId",
                table: "PriceChangeDetails");

            migrationBuilder.DropColumn(
                name: "PriceChangeHeaderId",
                table: "PriceChangeDetails");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "25c09e7a-9997-4616-a3d8-ec2191f1093a", "e658ab57-f8e7-4859-babe-689c2ca15369" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 8, 9, 8, 4, 31, 134, DateTimeKind.Utc).AddTicks(4820));
        }
    }
}
