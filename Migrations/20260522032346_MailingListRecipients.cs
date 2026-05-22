using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AskaJob.Migrations
{
    /// <inheritdoc />
    public partial class MailingListRecipients : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "email_recipients",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "varchar(255)", nullable: false, comment: "Nome do recipiente de email"),
                    Email = table.Column<string>(type: "varchar(255)", nullable: false, comment: "Email do recipiente"),
                    IsActive = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    CreatedAt = table.Column<DateTime>(type: "timestamp", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_email_recipients", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "mailing_lists",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "varchar(255)", nullable: false, comment: "Nome do recipiente de email"),
                    Description = table.Column<string>(type: "varchar(500)", nullable: true, comment: "Email do recipiente"),
                    IsActive = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    CreatedAt = table.Column<DateTime>(type: "timestamp", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_mailing_lists", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "mailing_list_recipients",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    MailingListId = table.Column<Guid>(type: "uuid", nullable: false),
                    EmailRecipientId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_mailing_list_recipients", x => x.Id);
                    table.ForeignKey(
                        name: "fk_mailing_list_recipients_email_recipients",
                        column: x => x.EmailRecipientId,
                        principalTable: "email_recipients",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "fk_mailing_list_recipients_mailing_lists",
                        column: x => x.MailingListId,
                        principalTable: "mailing_lists",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "idx_email_recipients_is_active",
                table: "email_recipients",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "idx_mailing_list_recipients_unique",
                table: "mailing_list_recipients",
                columns: new[] { "MailingListId", "EmailRecipientId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_mailing_list_recipients_EmailRecipientId",
                table: "mailing_list_recipients",
                column: "EmailRecipientId");

            migrationBuilder.CreateIndex(
                name: "idx_mailing_lists_is_active",
                table: "mailing_lists",
                column: "IsActive");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "mailing_list_recipients");

            migrationBuilder.DropTable(
                name: "email_recipients");

            migrationBuilder.DropTable(
                name: "mailing_lists");
        }
    }
}
