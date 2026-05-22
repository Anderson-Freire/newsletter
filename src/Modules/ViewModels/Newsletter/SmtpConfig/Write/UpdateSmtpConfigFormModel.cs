using src.Modules.Enums;

namespace src.Modules.ViewModels.Newsletter.SmtpConfig.Write
{
    public sealed class UpdateSmtpConfigFormModel
    {
        public string Host { get; init; }

        public int Port { get; init; }

        public SmtpEncryption Encryption { get; init; }

        public string Username { get; init; }

        public string Password { get; init; }

        public string FromName { get; init; }
        
        public bool IsActive { get; init; }
    }
}