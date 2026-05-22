using System.Collections.Generic;
using src.Modules.Common;

namespace src.Modules.Entities.Newsletter.Mailing
{
    public class MailingList : BaseEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }

        public ICollection<MailingListRecipient> Recipients { get; set; }  = [];
    }
}