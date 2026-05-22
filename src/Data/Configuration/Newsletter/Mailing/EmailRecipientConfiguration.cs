using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using src.Data.Configuration.Base;
using src.Modules.Entities.Newsletter.Mailing;

namespace src.Data.Configuration.Newsletter.Mailing
{
    public class EmailRecipientConfiguration : BaseEntityConfiguration<EmailRecipient>
    {
        public override void Configure(EntityTypeBuilder<EmailRecipient> builder)
        {
            base.Configure(builder);

            builder.ToTable("email_recipients");

            builder.Property(e => e.Name)
                .HasColumnName("Name")
                .HasComment("Nome do recipiente de email")
                .HasColumnType("varchar(255)")
                .IsRequired();

            builder.Property(e => e.Email)
                .HasColumnName("Email")
                .HasComment("Email do recipiente")
                .HasColumnType("varchar(255)")
                .IsRequired();

            builder.Property(e => e.IsActive)
                .HasColumnName("IsActive")
                .HasColumnType("integer")
                .HasDefaultValue(0)
                .IsRequired();

            builder.HasIndex(e => e.IsActive)
                .HasDatabaseName("idx_email_recipients_is_active");

            builder.Navigation(e => e.MailingLists)
                .AutoInclude();
        }
    }
}