using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using src.Data.Repositories.Interfaces.Newsletter.Mailing;
using src.Modules.Entities.Newsletter.Mailing;

namespace src.Data.Repositories.Newsletter.Mailing
{
    public sealed class EmailRecipientRepository(AppDbContext context) : IEmailRecipientRepository
    {
        public Task<EmailRecipient> GetByIdAsync(Guid id, CancellationToken ct = default)
            => context.EmailRecipients.SingleOrDefaultAsync(x => x.Id == id, ct);

        public Task<EmailRecipient> GetByEmailAsync(string email, CancellationToken ct = default)
            => context.EmailRecipients.SingleOrDefaultAsync(x => x.Email == email, ct);

        public async Task<IReadOnlyList<EmailRecipient>> GetAllAsync(CancellationToken ct = default)
            => await context.EmailRecipients.ToListAsync(ct);

        public async Task AddAsync(EmailRecipient recipient, CancellationToken ct = default)
        {
            await context.EmailRecipients.AddAsync(recipient, ct);
            await context.SaveChangesAsync(ct);
        }

        public async Task UpdateAsync(EmailRecipient recipient, CancellationToken ct = default)
        {
            context.EmailRecipients.Update(recipient);
            await context.SaveChangesAsync(ct);
        }

        public async Task DeleteAsync(EmailRecipient recipient, CancellationToken ct = default)
        {
            context.EmailRecipients.Remove(recipient);
            await context.SaveChangesAsync(ct);
        }

        //Adiciona Relação
        public async Task AddToMailingListAsync(Guid recipientId, Guid mailingListId, CancellationToken ct = default)
        {
            var exists = await context.MailingListRecipients
                .AnyAsync(x => x.EmailRecipientId == recipientId && x.MailingListId == mailingListId, ct);

            if (exists) return;

            await context.MailingListRecipients.AddAsync(new MailingListRecipient
            {
                EmailRecipientId = recipientId,
                MailingListId = mailingListId
            });

            await context.SaveChangesAsync(ct);
        }

        //Remove Relação
        public async Task RemoveFromMailingListAsync(Guid recipientId, Guid mailingListId, CancellationToken ct)
        {
            var relation = await context.MailingListRecipients
                .SingleOrDefaultAsync(x => x.EmailRecipientId == recipientId && x.MailingListId == mailingListId, ct);

            if (relation is null) return;

            context.MailingListRecipients.Remove(relation);
            await context.SaveChangesAsync(ct);
        }
    }
}