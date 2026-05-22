using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using src.Modules.Entities.Newsletter.Smtp;
using System.Linq;
using src.Data.Repositories.Interfaces.Newsletter.Smtp;

namespace src.Data.Repositories.Newsletter.Smtp
{
    public sealed class SmtpConfigRepository(AppDbContext context) : ISmtpConfigRepository
    {
        public Task<SmtpConfig> GetByIdAsync(Guid id, CancellationToken ct = default)
            => context.SmtpConfigs.SingleOrDefaultAsync(x => x.Id == id, ct);

        public Task<SmtpConfig> GetActiveAsync(CancellationToken ct = default)
            => context.SmtpConfigs.SingleOrDefaultAsync(x => x.IsActive, ct);

        public async Task<IReadOnlyList<SmtpConfig>> GetAllAsync(CancellationToken ct = default)
            => await context.SmtpConfigs.ToListAsync(ct);

        public async Task AddAsync(SmtpConfig config, CancellationToken ct = default)
        {
            await context.SmtpConfigs.AddAsync(config, ct);
            await context.SaveChangesAsync(ct);
        }

        public async Task UpdateAsync(SmtpConfig config, CancellationToken ct = default)
        {
            context.SmtpConfigs.Update(config);
            await context.SaveChangesAsync(ct);
        }

        public async Task DeleteAsync(SmtpConfig config, CancellationToken ct = default)
        {
            context.SmtpConfigs.Remove(config);
            await context.SaveChangesAsync(ct);
        }

        public async Task DeactivateAllAsync(CancellationToken ct = default)
        {
            await context.SmtpConfigs
                .Where(x => x.IsActive)
                .ExecuteUpdateAsync(x => x
                    .SetProperty(e => e.IsActive, false)
                    .SetProperty(e => e.UpdatedAt, DateTime.Now), ct);
        }
    }
}