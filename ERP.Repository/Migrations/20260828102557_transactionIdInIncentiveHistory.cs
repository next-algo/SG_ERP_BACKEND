using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class transactionIdInIncentiveHistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TransactionId",
                table: "IncentiveHistories",
                type: "integer",
                nullable: true);

            //Until now the snapshot was saved with the source transaction Id as its own primary key, so for
            //every existing row the key IS the transaction. Joined on TransactionNumber and ItemCode as well
            //so a row that does not genuinely belong to that transaction is left unlinked rather than mislinked.
            //Runs with the column creation - a JV updated in between would otherwise see every row as keyless
            //and replace it, losing its change log.
            migrationBuilder.Sql(@"
                UPDATE ""IncentiveHistories"" ih
                SET    ""TransactionId"" = ih.""Id""
                FROM   ""Transactions"" t
                WHERE  t.""Id""                = ih.""Id""
                  AND  t.""TransactionNumber"" = ih.""TransactionNumber""
                  AND  t.""ItemCode""          = ih.""ItemCode"";
            ");

            //Those explicit inserts never advanced the identity sequence, so it is still sitting far below the
            //rows already in the table. Every insert from here on takes its Id from the sequence, so it has to
            //be moved past them or it will hand out an Id that is already taken.
            //Moved past the Transactions table as well, plus a margin: this migration lands before the new build,
            //and until that build is out the running code still writes transaction Ids into this table by hand.
            //Those Ids are already higher than anything in here, so stopping at the current maximum would leave
            //the sequence climbing straight into them later.
            migrationBuilder.Sql(@"
                SELECT setval(pg_get_serial_sequence('""IncentiveHistories""', 'Id'),
                              GREATEST(COALESCE((SELECT MAX(""Id"") FROM ""IncentiveHistories""), 1),
                                       COALESCE((SELECT MAX(""Id"") FROM ""Transactions""), 1)) + 1000000);
            ");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "66c6cba2-4c0b-4d87-a61b-1c4ba86f9c2c", "47da4f0a-8666-4312-80fd-cf9396209831" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 8, 28, 10, 25, 52, 398, DateTimeKind.Utc).AddTicks(7736));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TransactionId",
                table: "IncentiveHistories");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "488f37c9-4d29-49f9-9a03-52895de4c8bb", "f7253e5f-b788-4e22-8d08-bb0ba906e7ab" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 8, 20, 10, 29, 24, 735, DateTimeKind.Utc).AddTicks(3582));
        }
    }
}
