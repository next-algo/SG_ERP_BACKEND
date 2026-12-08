using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class InstallmentTableUp1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Installment_Details_Headers_HeaderId",
                table: "Installment_Details");

            migrationBuilder.DropIndex(
                name: "IX_Installment_Details_HeaderId",
                table: "Installment_Details");

            migrationBuilder.DropColumn(
                name: "DiscountAmount",
                table: "Installment_Details");

            migrationBuilder.DropColumn(
                name: "FurtherTax",
                table: "Installment_Details");

            migrationBuilder.DropColumn(
                name: "HeaderId",
                table: "Installment_Details");

            migrationBuilder.DropColumn(
                name: "IncomeTax",
                table: "Installment_Details");

            migrationBuilder.DropColumn(
                name: "OrderDate",
                table: "Installment_Details");

            migrationBuilder.DropColumn(
                name: "OrderNumber",
                table: "Installment_Details");

            migrationBuilder.DropColumn(
                name: "TaxAmount",
                table: "Installment_Details");

            migrationBuilder.AlterColumn<string>(
                name: "Type",
                table: "Installment_Details",
                type: "character varying(3)",
                maxLength: 3,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(3)",
                oldMaxLength: 3,
                oldNullable: true)
                .OldAnnotation("Relational:ColumnOrder", 5);

            migrationBuilder.AlterColumn<string>(
                name: "TransactionYear",
                table: "Installment_Details",
                type: "character varying(9)",
                maxLength: 9,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(9)",
                oldMaxLength: 9,
                oldNullable: true)
                .OldAnnotation("Relational:ColumnOrder", 4);

            migrationBuilder.AlterColumn<string>(
                name: "TransactionNumber",
                table: "Installment_Details",
                type: "character varying(6)",
                maxLength: 6,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(6)",
                oldMaxLength: 6,
                oldNullable: true)
                .OldAnnotation("Relational:ColumnOrder", 2);

            migrationBuilder.AlterColumn<string>(
                name: "ReferenceCode",
                table: "Installment_Details",
                type: "character varying(9)",
                maxLength: 9,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(9)",
                oldMaxLength: 9,
                oldNullable: true)
                .OldAnnotation("Relational:ColumnOrder", 7);

            migrationBuilder.AlterColumn<int>(
                name: "Quantity",
                table: "Installment_Details",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Installment_Details",
                type: "character varying(40)",
                maxLength: 40,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(40)",
                oldMaxLength: 40,
                oldNullable: true)
                .OldAnnotation("Relational:ColumnOrder", 8);

            migrationBuilder.AlterColumn<double>(
                name: "DebitAmount",
                table: "Installment_Details",
                type: "double precision",
                nullable: true,
                oldClrType: typeof(double),
                oldType: "double precision")
                .OldAnnotation("Relational:ColumnOrder", 9);

            migrationBuilder.AlterColumn<double>(
                name: "CreditAmount",
                table: "Installment_Details",
                type: "double precision",
                nullable: true,
                oldClrType: typeof(double),
                oldType: "double precision")
                .OldAnnotation("Relational:ColumnOrder", 10);

            migrationBuilder.AlterColumn<string>(
                name: "CompanyCode",
                table: "Installment_Details",
                type: "character varying(4)",
                maxLength: 4,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(4)",
                oldMaxLength: 4,
                oldNullable: true)
                .OldAnnotation("Relational:ColumnOrder", 3);

            migrationBuilder.AlterColumn<string>(
                name: "AccountCode",
                table: "Installment_Details",
                type: "character varying(9)",
                maxLength: 9,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(9)",
                oldMaxLength: 9,
                oldNullable: true)
                .OldAnnotation("Relational:ColumnOrder", 6);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "ebb07901-b87a-43ae-968d-c248df25a999", "76f8643e-2b1b-43a0-9a0b-af049b284dc2" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 12, 23, 12, 38, 14, 755, DateTimeKind.Utc).AddTicks(4579));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Type",
                table: "Installment_Details",
                type: "character varying(3)",
                maxLength: 3,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(3)",
                oldMaxLength: 3,
                oldNullable: true)
                .Annotation("Relational:ColumnOrder", 5);

            migrationBuilder.AlterColumn<string>(
                name: "TransactionYear",
                table: "Installment_Details",
                type: "character varying(9)",
                maxLength: 9,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(9)",
                oldMaxLength: 9,
                oldNullable: true)
                .Annotation("Relational:ColumnOrder", 4);

            migrationBuilder.AlterColumn<string>(
                name: "TransactionNumber",
                table: "Installment_Details",
                type: "character varying(6)",
                maxLength: 6,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(6)",
                oldMaxLength: 6,
                oldNullable: true)
                .Annotation("Relational:ColumnOrder", 2);

            migrationBuilder.AlterColumn<string>(
                name: "ReferenceCode",
                table: "Installment_Details",
                type: "character varying(9)",
                maxLength: 9,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(9)",
                oldMaxLength: 9,
                oldNullable: true)
                .Annotation("Relational:ColumnOrder", 7);

            migrationBuilder.AlterColumn<int>(
                name: "Quantity",
                table: "Installment_Details",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Installment_Details",
                type: "character varying(40)",
                maxLength: 40,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(40)",
                oldMaxLength: 40,
                oldNullable: true)
                .Annotation("Relational:ColumnOrder", 8);

            migrationBuilder.AlterColumn<double>(
                name: "DebitAmount",
                table: "Installment_Details",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0,
                oldClrType: typeof(double),
                oldType: "double precision",
                oldNullable: true)
                .Annotation("Relational:ColumnOrder", 9);

            migrationBuilder.AlterColumn<double>(
                name: "CreditAmount",
                table: "Installment_Details",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0,
                oldClrType: typeof(double),
                oldType: "double precision",
                oldNullable: true)
                .Annotation("Relational:ColumnOrder", 10);

            migrationBuilder.AlterColumn<string>(
                name: "CompanyCode",
                table: "Installment_Details",
                type: "character varying(4)",
                maxLength: 4,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(4)",
                oldMaxLength: 4,
                oldNullable: true)
                .Annotation("Relational:ColumnOrder", 3);

            migrationBuilder.AlterColumn<string>(
                name: "AccountCode",
                table: "Installment_Details",
                type: "character varying(9)",
                maxLength: 9,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(9)",
                oldMaxLength: 9,
                oldNullable: true)
                .Annotation("Relational:ColumnOrder", 6);

            migrationBuilder.AddColumn<double>(
                name: "DiscountAmount",
                table: "Installment_Details",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "FurtherTax",
                table: "Installment_Details",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<int>(
                name: "HeaderId",
                table: "Installment_Details",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "IncomeTax",
                table: "Installment_Details",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<DateTime>(
                name: "OrderDate",
                table: "Installment_Details",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OrderNumber",
                table: "Installment_Details",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "TaxAmount",
                table: "Installment_Details",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "b0f106cd-5e51-4353-a902-7fcb994ea04c", "0c0c572d-8200-462d-89d9-1964dbaf8c84" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 12, 23, 11, 43, 8, 672, DateTimeKind.Utc).AddTicks(5010));

            migrationBuilder.CreateIndex(
                name: "IX_Installment_Details_HeaderId",
                table: "Installment_Details",
                column: "HeaderId");

            migrationBuilder.AddForeignKey(
                name: "FK_Installment_Details_Headers_HeaderId",
                table: "Installment_Details",
                column: "HeaderId",
                principalTable: "Headers",
                principalColumn: "Id");
        }
    }
}
