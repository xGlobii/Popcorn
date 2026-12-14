using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Popcorn.Api.Migrations
{
    /// <inheritdoc />
    public partial class ChangeSessionToCookies : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsRevoked",
                table: "UserSessions");

            migrationBuilder.DropColumn(
                name: "RefreshToken",
                table: "UserSessions");

            migrationBuilder.DropColumn(
                name: "SessionId",
                table: "UserSessions");

            migrationBuilder.RenameColumn(
                name: "ExpireAt",
                table: "UserSessions",
                newName: "ValidDue");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "UserSessions",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "SessionIdHash",
                table: "UserSessions",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_UserSessions_SessionIdHash",
                table: "UserSessions",
                column: "SessionIdHash",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_UserSessions_SessionIdHash",
                table: "UserSessions");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "UserSessions");

            migrationBuilder.DropColumn(
                name: "SessionIdHash",
                table: "UserSessions");

            migrationBuilder.RenameColumn(
                name: "ValidDue",
                table: "UserSessions",
                newName: "ExpireAt");

            migrationBuilder.AddColumn<bool>(
                name: "IsRevoked",
                table: "UserSessions",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "RefreshToken",
                table: "UserSessions",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "SessionId",
                table: "UserSessions",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));
        }
    }
}
