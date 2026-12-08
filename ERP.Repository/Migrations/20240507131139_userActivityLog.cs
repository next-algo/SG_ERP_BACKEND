using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class userActivityLog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "UserActivityLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CreationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    BranchCode = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    TransactionNumber = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: true),
                    Type = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    TransactionYear = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: true),
                    Username = table.Column<string>(type: "text", nullable: true),
                    Description = table.Column<string>(type: "text", nullable: true),
                    Priority = table.Column<int>(type: "integer", nullable: true),
                    ChangeLogs = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserActivityLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserActivityLogs_Branches_BranchCode",
                        column: x => x.BranchCode,
                        principalTable: "Branches",
                        principalColumn: "Code");
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "1cc9048a-9f83-4e03-9ab0-fedc08a4aed4", "fd97b8b0-f2a3-482a-afcc-66aa6ef34a71" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 5, 7, 13, 11, 38, 414, DateTimeKind.Utc).AddTicks(3182));

            migrationBuilder.CreateIndex(
                name: "IX_UserActivityLogs_BranchCode",
                table: "UserActivityLogs",
                column: "BranchCode");

            migrationBuilder.CreateIndex(
                name: "IX_UserActivityLogs_Priority",
                table: "UserActivityLogs",
                column: "Priority");

            migrationBuilder.CreateIndex(
                name: "IX_UserActivityLogs_TransactionNumber",
                table: "UserActivityLogs",
                column: "TransactionNumber");

            migrationBuilder.CreateIndex(
                name: "IX_UserActivityLogs_Type",
                table: "UserActivityLogs",
                column: "Type");

            migrationBuilder.CreateIndex(
                name: "IX_UserActivityLogs_Username",
                table: "UserActivityLogs",
                column: "Username");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UserActivityLogs");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "098c967e-3f8b-4792-9990-a583eaab34d7", "65f77f70-6279-4d05-92ab-1a68f0b0c16c" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 5, 7, 12, 43, 43, 748, DateTimeKind.Utc).AddTicks(9084));
        }
    }
}
