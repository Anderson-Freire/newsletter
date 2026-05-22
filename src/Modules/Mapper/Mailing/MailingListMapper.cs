using src.Modules.Entities.Newsletter.Mailing;
using src.Modules.ViewModels.Newsletter.Mailing.Read;
using System.Linq;

namespace src.Modules.Mapper.Mailing
{
    public static class MailingListMapper
    {
        public static MailingListViewModel MapToViewModel(this MailingList mailingList)
        {
            return new MailingListViewModel
            {
                Id = mailingList.Id,
                Name = mailingList.Name,
                Description = mailingList.Description,
                IsActive = mailingList.IsActive,
                CreatedAt = mailingList.CreatedAt,
                UpdatedAt = mailingList.UpdatedAt,
                Recipients = [.. mailingList.Recipients.Select(r => new EmailRecipientSummaryViewModel
                {
                    Id = r.EmailRecipientId,
                    Name = r.EmailRecipient.Name,
                    Email = r.EmailRecipient.Email,
                    IsActive = r.EmailRecipient.IsActive,
                    CreatedAt = r.EmailRecipient.CreatedAt,
                    UpdatedAt = r.EmailRecipient.UpdatedAt
                })]
            };
        }
    }
}