using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AskaJob.Migrations
{
    /// <inheritdoc />
    public partial class SmtpConfig : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "smtp_configs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Host = table.Column<string>(type: "varchar(255)", nullable: false, comment: "Host do servidor SMTP"),
                    Port = table.Column<int>(type: "integer", nullable: false, comment: "Porta do servidor SMTP"),
                    Encryption = table.Column<string>(type: "varchar(255)", nullable: false, comment: "Tipo da encriptacao SMTP"),
                    Username = table.Column<string>(type: "varchar(255)", nullable: false, comment: "Usuário de autenticação SMTP"),
                    Password = table.Column<string>(type: "varchar(255)", nullable: true, comment: "Senha cifrada AES-256-GCM"),
                    PasswordIv = table.Column<string>(type: "varchar(255)", nullable: true, comment: "IV gerado aleatoriamente a cada gravação"),
                    FromName = table.Column<string>(type: "varchar(255)", nullable: false, comment: "Nome do remetente"),
                    FromAddress = table.Column<string>(type: "varchar(255)", nullable: false, comment: "E-mail do remetente"),
                    IsActive = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    CreatedAt = table.Column<DateTime>(type: "timestamp", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_smtp_configs", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "idx_smtp_configs_is_active",
                table: "smtp_configs",
                column: "IsActive");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "smtp_configs");
        }
    }
}
