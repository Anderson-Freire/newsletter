using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using src.Modules.Entities.Newsletter.Mailing;

namespace src.Data.Repositories.Interfaces.Newsletter.Mailing
{
    public interface IEmailRecipientRepository
    {
        public Task<EmailRecipient> GetByIdAsync(Guid id, CancellationToken ct = default);
        public Task<EmailRecipient> GetByEmailAsync(string email, CancellationToken ct = default);
        public Task<IReadOnlyList<EmailRecipient>> GetAllAsync(CancellationToken ct = default);
        public Task AddAsync(EmailRecipient recipient, CancellationToken ct = default);
        public Task UpdateAsync(EmailRecipient recipient, CancellationToken ct = default);
        public Task DeleteAsync(EmailRecipient recipient, CancellationToken ct = default);
        public Task AddToMailingListAsync(Guid recipientId, Guid mailingListId, CancellationToken ct = default);
        public Task RemoveFromMailingListAsync(Guid recipientId, Guid mailingListId, CancellationToken ct);
    }
}