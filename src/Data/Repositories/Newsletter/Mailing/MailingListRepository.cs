using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using src.Data.Repositories.Interfaces.Newsletter.Mailing;
using src.Modules.Entities.Newsletter.Mailing;

namespace src.Data.Repositories.Newsletter.Mailing
{
    public sealed class MailingListRepository(AppDbContext context) : IMailingListRepository
    {
        public async Task<MailingList> GetByIdAsync(Guid id, CancellationToken ct = default)
            => await context.MailingLists.SingleOrDefaultAsync(x => x.Id == id, ct);

        public async Task<IReadOnlyList<MailingList>> GetAllAsync(CancellationToken ct = default)
            => await context.MailingLists.ToListAsync(ct);

        public async Task AddAsync(MailingList mailingList, CancellationToken ct = default)
        {
            await context.MailingLists.AddAsync(mailingList, ct);
            await context.SaveChangesAsync(ct);
        }

        public async Task UpdateAsync(MailingList mailingList, CancellationToken ct = default)
        {
            context.MailingLists.Update(mailingList);
            await context.SaveChangesAsync(ct);
        }

        public async Task DeleteAsync(MailingList mailingList, CancellationToken ct = default)
        {
            context.MailingLists.Remove(mailingList);
            await context.SaveChangesAsync(ct);
        }

        //Adiciona Relação
        public async Task AddRecipientByEmailAsync(Guid mailingListId, string email, string name = null, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
                throw new ArgumentException($"E-mail inválido: '{email}'.");

            var recipient = await context.EmailRecipients
                .SingleOrDefaultAsync(x => x.Email == email, ct);

            if (recipient is null)
            {
                var recipientName = !string.IsNullOrWhiteSpace(name) ? name : email.Split('@')[0];

                recipient = new EmailRecipient
                {
                    Name = recipientName,
                    Email = email,
                    IsActive = true
                };

                await context.EmailRecipients.AddAsync(recipient, ct);
            }

            var exists = await context.MailingListRecipients
                .AnyAsync(x => x.MailingListId == mailingListId && x.EmailRecipientId == recipient.Id, ct);

            if (exists) return;

            await context.MailingListRecipients.AddAsync(new MailingListRecipient
            {
                MailingListId = mailingListId,
                EmailRecipientId = recipient.Id
            }, ct);

            await context.SaveChangesAsync(ct);
        }

        //Remove relação
        public async Task RemoveRecipientAsync(Guid mailingListId, Guid recipientId, CancellationToken ct = default)
        {
            var relation = await context.MailingListRecipients
                .SingleOrDefaultAsync(x => x.MailingListId == mailingListId && x.EmailRecipientId == recipientId, ct);

            if (relation is null) return;

            context.MailingListRecipients.Remove(relation);
            await context.SaveChangesAsync(ct);
        }
    }
}