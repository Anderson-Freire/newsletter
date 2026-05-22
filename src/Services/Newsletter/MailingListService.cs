using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using src.Data.Repositories.Interfaces.Newsletter.Mailing;
using src.Modules.Common.Validators;
using src.Modules.Mapper.Mailing;
using src.Modules.ViewModels.Newsletter.Mailing.Read;
using src.Modules.ViewModels.Newsletter.Mailing.Write;
using src.Services.Interfaces.Newsletter;

namespace src.Services.Newsletter
{

    public sealed class MailingListService(
            IMailingListRepository mailingListRepository
        ) : IMailingListService
    {
        public async Task<IReadOnlyList<MailingListViewModel>> GetAllAsync(CancellationToken ct = default)
        {
            return
            [
                .. (await mailingListRepository.GetAllAsync(ct))
                    .Select(x => x.MapToViewModel())
            ];
        }

        public async Task<MailingListViewModel> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            var list = await mailingListRepository.GetByIdAsync(id, ct)
                ?? throw new KeyNotFoundException($"MailingList {id} não encontrada.");

            return list.MapToViewModel();
        }

        public async Task<Guid> CreateAsync(CreateMailingListFormModel form, CancellationToken ct = default)
        {
            foreach (var emailInput in form.Emails)
                EmailValidator.Validate(emailInput.Email);

            var entity = form.MapToEntity();
            await mailingListRepository.AddAsync(entity, ct);

            foreach (var emailInput in form.Emails)
                await mailingListRepository.AddRecipientByEmailAsync(entity.Id, emailInput.Email, emailInput.Name, ct);

            return entity.Id;
        }

        public async Task<MailingListViewModel> UpdateAsync(Guid id, UpdateMailingListFormModel form, CancellationToken ct = default)
        {
            foreach (var emailInput in form.Emails)
            {
                if (!string.IsNullOrWhiteSpace(emailInput.Email))
                    EmailValidator.Validate(emailInput.Email);
            }

            var entity = await mailingListRepository.GetByIdAsync(id, ct)
                ?? throw new KeyNotFoundException($"MailingList {id} não encontrada.");

            entity.MapToEntity(form);
            await mailingListRepository.UpdateAsync(entity, ct);

            foreach (var current in entity.Recipients.ToList())
                await mailingListRepository.RemoveRecipientAsync(entity.Id, current.EmailRecipientId, ct);

            foreach (var emailInput in form.Emails)
                await mailingListRepository.AddRecipientByEmailAsync(entity.Id, emailInput.Email, emailInput.Name, ct);

            return (await mailingListRepository.GetByIdAsync(id, ct)).MapToViewModel();
        }

        public async Task DeleteAsync(Guid id, CancellationToken ct = default)
        {
            var entity = await mailingListRepository.GetByIdAsync(id, ct)
                ?? throw new KeyNotFoundException($"MailingList {id} não encontrada.");

            foreach (var recipient in entity.Recipients.ToList())
                await mailingListRepository.RemoveRecipientAsync(entity.Id, recipient.EmailRecipientId, ct);

            await mailingListRepository.DeleteAsync(entity, ct);
        }
    }
}