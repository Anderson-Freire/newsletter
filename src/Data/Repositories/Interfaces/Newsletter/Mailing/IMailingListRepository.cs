using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using src.Modules.Entities.Newsletter.Mailing;

namespace src.Data.Repositories.Interfaces.Newsletter.Mailing
{
    public interface IMailingListRepository
    {
        public Task<MailingList> GetByIdAsync(Guid id, CancellationToken ct = default);
        public Task<IReadOnlyList<MailingList>> GetAllAsync(CancellationToken ct = default);
        public Task AddAsync(MailingList mailingList, CancellationToken ct = default);
        public Task UpdateAsync(MailingList mailingList, CancellationToken ct = default);
        public Task DeleteAsync(MailingList mailingList, CancellationToken ct = default);
        public Task AddRecipientByEmailAsync(Guid mailingListId, string email, string name = null, CancellationToken ct = default);

        public Task RemoveRecipientAsync(Guid mailingListId, Guid recipientId, CancellationToken ct = default);
    }
}