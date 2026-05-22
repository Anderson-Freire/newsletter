using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using src.Modules.ViewModels.Newsletter.Mailing.Read;
using src.Modules.ViewModels.Newsletter.Mailing.Write;

namespace src.Services.Interfaces.Newsletter
{
    public interface IEmailRecipientService
    {
        public Task<IReadOnlyList<EmailRecipientViewModel>> GetAllAsync(CancellationToken ct = default);
        public Task<EmailRecipientViewModel> GetByIdAsync(Guid id, CancellationToken ct = default);
        public Task<Guid> CreateAsync(CreateEmailRecipientFormModel form, CancellationToken ct);
        public Task<EmailRecipientViewModel> UpdateAsync(Guid id, UpdateEmailRecipientFormModel form, CancellationToken ct = default);
        public Task DeleteAsync(Guid id, CancellationToken ct = default);
    }
}