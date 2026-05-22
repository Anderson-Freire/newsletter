using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using src.Data.Configuration.Base;
using src.Modules.Entities.Newsletter.Smtp;

namespace src.Data.Configuration.Newsletter.Smtp
{
    public class SmtpConfigConfiguration : BaseEntityConfiguration<SmtpConfig>
    {
        public override void Configure(EntityTypeBuilder<SmtpConfig> builder)
        {
            base.Configure(builder);

            builder.ToTable("smtp_configs");

            builder.Property(e => e.Host)
                .HasColumnName("Host")
                .HasComment("Host do servidor SMTP")
                .HasColumnType("varchar(255)")
                .IsRequired();
            
            builder.Property(e => e.Port)
                .HasColumnName("Port")
                .HasComment("Porta do servidor SMTP")
                .HasColumnType("integer")
                .IsRequired();

            builder.Property(e => e.Encryption)
                .HasColumnName("Encryption")
                .HasComment("Tipo da encriptacao SMTP")
                .HasColumnType("varchar(255)")
                .IsRequired();

            builder.Property(e => e.Username)
                .HasColumnName("Username")
                .HasComment("Usuário de autenticação SMTP")
                .HasColumnType("varchar(255)")
                .IsRequired();
            
            builder.OwnsOne(e => e.Password, pw =>
            {
                pw.Property(p => p.CipherText)
                    .HasColumnName("Password")
                    .HasComment("Senha cifrada AES-256-GCM")
                    .HasColumnType("varchar(255)")
                    .IsRequired();

                pw.Property(p => p.Iv)
                .HasColumnName("PasswordIv")
                .HasComment("IV gerado aleatoriamente a cada gravação")
                .HasColumnType("varchar(255)")
                .IsRequired();
            });

            builder.Ignore(e => e.PlainPassword);

            builder.Property(e => e.FromName)
                .HasColumnName("FromName")
                .HasComment("Nome do remetente")
                .HasColumnType("varchar(255)")
                .IsRequired();

            builder.Property(e => e.FromAddress)
                .HasColumnName("FromAddress")
                .HasComment("E-mail do remetente")
                .HasColumnType("varchar(255)")
                .IsRequired();

            builder.Property(e => e.IsActive)
                .HasColumnName("IsActive")
                .HasColumnType("integer")
                .HasDefaultValue(0)
                .IsRequired();

            builder.HasIndex(e => e.IsActive)
                .HasDatabaseName("idx_smtp_configs_is_active");
        }
    }
}