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
    public sealed class EmailRecipientService(
        IEmailRecipientRepository emailRecipientRepository,
        IMailingListRepository mailingListRepository
        ) : IEmailRecipientService
    {
        public async Task<IReadOnlyList<EmailRecipientViewModel>> GetAllAsync(CancellationToken ct = default)
        {
            return
            [
                .. (await emailRecipientRepository.GetAllAsync(ct))
                    .Select(x => x.MapToViewModel())
            ];
        }

        public async Task<EmailRecipientViewModel> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            var recipient = await emailRecipientRepository.GetByIdAsync(id, ct)
                ?? throw new KeyNotFoundException($"Recipiente de Email {id} não encontrado");
            return recipient.MapToViewModel();
        }

        public async Task<Guid> CreateAsync(CreateEmailRecipientFormModel form, CancellationToken ct = default)
        {
            EmailValidator.Validate(form.Email);

            var entity = form.MapToEntity();
            await emailRecipientRepository.AddAsync(entity, ct);

            foreach (var idString in form.MailingListIds)
            {
                if (string.IsNullOrWhiteSpace(idString)) continue;

                if (!Guid.TryParse(idString, out var mailingListId))
                    throw new ArgumentException($"Id inválido: '{idString}'.");

                _ = await mailingListRepository.GetByIdAsync(mailingListId, ct)
                    ?? throw new KeyNotFoundException($"MailingList {mailingListId} não encontrada.");

                await emailRecipientRepository.AddToMailingListAsync(entity.Id, mailingListId, ct);
            }

            return entity.Id;
        }

        public async Task<EmailRecipientViewModel> UpdateAsync(Guid id, UpdateEmailRecipientFormModel form, CancellationToken ct = default)
        {
            if (!string.IsNullOrWhiteSpace(form.Email))
                EmailValidator.Validate(form.Email);

            var entity = await emailRecipientRepository.GetByIdAsync(id, ct)
                ?? throw new KeyNotFoundException($"Recipient {id} não encontrado.");

            entity.MapToEntity(form);
            await emailRecipientRepository.UpdateAsync(entity, ct);

            foreach (var current in entity.MailingLists.ToList())
                await emailRecipientRepository.RemoveFromMailingListAsync(entity.Id, current.MailingListId, ct);

            foreach (var idString in form.MailingListIds)
            {
                if (string.IsNullOrWhiteSpace(idString)) continue;

                if (!Guid.TryParse(idString, out var mailingListId))
                    throw new ArgumentException($"Id inválido: '{idString}'.");

                _ = await mailingListRepository.GetByIdAsync(mailingListId, ct)
                    ?? throw new KeyNotFoundException($"MailingList {mailingListId} não encontrada.");

                await emailRecipientRepository.AddToMailingListAsync(entity.Id, mailingListId, ct);
            }

            return (await emailRecipientRepository.GetByIdAsync(id, ct)).MapToViewModel();
        }

        public async Task DeleteAsync(Guid id, CancellationToken ct = default)
        {
            var entity = await emailRecipientRepository.GetByIdAsync(id, ct)
                ?? throw new KeyNotFoundException($"Recipient {id} não encontrado.");

            foreach (var mailingList in entity.MailingLists.ToList())
                await emailRecipientRepository.RemoveFromMailingListAsync(entity.Id, mailingList.MailingListId, ct);

            await emailRecipientRepository.DeleteAsync(entity, ct);
        }
    }
}