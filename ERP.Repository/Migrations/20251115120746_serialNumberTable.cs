using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class serialNumberTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ItemSerialNumberHistories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TransactionId = table.Column<int>(type: "integer", nullable: true),
                    TransactionNumber = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: true),
                    TransactionDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    BranchCode = table.Column<string>(type: "character varying(3)", nullable: true),
                    TransactionYear = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: true),
                    Type = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    ItemCode = table.Column<string>(type: "character varying(15)", nullable: true),
                    SerialNumber = table.Column<string>(type: "text", nullable: true),
                    StoreCode = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    ChangeLogs = table.Column<string>(type: "text", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    ModificationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemSerialNumberHistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemSerialNumberHistories_Branches_BranchCode",
                        column: x => x.BranchCode,
                        principalTable: "Branches",
                        principalColumn: "Code");
                    table.ForeignKey(
                        name: "FK_ItemSerialNumberHistories_Items_ItemCode",
                        column: x => x.ItemCode,
                        principalTable: "Items",
                        principalColumn: "ItemCode");
                    table.ForeignKey(
                        name: "FK_ItemSerialNumberHistories_Stores_StoreCode",
                        column: x => x.StoreCode,
                        principalTable: "Stores",
                        principalColumn: "Code");
                    table.ForeignKey(
                        name: "FK_ItemSerialNumberHistories_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalTable: "Transactions",
                        principalColumn: "Id");
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "fdfb8979-c675-4f7b-8584-f2041a223266", "3af1c8ba-5823-4fc0-8921-f8961d754921" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2025, 11, 15, 12, 7, 44, 541, DateTimeKind.Utc).AddTicks(1747));

            migrationBuilder.CreateIndex(
                name: "IX_ItemSerialNumberHistories_BranchCode",
                table: "ItemSerialNumberHistories",
                column: "BranchCode");

            migrationBuilder.CreateIndex(
                name: "IX_ItemSerialNumberHistories_ItemCode",
                table: "ItemSerialNumberHistories",
                column: "ItemCode");

            migrationBuilder.CreateIndex(
                name: "IX_ItemSerialNumberHistories_SerialNumber",
                table: "ItemSerialNumberHistories",
                column: "SerialNumber");

            migrationBuilder.CreateIndex(
                name: "IX_ItemSerialNumberHistories_StoreCode",
                table: "ItemSerialNumberHistories",
                column: "StoreCode");

            migrationBuilder.CreateIndex(
                name: "IX_ItemSerialNumberHistories_TransactionDate",
                table: "ItemSerialNumberHistories",
                column: "TransactionDate");

            migrationBuilder.CreateIndex(
                name: "IX_ItemSerialNumberHistories_TransactionId",
                table: "ItemSerialNumberHistories",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemSerialNumberHistories_TransactionYear",
                table: "ItemSerialNumberHistories",
                column: "TransactionYear");

            migrationBuilder.CreateIndex(
                name: "IX_ItemSerialNumberHistories_Type",
                table: "ItemSerialNumberHistories",
                column: "Type");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ItemSerialNumberHistories");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "303afd24-8307-48bf-958a-98a23715c110", "2c856790-67d2-4e92-b06c-e3a701c049b0" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2025, 11, 15, 5, 30, 33, 799, DateTimeKind.Utc).AddTicks(6974));
        }
    }
}
