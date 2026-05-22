using src.Modules.ViewModels.Base;

namespace src.Modules.ViewModels.Newsletter.Mailing.Read
{
    public sealed class MailingListSummaryViewModel : BaseViewModel
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
    }
}