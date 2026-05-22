using System;
using src.Modules.Common;

namespace src.Modules.Entities.Newsletter.Mailing
{
    public class MailingListRecipient: BaseEntity
    {
        public Guid MailingListId { get; set; }
        public MailingList MailingList { get; set; }
        public Guid EmailRecipientId { get; set; }
        public EmailRecipient EmailRecipient { get; set; }
    }
}