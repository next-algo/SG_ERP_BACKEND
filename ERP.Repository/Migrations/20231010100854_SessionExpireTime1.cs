using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class SessionExpireTime1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp", "SessionExpireTime" },
                values: new object[] { "d97868f2-872f-4aa5-ad51-36e5f7313629", "0be77549-1c47-4b40-93f0-db81c5f89beb", 15 });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 10, 10, 10, 8, 54, 62, DateTimeKind.Utc).AddTicks(2736));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp", "SessionExpireTime" },
                values: new object[] { "9e79579e-fd4d-4ce5-80e3-46161601839d", "c130802e-f398-4a03-bb78-1f70aa3aa75c", 0 });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 10, 10, 10, 1, 46, 262, DateTimeKind.Utc).AddTicks(3899));
        }
    }
}
