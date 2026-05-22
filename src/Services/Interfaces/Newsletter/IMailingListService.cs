using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using src.Modules.ViewModels.Newsletter.Mailing.Read;
using src.Modules.ViewModels.Newsletter.Mailing.Write;

namespace src.Services.Interfaces.Newsletter
{
    public interface IMailingListService
    {
        public Task<IReadOnlyList<MailingListViewModel>> GetAllAsync(CancellationToken ct = default);
        public Task<MailingListViewModel> GetByIdAsync(Guid id, CancellationToken ct = default);
        public Task<Guid> CreateAsync(CreateMailingListFormModel form, CancellationToken ct = default);
        public Task<MailingListViewModel> UpdateAsync(Guid id, UpdateMailingListFormModel form, CancellationToken ct = default);
        public Task DeleteAsync(Guid id, CancellationToken ct = default);
    }
}