using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class userOptions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AllowedSaleType",
                table: "AspNetUsers",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FranchiseList",
                table: "AspNetUsers",
                type: "text",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "FranchiseItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ItemCode = table.Column<string>(type: "text", nullable: false),
                    ItemDescription = table.Column<string>(type: "text", nullable: false),
                    Rate = table.Column<double>(type: "double precision", nullable: true),
                    FranchiseCode = table.Column<string>(type: "character varying(2)", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    ModificationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FranchiseItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FranchiseItems_Franchises_FranchiseCode",
                        column: x => x.FranchiseCode,
                        principalTable: "Franchises",
                        principalColumn: "Code");
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "AllowedSaleType", "ConcurrencyStamp", "FranchiseList", "SecurityStamp" },
                values: new object[] { null, "c337594b-36dd-47fe-8e92-c2c32dbf9050", null, "66ae5eca-ec02-4dc4-8ae9-411d079b8bed" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 9, 7, 11, 15, 24, 929, DateTimeKind.Utc).AddTicks(9209));

            migrationBuilder.CreateIndex(
                name: "IX_FranchiseItems_FranchiseCode",
                table: "FranchiseItems",
                column: "FranchiseCode");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FranchiseItems");

            migrationBuilder.DropColumn(
                name: "AllowedSaleType",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "FranchiseList",
                table: "AspNetUsers");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "fcba71cf-8b07-46d2-a1d1-a724eee22743", "195e5551-9145-4416-831c-c61240575bec" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 9, 7, 10, 14, 28, 679, DateTimeKind.Utc).AddTicks(7825));
        }
    }
}
