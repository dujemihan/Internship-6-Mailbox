using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Mailbox.Data.Migrations
{
    /// <inheritdoc />
    public partial class PerUserMessageStateAndFlaggedMetafolder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Users_Folders_FlaggedId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_FlaggedId",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "FlaggedId",
                table: "Users");

            migrationBuilder.AddColumn<bool>(
                name: "IsRead",
                table: "Messages",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "OwnerId",
                table: "Messages",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_Messages_OwnerId",
                table: "Messages",
                column: "OwnerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Messages_Users_OwnerId",
                table: "Messages",
                column: "OwnerId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Messages_Users_OwnerId",
                table: "Messages");

            migrationBuilder.DropIndex(
                name: "IX_Messages_OwnerId",
                table: "Messages");

            migrationBuilder.DropColumn(
                name: "IsRead",
                table: "Messages");

            migrationBuilder.DropColumn(
                name: "OwnerId",
                table: "Messages");

            migrationBuilder.AddColumn<Guid>(
                name: "FlaggedId",
                table: "Users",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_Users_FlaggedId",
                table: "Users",
                column: "FlaggedId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Folders_FlaggedId",
                table: "Users",
                column: "FlaggedId",
                principalTable: "Folders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
