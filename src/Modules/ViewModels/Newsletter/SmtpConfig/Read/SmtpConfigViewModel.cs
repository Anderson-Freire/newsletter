using src.Modules.Enums;
using src.Modules.ViewModels.Base;

namespace src.Modules.ViewModels.Newsletter.SmtpConfig.Read
{
    public sealed class SmtpConfigViewModel : BaseViewModel
    {
        public string Host { get; init; }
        public int Port { get; init; }
        public SmtpEncryption Encryption { get; init; }
        public string Username { get; init; }
        public string FromName { get; init; }
        public string FromAddress { get; init; }
        public bool IsActive { get; init; }
    }
}