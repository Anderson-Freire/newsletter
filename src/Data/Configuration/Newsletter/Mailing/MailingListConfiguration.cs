using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using src.Data.Configuration.Base;
using src.Modules.Entities.Newsletter.Mailing;

namespace src.Data.Configuration.Newsletter.Mailing
{
    public class MailingListConfiguration : BaseEntityConfiguration<MailingList>
    {
        public override void Configure(EntityTypeBuilder<MailingList> builder)
        {
            base.Configure(builder);

            builder.ToTable("mailing_lists");

            builder.Property(e => e.Name)
                .HasColumnName("Name")
                .HasComment("Nome do recipiente de email")
                .HasColumnType("varchar(255)")
                .IsRequired();

            builder.Property(e => e.Description)
                .HasColumnName("Description")
                .HasComment("Email do recipiente")
                .HasColumnType("varchar(500)");

            builder.Property(e => e.IsActive)
                .HasColumnName("IsActive")
                .HasColumnType("integer")
                .HasDefaultValue(0)
                .IsRequired();

            builder.HasIndex(e => e.IsActive)
                .HasDatabaseName("idx_mailing_lists_is_active");

            builder.Navigation(e => e.Recipients)
                .AutoInclude();
        }
    }
}