using src.Modules.Entities.Newsletter.Mailing;
using src.Modules.ViewModels.Newsletter.Mailing.Read;
using System.Linq;

namespace src.Modules.Mapper.Mailing
{
    public static class EmailRecipientMapper
    {
        public static EmailRecipientViewModel MapToViewModel(this EmailRecipient recipient)
        {
            return new EmailRecipientViewModel
            {
                Id = recipient.Id,
                Email = recipient.Email,
                Name = recipient.Name,
                IsActive = recipient.IsActive,
                CreatedAt = recipient.CreatedAt,
                UpdatedAt = recipient.UpdatedAt,
                MailingLists = [.. recipient.MailingLists.Select(ml => new MailingListSummaryViewModel
                    {
                        Id = ml.MailingListId,
                        Name = ml.MailingList.Name,
                        Description = ml.MailingList.Description,
                        IsActive = ml.MailingList.IsActive,
                        CreatedAt = ml.MailingList.CreatedAt,
                        UpdatedAt = ml.MailingList.UpdatedAt
                    }
                )]
            };
        }
    }
}