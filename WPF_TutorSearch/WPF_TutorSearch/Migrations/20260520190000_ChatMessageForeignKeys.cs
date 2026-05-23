using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using WPF_TutorSearch.DataAccess;

#nullable disable

namespace WPF_TutorSearch.Migrations
{
    [DbContext(typeof(TutorSearchDbContext))]
    [Migration("20260520190000_ChatMessageForeignKeys")]
    public partial class ChatMessageForeignKeys : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ChatMessages_StudentEmail_TutorEmail",
                table: "ChatMessages");

            migrationBuilder.AddColumn<int>(
                name: "ClientId",
                table: "ChatMessages",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TutorId",
                table: "ChatMessages",
                type: "int",
                nullable: true);

            migrationBuilder.Sql("""
                UPDATE m SET m.ClientId = c.Id
                FROM ChatMessages m
                INNER JOIN Clients c ON LOWER(c.Email) = LOWER(m.StudentEmail);

                UPDATE m SET m.TutorId = t.Id
                FROM ChatMessages m
                INNER JOIN Tutors t ON LOWER(t.Email) = LOWER(m.TutorEmail);

                DELETE FROM ChatMessages WHERE ClientId IS NULL OR TutorId IS NULL;
                """);

            migrationBuilder.DropColumn(
                name: "StudentEmail",
                table: "ChatMessages");

            migrationBuilder.DropColumn(
                name: "TutorEmail",
                table: "ChatMessages");

            migrationBuilder.AlterColumn<int>(
                name: "ClientId",
                table: "ChatMessages",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "TutorId",
                table: "ChatMessages",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ChatMessages_ClientId_TutorId",
                table: "ChatMessages",
                columns: new[] { "ClientId", "TutorId" });

            migrationBuilder.AddForeignKey(
                name: "FK_ChatMessages_Clients_ClientId",
                table: "ChatMessages",
                column: "ClientId",
                principalTable: "Clients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ChatMessages_Tutors_TutorId",
                table: "ChatMessages",
                column: "TutorId",
                principalTable: "Tutors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ChatMessages_Clients_ClientId",
                table: "ChatMessages");

            migrationBuilder.DropForeignKey(
                name: "FK_ChatMessages_Tutors_TutorId",
                table: "ChatMessages");

            migrationBuilder.DropIndex(
                name: "IX_ChatMessages_ClientId_TutorId",
                table: "ChatMessages");

            migrationBuilder.AddColumn<string>(
                name: "StudentEmail",
                table: "ChatMessages",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "TutorEmail",
                table: "ChatMessages",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: false,
                defaultValue: "");

            migrationBuilder.Sql("""
                UPDATE m SET m.StudentEmail = c.Email
                FROM ChatMessages m
                INNER JOIN Clients c ON c.Id = m.ClientId;

                UPDATE m SET m.TutorEmail = t.Email
                FROM ChatMessages m
                INNER JOIN Tutors t ON t.Id = m.TutorId;
                """);

            migrationBuilder.DropColumn(
                name: "ClientId",
                table: "ChatMessages");

            migrationBuilder.DropColumn(
                name: "TutorId",
                table: "ChatMessages");

            migrationBuilder.CreateIndex(
                name: "IX_ChatMessages_StudentEmail_TutorEmail",
                table: "ChatMessages",
                columns: new[] { "StudentEmail", "TutorEmail" });
        }
    }
}
