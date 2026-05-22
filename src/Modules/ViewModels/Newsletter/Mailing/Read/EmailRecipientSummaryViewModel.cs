using src.Modules.ViewModels.Base;

namespace src.Modules.ViewModels.Newsletter.Mailing.Read
{
    public sealed class EmailRecipientSummaryViewModel : BaseViewModel
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public bool IsActive { get; set; }
    }
}