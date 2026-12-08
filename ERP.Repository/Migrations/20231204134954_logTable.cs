using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class logTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OldLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TransactionDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    TransactionNumber = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: true),
                    Type = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    AccountCode = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: true),
                    Description = table.Column<string>(type: "text", nullable: true),
                    TransactionAmount = table.Column<double>(type: "double precision", nullable: false),
                    ItemCode = table.Column<string>(type: "character varying(15)", nullable: true),
                    EmployeeCode = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    UserCode = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    OldAmount = table.Column<double>(type: "double precision", nullable: false),
                    BranchCode = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OldLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OldLogs_Branches_BranchCode",
                        column: x => x.BranchCode,
                        principalTable: "Branches",
                        principalColumn: "Code");
                    table.ForeignKey(
                        name: "FK_OldLogs_Items_ItemCode",
                        column: x => x.ItemCode,
                        principalTable: "Items",
                        principalColumn: "ItemCode");
                });

            migrationBuilder.CreateTable(
                name: "OldUsers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Code = table.Column<string>(type: "text", nullable: true),
                    UserName = table.Column<string>(type: "text", nullable: true),
                    BranchCode = table.Column<string>(type: "character varying(3)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OldUsers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OldUsers_Branches_BranchCode",
                        column: x => x.BranchCode,
                        principalTable: "Branches",
                        principalColumn: "Code");
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "ea3573e4-d4a8-4c2a-bff9-136035883d04", "871daa88-8067-44ae-bddd-cbc9ba2eae96" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 12, 4, 13, 49, 54, 225, DateTimeKind.Utc).AddTicks(7357));

            migrationBuilder.CreateIndex(
                name: "IX_OldLogs_BranchCode",
                table: "OldLogs",
                column: "BranchCode");

            migrationBuilder.CreateIndex(
                name: "IX_OldLogs_ItemCode",
                table: "OldLogs",
                column: "ItemCode");

            migrationBuilder.CreateIndex(
                name: "IX_OldLogs_TransactionDate",
                table: "OldLogs",
                column: "TransactionDate");

            migrationBuilder.CreateIndex(
                name: "IX_OldLogs_Type",
                table: "OldLogs",
                column: "Type");

            migrationBuilder.CreateIndex(
                name: "IX_OldLogs_UserCode",
                table: "OldLogs",
                column: "UserCode");

            migrationBuilder.CreateIndex(
                name: "IX_OldUsers_BranchCode",
                table: "OldUsers",
                column: "BranchCode");

            migrationBuilder.CreateIndex(
                name: "IX_OldUsers_Code",
                table: "OldUsers",
                column: "Code");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OldLogs");

            migrationBuilder.DropTable(
                name: "OldUsers");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "0845a717-8271-497e-904d-417a9c422e04", "39bda854-3639-493e-8f5d-2ff179b84bd7" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 11, 22, 10, 9, 50, 231, DateTimeKind.Utc).AddTicks(4953));
        }
    }
}
