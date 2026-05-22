using Microsoft.EntityFrameworkCore;
using src.Modules.Entities.Newsletter.Mailing;
using src.Modules.Entities.Newsletter.Smtp;

namespace src.Data
{
    public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<SmtpConfig> SmtpConfigs => Set<SmtpConfig>();
        public DbSet<MailingList> MailingLists => Set<MailingList>();
        public DbSet<EmailRecipient> EmailRecipients => Set<EmailRecipient>();
        public DbSet<MailingListRecipient> MailingListRecipients => Set<MailingListRecipient>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
            => modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}