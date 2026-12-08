using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <summary>
    /// Meta message ids (wamid) from phone apps are ~78 chars and voice-note mime types look like
    /// "audio/ogg; codecs=opus" (22 chars) - both overflowed the original 64 / 20 limits, so those
    /// inbound messages failed to save and never reached the inbox.
    /// </summary>
    [DbContext(typeof(DbContext))]
    [Migration("20260927180000_WhatsappMessages_Widen_Id_Columns")]
    public partial class WhatsappMessages_Widen_Id_Columns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(name: "WamId", table: "WhatsappMessages", type: "character varying(128)", maxLength: 128, nullable: true,
                oldClrType: typeof(string), oldType: "character varying(64)", oldMaxLength: 64, oldNullable: true);
            migrationBuilder.AlterColumn<string>(name: "ReplyToWamId", table: "WhatsappMessages", type: "character varying(128)", maxLength: 128, nullable: true,
                oldClrType: typeof(string), oldType: "character varying(64)", oldMaxLength: 64, oldNullable: true);
            migrationBuilder.AlterColumn<string>(name: "ReactionTargetWamId", table: "WhatsappMessages", type: "character varying(128)", maxLength: 128, nullable: true,
                oldClrType: typeof(string), oldType: "character varying(64)", oldMaxLength: 64, oldNullable: true);
            migrationBuilder.AlterColumn<string>(name: "MediaMimeType", table: "WhatsappMessages", type: "character varying(150)", maxLength: 150, nullable: true,
                oldClrType: typeof(string), oldType: "character varying(20)", oldMaxLength: 20, oldNullable: true);
            migrationBuilder.AlterColumn<string>(name: "ReactionEmoji", table: "WhatsappMessages", type: "character varying(32)", maxLength: 32, nullable: true,
                oldClrType: typeof(string), oldType: "character varying(10)", oldMaxLength: 10, oldNullable: true);
            migrationBuilder.AlterColumn<string>(name: "CustomerName", table: "WhatsappMessages", type: "character varying(150)", maxLength: 150, nullable: true,
                oldClrType: typeof(string), oldType: "character varying(80)", oldMaxLength: 80, oldNullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(name: "WamId", table: "WhatsappMessages", type: "character varying(64)", maxLength: 64, nullable: true,
                oldClrType: typeof(string), oldType: "character varying(128)", oldMaxLength: 128, oldNullable: true);
            migrationBuilder.AlterColumn<string>(name: "ReplyToWamId", table: "WhatsappMessages", type: "character varying(64)", maxLength: 64, nullable: true,
                oldClrType: typeof(string), oldType: "character varying(128)", oldMaxLength: 128, oldNullable: true);
            migrationBuilder.AlterColumn<string>(name: "ReactionTargetWamId", table: "WhatsappMessages", type: "character varying(64)", maxLength: 64, nullable: true,
                oldClrType: typeof(string), oldType: "character varying(128)", oldMaxLength: 128, oldNullable: true);
            migrationBuilder.AlterColumn<string>(name: "MediaMimeType", table: "WhatsappMessages", type: "character varying(20)", maxLength: 20, nullable: true,
                oldClrType: typeof(string), oldType: "character varying(150)", oldMaxLength: 150, oldNullable: true);
            migrationBuilder.AlterColumn<string>(name: "ReactionEmoji", table: "WhatsappMessages", type: "character varying(10)", maxLength: 10, nullable: true,
                oldClrType: typeof(string), oldType: "character varying(32)", oldMaxLength: 32, oldNullable: true);
            migrationBuilder.AlterColumn<string>(name: "CustomerName", table: "WhatsappMessages", type: "character varying(80)", maxLength: 80, nullable: true,
                oldClrType: typeof(string), oldType: "character varying(150)", oldMaxLength: 150, oldNullable: true);
        }
    }
}
