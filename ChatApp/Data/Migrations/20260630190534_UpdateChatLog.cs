using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ChatApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateChatLog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UserEmail",
                table: "ChatLogs",
                newName: "SenderEmail");

            migrationBuilder.AddColumn<bool>(
                name: "IsPrivate",
                table: "ChatLogs",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "ReceiverEmail",
                table: "ChatLogs",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsPrivate",
                table: "ChatLogs");

            migrationBuilder.DropColumn(
                name: "ReceiverEmail",
                table: "ChatLogs");

            migrationBuilder.RenameColumn(
                name: "SenderEmail",
                table: "ChatLogs",
                newName: "UserEmail");
        }
    }
}
