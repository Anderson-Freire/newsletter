using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using src.Modules.ViewModels.Newsletter.SmtpConfig.Read;
using src.Modules.ViewModels.Newsletter.SmtpConfig.Write;

namespace src.Services.Interfaces.Newsletter
{
    public interface ISmtpConfigService
    {
        Task<IReadOnlyList<SmtpConfigViewModel>> GetAllAsync(CancellationToken ct = default);
        Task<SmtpConfigViewModel> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task<Guid> CreateAsync(CreateSmtpConfigFormModel form, CancellationToken ct = default);
        Task UpdateAsync(Guid id, UpdateSmtpConfigFormModel form, CancellationToken ct = default);
        Task DeleteAsync(Guid id, CancellationToken ct = default);
    }
}