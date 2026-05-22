using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using src.Modules.ValueObjects;
using src.Modules.ViewModels.Newsletter.SmtpConfig.Read;
using src.Modules.ViewModels.Newsletter.SmtpConfig.Write;
using System.Linq;
using src.Modules.Mapper.Smtp;
using src.Services.Interfaces.Newsletter;
using src.Data.Repositories.Interfaces.Newsletter.Smtp;

namespace src.Services.Newsletter
{
    public sealed class SmtpConfigService(
        ISmtpConfigRepository repository,
        IEncryptionService encryption
    ) : ISmtpConfigService
    {
        public async Task<IReadOnlyList<SmtpConfigViewModel>> GetAllAsync(CancellationToken ct = default)
        {
            return
            [
                .. (await repository.GetAllAsync(ct))
                    .Select(x => x.MapToViewModel())
            ];
        }

        public async Task<SmtpConfigViewModel> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            var config = await repository.GetByIdAsync(id, ct)
                ?? throw new KeyNotFoundException($"Config SMTP {id} não encontrada.");

            return config.MapToViewModel();
        }

        public async Task<Guid> CreateAsync(CreateSmtpConfigFormModel form, CancellationToken ct = default)
        {
            var (cipherText, iv) = encryption.Encrypt(form.Password);
            var encryptedPassword = EncryptedPassword.FromEncrypted(cipherText, iv);

            var entity = form.MapToEntity(encryptedPassword);

            if (form.IsActive)
                await repository.DeactivateAllAsync(ct);

            await repository.AddAsync(entity, ct);

            return entity.Id;
        }

        public async Task UpdateAsync(Guid id, UpdateSmtpConfigFormModel form, CancellationToken ct = default)
        {
            var entity = await repository.GetByIdAsync(id, ct)
                ?? throw new KeyNotFoundException($"Config SMTP {id} não encontrada.");

            EncryptedPassword encryptedPassword = null;

            if (!string.IsNullOrWhiteSpace(form.Password))
            {
                var (cipherText, iv) = encryption.Encrypt(form.Password);
                encryptedPassword = EncryptedPassword.FromEncrypted(cipherText, iv);
            }

            if (form.IsActive)
                await repository.DeactivateAllAsync(ct);

            entity.MapToEntity(form, encryptedPassword);

            await repository.UpdateAsync(entity, ct);
        }

        public async Task DeleteAsync(Guid id, CancellationToken ct = default)
        {
            var entity = await repository.GetByIdAsync(id, ct)
                ?? throw new KeyNotFoundException($"Config SMTP {id} não encontrada.");

            await repository.DeleteAsync(entity, ct);
        }
    }
}