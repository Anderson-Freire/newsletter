using src.Modules.Entities.Newsletter.Smtp;
using src.Modules.ValueObjects;
using src.Modules.ViewModels.Newsletter.SmtpConfig.Write;

namespace src.Modules.Mapper.Smtp
{
    public static class CreateSmtpConfigMapper
    {
        public static SmtpConfig MapToEntity(this CreateSmtpConfigFormModel form, EncryptedPassword encryptedPassword)
        {
            return new SmtpConfig
            {
                Host = form.Host,
                Port = form.Port,
                Encryption = form.Encryption,
                Username = form.Username,
                Password = encryptedPassword,
                FromName = form.FromName,
                FromAddress = form.Username,
                IsActive = form.IsActive
            };
        }
    }
}