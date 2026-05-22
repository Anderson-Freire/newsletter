using src.Modules.Common;
using src.Modules.Enums;
using src.Modules.ValueObjects;

namespace src.Modules.Entities.Newsletter.Smtp
{
    public class SmtpConfig : BaseEntity
    {
        public string Host { get; set; }
        public int Port { get; set; }
        public SmtpEncryption Encryption { get; set; }
        public string Username { get; set; }
        public EncryptedPassword Password { get; set; }
        public string FromName { get; set; }
        public string FromAddress { get; set; }
        public bool IsActive { get; set; }
        public string PlainPassword { get; set; }
    }
}