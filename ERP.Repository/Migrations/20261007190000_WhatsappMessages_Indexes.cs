using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <summary>
    /// The WhatsApp inbox table had no indexes. After the first big campaign (tens of thousands of
    /// rows) every status webhook scanned the whole table to find its WamId and the chat list
    /// query got slow - index the three lookups the inbox uses.
    /// </summary>
    [DbContext(typeof(DbContext))]
    [Migration("20261007190000_WhatsappMessages_Indexes")]
    public partial class WhatsappMessages_Indexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(name: "IX_WhatsappMessages_WamId", table: "WhatsappMessages", column: "WamId");
            migrationBuilder.CreateIndex(name: "IX_WhatsappMessages_MobileNumber_CreationDate", table: "WhatsappMessages",
                columns: new[] { "MobileNumber", "CreationDate" });
            migrationBuilder.CreateIndex(name: "IX_WhatsappMessages_TemplateName", table: "WhatsappMessages", column: "TemplateName");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(name: "IX_WhatsappMessages_WamId", table: "WhatsappMessages");
            migrationBuilder.DropIndex(name: "IX_WhatsappMessages_MobileNumber_CreationDate", table: "WhatsappMessages");
            migrationBuilder.DropIndex(name: "IX_WhatsappMessages_TemplateName", table: "WhatsappMessages");
        }
    }
}
