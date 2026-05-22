using System.Collections.Generic;
using src.Modules.Common;

namespace src.Modules.Entities.Newsletter.Mailing
{
    public class EmailRecipient : BaseEntity
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public bool IsActive { get; set; }

        public ICollection<MailingListRecipient> MailingLists { get; set; }  = [];
    }
}