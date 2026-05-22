using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using src.Modules.Entities.Newsletter.Smtp;

namespace src.Data.Repositories.Interfaces.Newsletter.Smtp
{
    public interface ISmtpConfigRepository
    {
        Task<SmtpConfig> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task<SmtpConfig> GetActiveAsync(CancellationToken ct = default);
        Task<IReadOnlyList<SmtpConfig>> GetAllAsync(CancellationToken ct = default);
        Task AddAsync(SmtpConfig config, CancellationToken ct = default);
        Task UpdateAsync(SmtpConfig config, CancellationToken ct = default);
        Task DeleteAsync(SmtpConfig config, CancellationToken ct = default);
        Task DeactivateAllAsync(CancellationToken ct = default);
    }
}