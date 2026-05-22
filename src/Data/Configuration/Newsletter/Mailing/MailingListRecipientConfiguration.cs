using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using src.Data.Configuration.Base;
using src.Modules.Entities.Newsletter.Mailing;

namespace src.Data.Configuration.Newsletter.Mailing
{
    public class MailingListRecipientConfiguration : BaseEntityConfiguration<MailingListRecipient>
    {
        public override void Configure(EntityTypeBuilder<MailingListRecipient> builder)
        {
            base.Configure(builder);

            builder.ToTable("mailing_list_recipients");

            builder.HasOne(e => e.MailingList)
                .WithMany(e => e.Recipients)
                .HasForeignKey(e => e.MailingListId)
                .HasConstraintName("fk_mailing_list_recipients_mailing_lists")
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(e => e.EmailRecipient)
                .WithMany(e => e.MailingLists)
                .HasForeignKey(e => e.EmailRecipientId)
                .HasConstraintName("fk_mailing_list_recipients_email_recipients")
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasIndex(e => new { e.MailingListId, e.EmailRecipientId })
                .IsUnique()
                .HasDatabaseName("idx_mailing_list_recipients_unique");

            builder.Navigation(e => e.MailingList)
                .AutoInclude();

            builder.Navigation(e => e.EmailRecipient)
                .AutoInclude();
        }
    }
}