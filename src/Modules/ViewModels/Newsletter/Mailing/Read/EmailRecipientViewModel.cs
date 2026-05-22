using System.Collections.Generic;
using src.Modules.ViewModels.Base;

namespace src.Modules.ViewModels.Newsletter.Mailing.Read
{
    public sealed class EmailRecipientViewModel : BaseViewModel
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public bool IsActive { get; set; }

        public IReadOnlyList<MailingListSummaryViewModel> MailingLists { get; set; } = [];
    }
}